# Player controller tuning targets — Unity URP

> **Updated for GDD v0.6.8 (Grok Bot, Jan 1, 2027):** synchronized telegraph minimums, dodge i-frames, Heavy input, level 3–6 attacks, movement, camera and the Unity code example with the GDD.
>
> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

> **Source of truth:** [GDD.md](GDD.md) v0.6.8. Values marked **GDD** are reused exactly. Every value or behavior marked **proposed** is an addition for this spec. **Derived** values are calculated from those rules. Frames are conversions at 60 FPS (1 frame = 16.667 ms); store seconds and do not round stored values. Times are scaled gameplay time unless marked **real time**. Base character unless a row says otherwise.

## 1. Ground movement

**Feel goal:** instant starts and stops, easy 180° reversals, momentum preserved across jumps.

| Parameter | Target | Source |
|---|---|---|
| Run speed | 8.0 m/s | GDD |
| Walk speed | 3.5 m/s | proposed |
| Ground acceleration / deceleration | 40 m/s² / 50 m/s² | GDD |
| Time and distance to full run / to stop | 0.20 s and 0.80 m to reach 8.0 m/s; 0.16 s and 0.64 m to stop | derived |
| Turn rate | 900°/s while moving; 180° reversal in 0.20 s | proposed |
| Velocity reversal | Rotate the movement velocity toward the new input rather than zeroing it; use 60 m/s² vector change when input is >120° from current velocity | proposed |
| Stick input | Dead zone 0.15; 0.15–0.50 walks at up to 3.5 m/s; above 0.50 blends to 8.0 m/s. Keyboard = full run | proposed |
| Movement basis | Camera-relative horizontal XZ. With lock-on, character faces the target and strafes | proposed |
| Sprint (optional) | 10.5 m/s on the ground while holding **Left Ctrl / L3**, the current GDD and Unity binding. The tuning example keeps sprint disabled by default; holding Dash (Left Shift) does not start a sprint | GDD §3; default proposed |
| Slope limit | 45° walkable; steeper slopes slide downhill at up to 6 m/s | proposed |
| Step offset | 0.35 m | proposed |
| Capsule | Height 1.80 m, radius 0.35 m | proposed |
| Ground stick | −2 m/s while grounded; snap to ground within 0.30 m when running down slopes | proposed |
| Overspeed on ground | If landing faster than run speed (dash, rail), decelerate to run speed at 15 m/s² while holding forward; no-input uses normal 50 m/s² | proposed |

## 2. Jump

**Feel goal:** fast, readable arc with a firm landing; short hops and full jumps are easy to distinguish.

| Parameter | Target | Source |
|---|---|---|
| Full jump height | 2.2 m | GDD |
| Time to apex | 0.38 s | GDD |
| Gravity while rising / falling | **30.471 m/s²** (derived) / 45 m/s² | GDD |
| Jump consistency | Preserve 2.2 m and 0.38 s: launch velocity = 2 × 2.2 / 0.38 = **11.579 m/s**, rising gravity = 2 × 2.2 / 0.38² = **30.471 m/s²**. Calculate both from height and apex time instead of using the former rounded 30 m/s². Keep falling gravity at 45 m/s² | GDD |
| Variable jump | Releasing Jump while rising cuts upward velocity by 50%, once per jump | GDD; once-only proposed |
| Shortest hop | 0.55 m high, 0.35 s airtime, about 2.77 m at run speed, if released immediately | derived |
| Coyote time | 0.12 s (7.2 f) after walking or running off an edge | GDD |
| Coyote restrictions | One coyote jump only; cleared by any jump, air dash or wall-run. A coyote jump counts as the ground jump | proposed |
| Jump buffer | 0.12 s (7.2 f) before landing; consumed on landing | GDD |
| Double jump (MVP, unlocked by boss slot 1) | **1.6 m** upward from current position; **9.875 m/s** launch; **0.324 s** to apex; once per airtime. Resets on landing or completed mantle | **PROPOSED**, GDD §5.1 |
| Air control | 24 m/s² acceleration toward input, up to run speed; 30 m/s² when steering against current motion | proposed |
| Air drag with no input | 2 m/s², so jumps keep nearly all momentum | proposed |
| Terminal fall speed | 30 m/s | proposed |
| Ceiling hit | Set positive vertical velocity to 0 | proposed |
| Landing | No landing recovery lock; buffered jump or movement starts immediately | proposed |

**v0.6.1:** start with single jump + air dash in every build. Whoever fills **boss slot 1** grants double jump, in both MVP and Target. Whoever fills **boss slot 2**, in both MVP and Target, grants wall run, wall jump, cliff dive and self-catch. Grind rails remain Target tier. See GDD §5.1.

## 3. Dash / dodge

**Feel goal:** a sharp burst that avoids red attacks; easy to weave between katana combos.

| Parameter | Target | Source |
|---|---|---|
| Distance / duration | 5.0 m / 0.18 s (10.8 f) → 27.78 m/s | GDD; speed derived |
| i-frames | **0.00–0.20 s** after dash start (0–12 f), lasting **0.20 s**, including **0.02 s** after movement ends | **PROPOSED**, v0.6.1 |
| Cooldown | 0.45 s (27 f), shared by ground and air dash | GDD; shared proposed |
| Cooldown start | At dash start; 0.27 s remains after the 0.18 s dash ends | proposed |
| Ground dash charges | No charge pool; available whenever cooldown is ready | proposed |
| Retired movement upgrades | The former Dash Coils, generic Mobility purchases and Twin Thrusters are retired. Do not reduce the 0.45 s dodge cooldown or add dash charges through them; progression uses levels and stolen abilities (GDD §10) | GDD |
| Direction | Horizontal movement input relative to camera. No input: forward along facing, or backward away from the locked target | proposed |
| Dash exit | Resume at the pre-dash horizontal speed, at least 8.0 m/s if movement is held; carry rail momentum up to 11 m/s. If no movement input, exit at 0 m/s on ground | proposed |
| Collision | Stop at walls; do not pass through enemies or terrain. i-frames still last until 0.20 s | proposed |
| Gravity during ground dash | Stay grounded; if the dash leaves an edge, hold height until the dash ends | proposed |

### Cancel rules

| From → To | Rule | Source |
|---|---|---|
| Idle, run, jump, fall, wall-run, rail → dash | Immediate, if dash is ready | proposed |
| Attack startup or active frames → dash or parry | Not allowed; buffer the input | GDD (cancel only after active frames) |
| Attack recovery → dash or parry | Immediate, from the end of active frames | GDD |
| Dash → dash strike | Light input during dash starts Dash Strike (4 m gap closer); heavy does not cancel dash | dash strike GDD; timing proposed |
| Dash → parry | Allowed after 0.10 s of the dash; ends dash movement. Existing dash i-frames still expire at 0.20 s | proposed |
| Dash → jump | Ground: allowed after the dash ends. Air: double jump allowed after the dash ends | proposed |
| Unsuccessful parry → dash or attack | Allowed from 0.10 s after the parry press | proposed |
| Guard → dash, jump or attack | Immediate | proposed |
| Successful parry → light, heavy, dash | Immediate after hitstop ends | proposed |
| Stagger, deathblow, mantle, death | Cannot be cancelled by dash, parry or attack | proposed |
| Any action → active spectacle parry | Fresh parry press is always accepted during the giant-punch prompt | proposed |

## 4. Air dash

**Feel goal:** a crisp horizontal extension of a jump that always lands where the player expects.

| Parameter | Target | Source |
|---|---|---|
| Distance / duration / i-frames | 5.0 m / 0.18 s / **0.00–0.20 s** | distance/duration GDD; i-frames **PROPOSED** |
| Count per airtime | 1; former Twin Thrusters upgrade retired in v0.6.1 | GDD |
| Gravity during air dash | **0**. Hold height, then restore the vertical velocity from immediately before the dash | proposed |
| Reset on landing | Yes, all charges | GDD |
| Reset on wall-run | Yes, all charges | GDD |
| Wall-run reset timing | Once, when entering a valid wall-run. Does not clear the 0.45 s cooldown | proposed |
| Reset on grind rail | Yes, when attaching to a rail | proposed |
| Reset on mantle | Yes, when mantle completes | proposed |
| Reset on wall jump alone | No; the preceding wall-run already refreshed it | proposed |
| Reset on enemy hit, being hit, or parry | **No** | proposed |
| Walking off a ledge | Counts as airtime. An air dash here uses the air-dash charge unless the player first coyote-jumps; coyote jump then air dash is also allowed | proposed |
| Ground dash that leaves an edge | Does not consume an air-dash charge | proposed |
| Dash against a wall | Still consumes the charge when it starts | proposed |

## 5. Wall-run

**v0.6.1 unlock:** wall run and wall jump require `AcrobaticsUnlocked`, granted by boss slot 2. Before that, touching a marked wall does not start either move.

**Feel goal:** automatic and forgiving to start, with a clear end before the player drops.

| Parameter | Target | Source |
|---|---|---|
| Entry input | Move into wall while airborne | GDD |
| Entry surfaces | Only surfaces tagged `WallRunnable` and visually marked | proposed |
| Wall angle | Wall surface within 15° of vertical | proposed |
| Approach angle | Horizontal velocity between 0° and 65° from the wall plane, with slight inward input. Above 65° (nearly head-on) does not start a wall-run; try a ledge grab instead | proposed |
| Entry speed | ≥4.5 m/s horizontal | proposed |
| Input threshold | Move input ≥0.30 | proposed |
| Detection | Capsule surface within 0.60 m of the wall; feet ≥0.40 m above ground | proposed |
| Speed | 8.5 m/s along the wall | GDD |
| Max duration / length | 1.6 s / **13.6 m** | duration GDD; length derived |
| Gravity curve | 0–0.30 s: vertical speed 0. 0.30–1.00 s: accelerate at −1.429 m/s² to −1.0 m/s (−0.35 m total). 1.00–1.60 s: accelerate at −2.5 m/s² to −2.5 m/s (−1.40 m total) | "slight downward drift" GDD; curve proposed |
| Wall stick | Keep 0.05 m between capsule and wall | proposed |
| End conditions | Timer ends, wall ends, player releases move input for 0.10 s, player takes damage, lands, jumps, dashes or grabs a ledge. On release, resume normal falling gravity from current vertical speed | proposed |
| Wall-jump launch | **6 m/s away** from the wall, plus a full jump of 2.2 m upward | GDD |
| Wall-jump vector | `6 × horizontal wall normal + tangential + 11.579 × up`. Tangential = 8.0 m/s along the wall if forward/along-wall input is held, otherwise 0. Horizontal magnitude with tangential = 10.0 m/s | away and up GDD; tangential proposed |
| Wall-jump steering lock | 0.12 s before air control can steer back toward the same wall | proposed |
| Same-wall chaining | Cannot reattach to the same wall until landing, attaching to a rail, or running on a different wall. Treat contiguous coplanar segments as the same wall | proposed |
| Opposite-wall chaining | Allowed, up to **3 wall-runs per airtime**. Reset count on landing, rail or completed mantle | proposed |
| Jump off wall | Allowed at any time during the wall-run; replaces normal jump and does not require a remaining double jump | proposed |

## 6. Other traversal

**Feel goal:** transitions keep the player's momentum without extra button presses.

| Move | Parameter | Target | Source |
|---|---|---|---|
| Grind rail | Speed | 11 m/s along the rail | GDD |
| Grind rail | Attach | Descending player within 0.80 m horizontally and 0.50 m vertically of the rail snaps on in 0.05 s. Enter in the direction closest to current horizontal velocity | proposed |
| Grind rail | Jump off | Allowed; full or variable jump | GDD |
| Grind rail | Jump momentum | Keep 11 m/s along the previous rail direction in air while move input is forward or neutral | proposed |
| Grind rail | Other exits | Dash or being hit detaches. At rail end, launch with 11 m/s and current vertical speed. Hold move input away from rail for 0.20 s to drop off. Reattach blocked for 0.25 s | proposed |
| Ledge grab | Trigger | Automatic near ledge | GDD |
| Ledge grab | Detection | Airborne, vertical speed ≤2 m/s, not holding input away; ledge top **0.8–2.0 m above feet**; wall within 0.60 m of capsule; enough free space above for the capsule; ledge surface walkable | proposed |
| Ledge grab | Mantle | 0.35 s, scripted, no root-motion dependency | GDD |
| Ledge grab | Exit | Preserve 4.0 m/s forward if move input is held, else 0. Jump during mantle is buffered | proposed |
| Ledge grab | Drop off | Hold away input or press Dash → drop off. Same ledge cannot be regrabbed for 0.30 s | proposed |
| Moving platforms | While standing | Apply 100% of platform displacement and yaw each tick. Includes floating buildings and car roofs | proposed |
| Moving platforms | On leaving | Add 100% of the platform's velocity at the contact point to the player's velocity. Clamp total horizontal speed to 20 m/s. Carry inherited vertical velocity only if it is upward | proposed |
| Moving platforms | Extra momentum in air | Keep it until landing; player air control steers relative velocity. On landing on static ground, remove excess speed using the ground overspeed rule | proposed |
| Car roofs | Ride | Car roofs are moving platforms if the player lands on the roof marker from above. Side or front contact is a hazard: 10 HP, 20 posture, 5 m/s knockback, 0.50 s immunity before the same car can hit again | proposed |
| Slide | Stretch only | Dash while sprinting. Suggested 6 m in 0.45 s, capsule height 1.0 m, no i-frames | trigger GDD; values proposed |
| Fall respawn | Void | Respawn at last safe platform; lose 10% HP | GDD |
| Fall respawn | Details | Last safe platform = static ground occupied for 0.50 s outside hazards. Damage = 10% of max HP. Respawn takes 0.30 s and grants 0.50 s invulnerability afterward | proposed |

Car-roof riding and floating buildings come from the overview's proposed world ideas; they are not in GDD v0.3.

## 7. Combat

**Feel goal:** responsive light attacks, committed heavy attacks, and defense that rewards timing.

### 7.1 Attacks

All attack timings are **GDD**, shown as seconds (frames at 60 FPS). Total and cancel times are derived.

| Move | Startup | Active | Recovery | Total | Dash/parry cancel from | Damage | Enemy posture |
|---|---|---|---|---|---|---|---|
| Light 1 | 0.10 (6) | 0.08 (4.8) | 0.22 (13.2) | 0.40 | 0.18 s | 10 | 8 |
| Light 2 | 0.08 (4.8) | 0.08 (4.8) | 0.22 (13.2) | 0.38 | 0.16 s | 10 | 8 |
| Light 3 | 0.10 (6) | 0.10 (6) | 0.35 (21) | 0.55 | 0.20 s | 14 | 12 |
| Light 4 — Closing Current (level 3) | 0.10 (6) | 0.10 (6) | 0.35 (21) | 0.55 | 0.20 s | 16 | 14 |
| Heavy — Rising Cut | 0.35 (21) | 0.12 (7.2) | 0.45 (27) | 0.92 | 0.47 s | 25 | 30 |
| Charged heavy — Anvil Rise (level 4) | 0.00 after release | 0.12 (7.2) | 0.45 (27) | 0.57 + charge | 0.12 s after release | 35 | 40 |
| Backcurrent riposte (level 6) | 0.08 (4.8) | 0.08 (4.8) | 0.24 (14.4) | 0.40 | 0.16 s | 18 | 22 |
| Quick draw — Reversed Tide (starter) | 0.20 (12) | 0.10 (6) | 0.35 (21) | 0.65 | 0.30 s | 20 | 22 |
| Aerial light (×2) — Crosswind Pair (level 5) | 0.08 (4.8) | 0.08 (4.8) | 0.20 (12) | 0.36 | 0.16 s | 8 | 6 |
| Aerial plunge — Drop Anchor (level 5) | 0.20 (12) | until land | 0.30 (18) | 0.50 + fall | 0.20 s after landing | 22 | 25 |
| Dash strike (level 2) | 0.06 (3.6) | 0.10 (6) | 0.25 (15) | 0.41 | 0.16 s | 12 | 10 |
| Deathblow | — | — | — | 0.90 total (54) | none | Kills squad robots; removes boss's current health segment | — |

Level 3–6 details: [levelup-unlocks-lv3-6.md](levelup-unlocks-lv3-6.md). Crosswind Pair and Drop Anchor also require double jump. Backcurrent requires Light within 0.60 s after a perfect parry and adds to the parry's own posture damage. Reversed Tide covers a 3.0 m long, 1.5 m wide area and has a 4.0 s cooldown.

Plunge cancel from 0.20 s after landing means the moment landing recovery begins (**proposed** reading of "after the active frames").

| Rule | Target | Source |
|---|---|---|
| Combo input buffer | 0.20 s | GDD |
| Combo transition | Next light can start 0.05 s into the previous light's recovery. Combo resets 0.30 s after the attack ends or movement resumes | proposed |
| Heavy input | Right mouse / Y: at **levels 1–3**, Heavy fires **on press** as the normal heavy, **25 damage / 30 posture**. **From level 4**, it fires **on release**: a release under **0.15 s** gives the normal heavy (25 / 30); holding for **0.60 s** and releasing gives **Anvil Rise** (35 / 40). Releases between 0.15 s and 0.60 s also give the normal heavy. **Holding must not auto-repeat from idle** or after returning to idle; each attack needs a fresh press. Left mouse press starts Light immediately; holding left mouse for 0.25 s queues one normal Heavy after the current light. From level 5, an airborne Heavy press starts Drop Anchor immediately if double jump is unlocked | GDD §3, decided for v0.6.8 |
| Attack reach and aim assist | Light range 2.2 m, heavy 2.5 m, front arc 100°. On startup, snap toward locked target or nearest enemy within 4 m and 90° of input/facing. Fixed forward steps: Light 1 and 2 **0.3 m**, Light 3 **0.5 m**, Light 4 **0.4 m**, Heavy and Anvil Rise **0.5 m**, Reversed Tide **1.5 m** during active frames. Stop at walls, ledges and 1.0 m before an enemy | GDD §4.7; Light 4 and Anvil Rise from level-up spec |
| Movement during attacks | 20% of run speed during ground attacks; none during dash strike or deathblow | proposed |
| Light 3 knockback | 3 m/s for 0.15 s on squad robots | "small knockback" GDD; values proposed |
| Aerial light gravity | Gravity 0 during startup and active frames (0.16 s); end with vertical velocity 0. Maximum 2 aerial lights per airtime; no air-dash reset | brief height hold GDD; details proposed |
| Aerial plunge | 0.20 s hover startup, then descend at 24 m/s. Landing shockwave radius 2.5 m | proposed |
| Dash strike movement | 4 m | GDD |
| Dash strike distribution | Move 4 m across startup + active (0.16 s), stopping 1.0 m before a locked target | proposed |

### 7.2 Parry and guard

Parry input: **Q**, side mouse button, or **LB / L1**. Holding Parry after the window becomes Guard (**GDD**). For normal attacks, elapsed time is measured in **scaled gameplay time**.

Let P = the enemy attack's posture damage.

| Result | Time since press | Frames @ 60 FPS | Player HP | Player posture | Enemy posture | Other effects |
|---|---|---|---|---|---|---|
| Perfect parry | 0–0.10 s | 1–6 | 0 damage | 0 | 1.5 × P | +10 Focus; attacker recoils 0.4 s; 0.10 s hitstop |
| Normal parry | >0.10–0.20 s | 7–12 | 0 damage | 0.25 × P | 1.0 × P | +2 Focus |
| Guard | >0.20 s, while held | 13+ | 0 damage | 0.60 × P | 0 | −5 Focus/s |
| Hit / mistimed | No parry or guard | — | Full damage | 1.0 × P | 0 | — |
| Dash i-frames | 0.00–0.20 s into dash | 0–12 | 0 damage | 0 | 0 | Attack avoided |

The table rows are **GDD**, except dash avoidance (**proposed** application of i-frames). At exact boundaries, give the player the better result: exactly 0.10 s = perfect, exactly 0.20 s = normal parry (**proposed**). Frame 1 starts at the press.

| Rule | Target | Source |
|---|---|---|
| Parry arc | 140° frontal (±70°); attacks from behind cannot be parried | GDD |
| Guard arc | Same 140° | proposed |
| Parry facing assist | On parry press, turn up to 45° toward locked target, or toward nearest attacking enemy within 4 m, if that helps bring it into the arc | proposed |
| Tap vs hold | A tap keeps the parry window active for its full duration even if released. Guard begins only if still held after the parry window | proposed |
| Multiple hits | One parry window can parry every hit that lands inside it; each hit is evaluated by its own time | proposed |
| Spam penalty | Each parry press within **0.30 s** of the previous press shortens the next parry window by **30%**, minimum **0.08 s** | GDD |
| Spam recovery | Full window returns after **0.6 s** without pressing | GDD |
| Spam interpretation | Apply the penalty to the window opened by the repeated press. Shorten the total 0.20 s window and keep perfect = half of total: 0.20 → 0.14 → 0.098 → 0.08 s. A press more than 0.30 s but less than 0.60 s after the previous one keeps the existing penalty without adding another. Include exactly 0.30 s | proposed |
| Parry cooldown | No hard cooldown; only the spam penalty applies | proposed |
| Unparryable attacks | Red glow for **at least 0.80 s (48f)** before impact; white parryable attacks give **at least 0.33 s (20f)** of warning. These fairness minimums replace the former 0.50 s red warning. Grabs are unparryable. Red attacks must be dodged or jumped; parry and guard do not reduce them | GDD §4.2 |
| Red attack into guard | Full HP damage and full posture damage; ends guard | proposed |
| Projectiles | Can be parried; perfect parry reflects at shooter | GDD |
| Projectile normal parry / guard | Blocks the projectile and destroys it; applies normal or guard posture cost | proposed |
| Air parry | Target tier (GDD §4.2 and §12); disabled in MVP | GDD |
| Movement while guarding | 50% of run speed | proposed |
| Guard at 0 Focus | Guarding still works; Focus clamps at 0 | proposed |
| Hit resolution order | Deathblow/respawn invulnerability → dash i-frames → parry/guard → full hit | proposed |

Player-side `ParryResolver` decides every contact between an enemy attack and the player and fires one `OnParryResolved(result: Perfect|Normal|Guard|Hit, attacker, defender, attackId)` event (GDD §4.2). Bosses and enemies listen for recoil and posture. Audio and VFX hook only this event for defensive contacts.

### 7.3 Player posture

| Event | Player posture | Source |
|---|---|---|
| Maximum | **100** | GDD |
| Perfect parry | +0 | GDD |
| Normal parry | +25% of attack posture | GDD |
| Guarded hit | +60% of attack posture | GDD |
| Unblocked hit | +100% of attack posture | GDD |
| Avoided with dash i-frames or jump | +0 | proposed |
| Example: Duelist blade combo, P = 20 per hit | Perfect 0; normal 5; guard 12; hit 20 plus 12 HP | derived |
| Recovery | **15/s**, starting **1.5 s** after the last posture gain | GDD |
| Out of combat | ×2 = **30/s** | GDD |
| Paused when | Any posture gain restarts the 1.5 s delay. Also paused during player stagger, pause menu, cutscenes and hitstop. Guarding alone does not pause recovery; perfect parries and absorbed hits via i-frames do not restart the delay | delay GDD; other pauses proposed |
| Out-of-combat definition | No active encounter, and 4.0 s since the player last dealt or received damage or posture | proposed |
| Break threshold | Posture ≥100 | GDD |
| Break effect | **Staggered 1.2 s**, cannot act; next hit deals **+25% damage** | GDD |
| Hit that causes the break | Apply that hit's own HP damage normally (0 if guarded or parried). The +25% applies to the following hit | proposed |
| Next-hit vulnerability | Consumed by the next hit that deals HP damage; expires 2.0 s after the stagger ends if unused. A perfect or normal parry does not consume it | proposed |
| After break | Posture resets to **0** | GDD |
| Reset timing | At the end of the 1.2 s stagger. Ignore further posture gain during stagger | proposed |
| Stagger | Clears buffered actions; +25% damage is separate from posture | proposed |

Upgrades (**GDD**): the former Stabilizer Frame and Core Plate printer upgrades are retired. Progression uses levels and stolen abilities (GDD §10). Base HP is 100 (**GDD**). Upgrades modify runtime copies, not the tuning assets (**proposed**).

### 7.4 Deathblow

Deathblow input: **E** or **RB / R1**. Only a **fresh** Deathblow press triggers it (**GDD**).

| Target | Input window | Range | Result |
|---|---|---|---|
| Squad robot, posture broken | 3.0 s | 2.2 m | Kills robot |
| Boss, posture broken | 2.5 s | 2.2 m | Removes current health segment |
| Boss, forced break at 0 HP | **No timeout** | 6.0 m; hero dashes to boss. Beyond 6.0 m, marker points to boss | Removes current health segment; final segment shuts boss down |

- The window table is **GDD**. If a normal boss break expires, the boss recovers, resets posture to 0 and gets 1.0 s armor. If damage reduces the boss to 0 HP during a normal break, it becomes a forced break (**GDD**).
- Deathblow lasts **0.90 s**, and both the player and the target are **invulnerable and locked** throughout (**GDD**). Only deathblow kills a boss.
- The cut applies at **0.40 s (frame 24)**, the impact frame, through the hero's animation event `OnDeathblowImpact`. That event removes the HP segment (or kills the squad robot) exactly once and fires the 0.12 s hit-stop, camera shake and audio sting (`SFX/Stingers`, GDD §6.6) together. The animation continues from 0.40 s to **0.90 s (frame 54)** as follow-through and recovery. Player and target stay locked until 0.90 s. Ending the animation only releases the lock; it must not apply the cut. The prototype's call to `ReceiveDeathblow()` at 0.90 s must move to this impact event. Boss #1's non-final deathblow also starts the 2.67 s music-synced phase sequence in GDD §8.1.
- Never buffer a Deathblow press from before the prompt appears (**proposed** implementation of the fresh-press rule). If E is pressed near both a broken enemy and an interactable, deathblow takes priority (**proposed**).
- Target selection: locked-on valid target first, otherwise nearest valid target. Range is horizontal distance between character centers, with a maximum vertical difference of 2.0 m (**proposed**).
- Deathblow can start from idle, movement, air, guard or attack recovery; not from player stagger or another deathblow. Forced-break approach takes **0.12 s** within the same 0.90 s total, ending 1.0 m from the boss (**proposed**; `deathblowApproachTime` and `deathblowStandDistance`). This spec owns these player movement values; the boss spec reads them.

### 7.5 Hit-stop

| Event | Duration (real time) | Frames @ 60 FPS | Source |
|---|---|---|---|
| Light hit, including Light 4, aerial light, riposte and dash strike | 0.04 s | 2.4 | GDD; mapping of variants proposed |
| Heavy hit, including plunge | 0.07 s | 4.2 | GDD; plunge mapping proposed |
| Perfect parry | 0.10 s | 6 | GDD |
| Normal parry | 0.06 s | 3.6 | proposed |
| Guard | 0.03 s | 1.8 | proposed |
| Player takes a hit | 0.05 s | 3 | proposed |
| Player or enemy posture break | 0.12 s | 7.2 | proposed |
| Deathblow impact | 0.12 s | 7.2 | proposed |

The GDD lists 0.10 s hitstop for parry without distinguishing normal parry in the tuning line, while §4.2 names it under perfect parry. This spec assigns 0.10 s to perfect parry. Overlapping hit-stops use the longest remaining duration rather than adding together (**proposed**).

## Starter moveset

Checked against GDD v0.6.8 §4.7: the starter values below match it.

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
- **Heavy:** one hit, fired on press with no charge at levels 1–3. It breaks Bulwark frontal shields. A second heavy hit is not needed for this build. From level 4, Heavy fires on release: **Anvil Rise** after holding 0.60 s, otherwise the normal heavy (GDD §3, §10.5). Holding never auto-repeats.
- **Quick draw — Reversed Tide:** on the ground, one press sheathes the katana (0.20 s), returns it in one fast horizontal cut across a **3.0 m long, 1.5 m wide** area in front of the hero, and recovers. The 20 damage and 22 posture apply once to each enemy in that area, up to 3. **Cooldown 4.0 s from the press.** No Focus cost and no charge. The hero gets **no i-frames**. A Bulwark's frontal shield **blocks** it. Ordinary enemies do not parry it; **Mireille's existing counter stance still counters it**, as it counters other attacks. It does not show a white or red enemy telegraph. An incoming hit during startup interrupts it; the cooldown still runs. Starts only from idle, running or attack recovery. Stop at walls and ledges.
- **Dodge dash:** keep 5.0 m, 0.18 s, and the **0.45 s cooldown measured from dash start**, shared by ground and air. Change only the i-frames to **0.00–0.20 s (PROPOSED)**. Previously, and in Unity at 4f55c04, they were **0.05–0.22 s**: 0.17 s total, including **0.04 s after** movement ended. The new window starts immediately, lasts 0.20 s and ends 0.02 s after movement ends. It avoids red and white attacks. Cancelling the dash or hitting a wall does not extend it. The **0.12 s deathblow approach dash** is part of the existing invulnerable deathblow (§4.3); it does not use or reset the dodge cooldown.
- **Difference from Kaede's Foldstep Draw:** Reversed Tide is a forward draw-cut with no teleport, a fixed 1.5 m step, 3.0 m hit area and 4.0 s cooldown. Foldstep Draw **blinks up to 5 m behind a targeted enemy**, then makes a stronger cut for 28 damage / 30 posture on a 7.0 s cooldown. Kaede's blink gets behind Bulwark shields and targets up to 5 m away.
- **Dodge and Kaede:** the dodge moves in a straight line, stops at enemies and walls, and deals no damage. It does not reposition behind a target. Kaede's ability remains useful for closing distance and reaching an enemy's back. Neither the dodge nor the starter quick draw is a traversal teleport.
- **Input check:** starter inputs do not use **F / RT, R / LT or C / D-pad Down**, which are the stolen-ability slots. V and D-pad Right are unused by the gameplay bindings at 4f55c04.

### Playtest build, minimum

- [ ] **Starter kit:** single jump, three-hit light string, one heavy, Reversed Tide quick draw, dodge dash with i-frames, and unchanged parry/guard. All other moves start locked.
- [ ] **T0 tutorial lane:** teach single jump, jump + air dash, light and heavy attacks, quick draw, dodge and parry. Replace the former tutorial wall-run gap with the single-jump route in §6.2.2.
- [ ] **Sector 1 mobs:** at least S1 and S2 (Strikers and Gunners), dropping XP/scrap. Add a basic XP bar and levels 2–3 if time allows; otherwise keep only the starter kit in this first friends build.
- [ ] **Boss #1:** Lian in the Skybridge arena, with the gear-tear on defeat. Show the double jump and her stolen ability if implemented; end on a short completion card that returns to the title.

The first four items are the **minimum first friends playtest: introduce the starter kit, then play Sector 1 only**. Build and test those first. The following items are later checks for the full MVP, not prerequisites for that first playtest:

- [ ] **Sector 2 transition and route:** Sector 1 post-boss K1 → Sector 2 CP0; two Striker/Gunner squads; 12 m double-jump gap and fall recovery; wall-run preview.
- [ ] **Boss #2:** Iris, plus Rhea when Iris is picked; free printer refinement and the Sector 2 exit teaching wall run, wall jump, cliff dive and self-catch.
- [ ] **Sector 3 and ending:** connect to Sector 3, use the acrobatics gates in Sector 3, and reach the Heptarch Engine and ending. Record the full run time.

## 8. Camera

**Feel goal:** stable enough to read telegraphs, with small speed cues and no loss of control during traversal.

| Parameter | Target | Source |
|---|---|---|
| Distance behind player | 4.5 m | GDD |
| Pivot | 1.5 m above feet; shoulder offset 0.35 m right | proposed |
| FOV | 70° idle/walk → 78° at 8.0 m/s run speed; use Unity vertical `fieldOfView` | GDD values; interpolation proposed |
| FOV smoothing | 0.20 s | proposed |
| Orbit | Default pitch 15° down; clamp −30° to +65°. Right stick 180°/s yaw, 120°/s pitch | proposed |
| Auto recentering | None while player controls camera; after 2.0 s without camera input while running, yaw recenters gently at up to 45°/s | proposed |
| Collision | Sphere cast radius 0.25 m; pull in immediately, return over 0.25 s; minimum distance 1.0 m | collision GDD; values proposed |
| Lock-on acquisition | Middle mouse / R3. Acquire nearest-to-center visible enemy within **15 m** and 60° of camera center. The **Sector 3 Titan** can be reacquired within **52 m** (GDD §5) | proposed; Titan GDD |
| Lock-on release | Automatically beyond **25 m** by default, squad robots included; beyond **52 m** for the Sector 3 Titan in every phase. Measure Titan distance horizontally between the player and the boss root | GDD |
| Other lock-on releases | Press again, target dies, or target hidden for 1.5 s. On death, switch to nearest valid enemy within 15 m | proposed |
| Lock-on switching | Right stick flick ≥0.70 or mouse flick; 0.25 s cooldown between switches | proposed |
| Lock-on framing | Frame midpoint weighted 70% player / 30% target; camera rotation smooth time 0.12 s; distance 5.0 m | proposed |
| Lock-on movement | Player strafes and faces target; turning up to 900°/s | proposed |
| Dash offset | Camera pulls back **+0.5 m** and FOV increases to **82°**, over 0.05 s; return over 0.20 s after dash | proposed |
| Wall-run offset | Roll camera **4°** away from the wall; shift **0.35 m** away from the wall; FOV **78°**. Blend in 0.15 s, out 0.20 s | proposed |
| Rail offset | FOV **80°**; pull back +0.3 m | proposed |
| Giant / Titan framing | P1: normal camera with 5.0 m lock-on distance. P2: lock-on camera **6 m** away, targeting a point 5 m above her feet. P3: **8 m** away, targeting her upper body, 10 m above her feet. Camera aim point is 3 m (P2) or 4.5 m (P3) above the ground; blend over 0.8 s during growth (GDD §5). Replaces the former single 7 m framing | GDD |
| Perfect parry kick | Camera impulse 0.10 m; spectacle parry impulse 0.25 m; both 0.15 s real time | proposed |
| Accessibility | Camera shake and roll sliders 0–100%; reduce motion disables roll | proposed |

When several camera offsets apply, use the largest FOV rather than adding them (**proposed**). Giant-punch spectacle camera remains the Cinemachine shot described in GDD §8.3 and §13.

## 9. Derived traversal metrics

**Assumptions:** base character, full jump, running at 8.0 m/s from the edge, full air dash at apex with gravity suspended, and the provisional jump physics in §2. Distances are from the player's center at takeoff to the player's center when feet reach the landing height. No sprint, coyote time, upgrades, car momentum or aerial-attack hovering.

| Traversal | Max reach or height | Suggested main-route maximum | Notes |
|---|---|---|---|
| Short hop, level | 2.77 m | 2.0 m | Immediate release |
| Jump, level | **5.54 m** | **4.0 m** | 0.38 s up + 0.313 s down = 0.693 s |
| Jump + 1 air dash, level | **10.54 m** | **7.5 m** | Each suspended air dash adds 5.0 m |
| Jump + 2 air dashes, level (former Twin Thrusters; retired) | **15.54 m** | Do not use for v0.6.1 routes | Second dash waits for 0.45 s cooldown; still adds 5 m because frozen time extends flight |
| Jump + double jump, level | **8.92 m** | 6.5 m | Double jump at first apex; **PROPOSED** 1.6 m double jump |
| Jump + double jump + air dash, level | **13.92 m** | **12.0 m gated gap** | Requires boss slot 1 |
| Jump → air dash → wall-run → air dash, level | **27.77 m** | **20.0 m** | Straight line along one wall; full 1.6 s wall-run; ends wall-run 0.80 m above ground |
| Same chain with a wall jump before the final air dash | **32.60 m** forward projection | 24.0 m optional | Also moves perpendicular to the wall at 6 m/s; allow room for that displacement |
| One wall-run only | **13.6 m** | 10.0 m | Height loss 1.40 m over full duration |
| Wall jump, perpendicular only | **4.16 m** away | 3.0 m between facing walls | No tangential component, same landing height as wall-jump start |
| Rail jump, level | **7.62 m** | 5.5 m | Retains 11 m/s; 12.62 m with air dash |
| Coyote-time bonus | +0.96 m | **0 m** | Do not require coyote time for any route |
| Max climb: jump | **2.2 m** | **1.8 m** | |
| Max climb: jump + ledge grab | **4.2 m** | **3.4 m** | 2.2 m + 2.0 m grab reach |
| Max climb: jump + double jump | **3.8 m** | **3.3 m** | |
| Max climb: jump + double jump + ledge grab | **5.8 m** | **4.8–5.0 m** | A 5 m platform requires double jump |
| Max climb: jump + one full wall-run + wall jump | **3.0 m** | 2.4 m | Wall jump from 0.80 m; **5.0 m** with ledge grab |
| Max climb: jump + short wall-run (0.30 s) + wall jump | **4.4 m** | 3.5 m | Leave wall before downward drift; **6.4 m** with ledge grab |

**Effect of landing height**

| Landing height relative to takeoff | Jump | Jump + 1 air dash |
|---|---|---|
| −3 m | 6.89 m | 11.89 m |
| −2 m | 6.50 m | 11.50 m |
| −1 m | 6.06 m | 11.06 m |
| 0 m | 5.54 m | 10.54 m |
| +1 m | 4.89 m | 9.89 m |
| +1.5 m | 4.45 m | 9.45 m |
| +2 m | 3.80 m | 8.80 m |

**Level-design rules (proposed)**

- Measure gaps edge to edge. Suggested main-route maximums leave roughly 25–30% margin for imprecise takeoff and platform-edge positioning.
- For the main route before a traversal move is introduced, use only previously taught moves. Sector 1 starts with jump and air dash.
- Required main-route traversal must not depend on Twin Thrusters, sprint, moving-car velocity or maximum-length chains.
- Start a runnable wall no more than 3 m past the takeoff edge for a basic jump-to-wall route, or 8 m for a jump-and-air-dash route. Extend the wall from 0.5 m below the lower landing to at least 4 m above the takeoff.
- Landing platforms should be at least 3 m deep along the travel direction.
- Moving platforms: design gaps for the aligned position, and give the player at least 1.0 s in which the gap is within the main-route maximum.
- Verify greybox gaps with the actual controller before art pass; discrete movement and capsule collision change distances slightly.

**Formulas:** level jump distance = run speed × (0.38 + √(2 × 2.2 / 45)). Additional air dash distance = 5.0 m if the dash suspends gravity and restores vertical velocity. Chain without wall jump: 3.04 m jump rise + 5.0 m air dash + 13.6 m wall-run + 5.0 m air dash + 1.13 m final fall = 27.77 m.

## 10. Unity implementation

### 10.1 ScriptableObject tuning assets

Use `Assets/Data/MovementTuning.asset` and `Assets/Data/CombatTuning.asset`, as named in GDD §13. Add `CameraTuning` for camera values. Comments marked **P** are proposed; unmarked comments identify GDD values or derived values. Runtime upgrades and resources stay outside the assets.

```csharp
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Tuning/Movement")]
public class MovementTuning : ScriptableObject
{
    [Header("Ground")]
    public float walkSpeed = 3.5f;                 // P
    public float runSpeed = 8.0f;                  // GDD
    public float groundAcceleration = 40f;         // GDD
    public float groundDeceleration = 50f;         // GDD
    public float turnRateDegrees = 900f;           // P
    public float reversalAcceleration = 60f;       // P
    public float stickDeadZone = 0.15f;            // P
    public float walkStickThreshold = 0.50f;       // P
    public float overspeedDeceleration = 15f;      // P
    public bool sprintEnabled = false;             // P
    public float sprintSpeed = 10.5f;              // GDD
    public float slopeLimit = 45f;                 // P
    public float steepSlopeSlideSpeed = 6f;        // P
    public float stepOffset = 0.35f;               // P
    public float capsuleHeight = 1.8f;             // P
    public float capsuleRadius = 0.35f;            // P
    public float groundStickVelocity = -2f;        // P
    public float groundSnapDistance = 0.30f;       // P

    [Header("Jump")]
    public float jumpHeight = 2.2f;                // GDD
    public float jumpTimeToApex = 0.38f;           // GDD
    public bool deriveRisingPhysics = true;        // P
    public float gravityUp = 30.471468f;           // derived: 2 * 2.2 / 0.38^2
    public float gravityDown = 45f;                // GDD
    public float jumpReleaseVelocityMultiplier = 0.5f; // GDD
    public float coyoteTime = 0.12f;               // GDD
    public float jumpBuffer = 0.12f;               // GDD
    public bool doubleJumpEnabled = true;          // enabled in MVP and Target; gated by the slot unlock
    public float doubleJumpHeight = 1.6f;          // P, GDD §5.1
    public float doubleJumpVelocity = 9.875f;      // P, rounded; derive from height
    public float doubleJumpTimeToApex = 0.324f;    // P, rounded
    public float airAcceleration = 24f;            // P
    public float airCounterAcceleration = 30f;     // P
    public float airDrag = 2f;                     // P
    public float terminalFallSpeed = 30f;          // P

    [Header("Dash")]
    public float dashDistance = 5.0f;              // GDD
    public float dashDuration = 0.18f;             // GDD
    public float dashCooldown = 0.45f;             // GDD
    public float dashIFrameStart = 0.00f;          // GDD
    public float dashIFrameEnd = 0.20f;            // GDD
    public float dashToParryTime = 0.10f;          // P
    public int airDashCharges = 1;                 // GDD

    [Header("Wall-run")]
    public bool wallRunEnabled = true;             // enabled in MVP and Target; gated by the slot unlock
    public float wallRunSpeed = 8.5f;              // GDD
    public float wallRunMaxDuration = 1.6f;        // GDD
    public float wallRunMinEntrySpeed = 4.5f;      // P
    public float wallRunMinInput = 0.30f;          // P
    public float wallRunMaxApproachAngle = 65f;    // P
    public float wallRunMaxTilt = 15f;             // P
    public float wallRunDetectDistance = 0.60f;    // P
    public float wallRunMinHeight = 0.40f;         // P
    public float wallRunOffset = 0.05f;            // P
    public float wallRunReleaseGrace = 0.10f;      // P
    public float wallRunHoldTime = 0.30f;          // P
    public float wallRunMidTime = 1.00f;           // P
    public float wallRunMidVerticalSpeed = -1.0f;  // P
    public float wallRunEndVerticalSpeed = -2.5f;  // P
    public float wallJumpAwaySpeed = 6f;           // GDD
    public float wallJumpTangentSpeed = 8f;        // P
    public float wallJumpSteerLock = 0.12f;        // P
    public int maxWallRunsPerAirtime = 3;          // P

    [Header("Rails, ledges, platforms")]
    public bool railsEnabled = false;              // Target tier; disabled in MVP
    public float railSpeed = 11f;                  // GDD
    public float railSnapHorizontal = 0.80f;       // P
    public float railSnapVertical = 0.50f;         // P
    public float railSnapTime = 0.05f;             // P
    public float railDropInputTime = 0.20f;        // P
    public float railReattachDelay = 0.25f;        // P
    public float mantleDuration = 0.35f;           // GDD
    public float ledgeMinHeight = 0.80f;           // P
    public float ledgeMaxHeight = 2.00f;           // P
    public float ledgeReach = 0.60f;               // P
    public float ledgeMaxVerticalSpeed = 2f;       // P
    public float ledgeRegrabDelay = 0.30f;         // P
    public float mantleExitSpeed = 4f;             // P
    public float platformInheritance = 1f;         // P
    public float platformMaxHorizontalSpeed = 20f; // P
    public float carImpactDamage = 10f;            // P
    public float carImpactPosture = 20f;           // P
    public float carImpactKnockback = 5f;          // P
    public float carImpactImmunity = 0.50f;        // P
    public float fallRespawnHpFraction = 0.10f;    // GDD
    public float safeGroundTime = 0.50f;           // P
    public float fallRespawnDelay = 0.30f;         // P
    public float fallRespawnInvulnerability = 0.50f; // P
    public float slideDistance = 6f;               // P, stretch
    public float slideDuration = 0.45f;            // P, stretch
    public float slideCapsuleHeight = 1f;          // P, stretch

    [Header("Input")]
    public float actionBuffer = 0.12f;             // P

    public float JumpVelocity => deriveRisingPhysics
        ? 2f * jumpHeight / jumpTimeToApex
        : Mathf.Sqrt(2f * gravityUp * jumpHeight);
    public float RisingGravity => deriveRisingPhysics
        ? 2f * jumpHeight / (jumpTimeToApex * jumpTimeToApex)
        : gravityUp;
}
```

```csharp
using UnityEngine;

[System.Serializable]
public struct AttackTuning
{
    public string id;
    public float startup, active, recovery;
    public float damage, postureDamage;
    public AttackTuning(string id, float s, float a, float r, float d, float p)
    {
        this.id = id; startup = s; active = a; recovery = r;
        damage = d; postureDamage = p;
    }
}

[CreateAssetMenu(menuName = "Game/Tuning/Combat")]
public class CombatTuning : ScriptableObject
{
    public float playerMaxHp = 100f;                         // GDD
    public AttackTuning[] attacks =
    {
        new AttackTuning("light_1",       0.10f, 0.08f, 0.22f, 10f,  8f),
        new AttackTuning("light_2",       0.08f, 0.08f, 0.22f, 10f,  8f),
        new AttackTuning("light_3",       0.10f, 0.10f, 0.35f, 14f, 12f),
        new AttackTuning("light_4",       0.10f, 0.10f, 0.35f, 16f, 14f), // level 3
        new AttackTuning("heavy",         0.35f, 0.12f, 0.45f, 25f, 30f),
        new AttackTuning("heavy_charged", 0.00f, 0.12f, 0.45f, 35f, 40f), // level 4, after release
        new AttackTuning("riposte",       0.08f, 0.08f, 0.24f, 18f, 22f), // level 6
        new AttackTuning("reversed_tide", 0.20f, 0.10f, 0.35f, 20f, 22f),
        new AttackTuning("air_light",     0.08f, 0.08f, 0.20f,  8f,  6f),
        new AttackTuning("air_plunge",    0.20f, -1f,   0.30f, 22f, 25f), // active until landing
        new AttackTuning("dash_strike",   0.06f, 0.10f, 0.25f, 12f, 10f),
        new AttackTuning("deathblow",     0f,    0f,    0.90f,  0f,  0f)  // special result
    };

    [Header("Combo and attack movement")]
    public float combo_buffer = 0.20f;                       // GDD
    public float comboTransitionDelay = 0.05f;               // P
    public float comboResetTime = 0.30f;                     // P
    public float heavyHoldThreshold = 0.25f;                 // GDD, left mouse queues one normal heavy
    public int chargedHeavyLevel = 4;                        // GDD; below this, Heavy fires on press
    public float heavyTapThreshold = 0.15f;                  // GDD
    public float chargedHeavyHold = 0.60f;                   // GDD; fire on release
    public bool heavyAutoRepeat = false;                     // GDD; fresh press for every attack
    public float riposteWindow = 0.60f;                      // GDD, after perfect parry
    public float telegraphMinWhite = 0.33f;                  // GDD, 20f
    public float telegraphMinRed = 0.80f;                    // GDD, 48f
    public float reversedTideCooldown = 4.0f;                // P
    public float reversedTideLength = 3.0f;                  // P
    public float reversedTideWidth = 1.5f;                   // P
    public float lightRange = 2.2f;                          // P
    public float heavyRange = 2.5f;                          // P
    public float attackArcDegrees = 100f;                    // P
    public float aimAssistRange = 4f;                        // P
    public float aimAssistAngle = 90f;                       // P, maximum angle from input or facing
    public float light1ForwardStep = 0.3f;                   // P
    public float light2ForwardStep = 0.3f;                   // P
    public float light3ForwardStep = 0.5f;                   // P
    public float light4ForwardStep = 0.4f;                   // P
    public float heavyForwardStep = 0.5f;                    // P, also Anvil Rise
    public float reversedTideForwardStep = 1.5f;             // P, during active frames
    public float attackMoveMultiplier = 0.20f;               // P
    public float light3KnockbackSpeed = 3f;                  // P
    public float light3KnockbackTime = 0.15f;                // P
    public int maxAerialLights = 2;                          // GDD
    public float plungeSpeed = 24f;                          // P
    public float plungeRadius = 2.5f;                        // P
    public float dashStrikeDistance = 4f;                    // GDD
    public float dashStrikeStopDistance = 1f;                // P

    [Header("Parry")]
    public float parry_perfect_window = 0.10f;               // GDD, scaled
    public float parry_normal_window_end = 0.20f;            // GDD, scaled
    public float parry_spam_window = 0.30f;                  // GDD
    public float parry_spam_shrink = 0.30f;                  // GDD
    public float parry_min_window = 0.08f;                   // GDD
    public float parrySpamRecovery = 0.60f;                  // GDD
    public float parry_arc_degrees = 140f;                   // GDD
    public float parryFacingAssist = 45f;                    // P
    public float parryAssistRange = 4f;                      // P
    public float failedParryCommit = 0.10f;                  // P
    public float perfect_parry_posture_mult = 1.5f;          // GDD
    public float normal_parry_player_posture_frac = 0.25f;   // GDD
    public float guard_player_posture_frac = 0.60f;          // GDD
    public float guard_focus_drain_per_s = 5f;               // GDD
    public float attackerRecoil = 0.40f;                     // GDD
    public float guardMoveMultiplier = 0.50f;                // P
    public bool airParryEnabled = true;                      // disable for MVP

    [Header("Posture")]
    public float player_posture_max = 100f;                  // GDD
    public float player_posture_recover_per_s = 15f;         // GDD
    public float player_posture_recover_delay = 1.5f;        // GDD
    public float outOfCombatRecoveryMultiplier = 2f;         // GDD
    public float outOfCombatDelay = 4f;                      // P
    public float player_stagger_time = 1.2f;                 // GDD
    public float playerBreakDamageMultiplier = 1.25f;        // GDD
    public float playerBreakVulnerabilityAfterStagger = 2f;  // P
    public float robot_broken_time = 3f;                     // GDD
    public float boss_broken_time = 2.5f;                    // GDD

    [Header("Deathblow")]
    public float deathblow_range = 2.2f;                     // GDD
    public float forced_deathblow_range = 6f;                // GDD
    public float deathblow_duration = 0.9f;                  // GDD
    public float deathblow_impact_time = 0.40f;              // GDD; author the hero's OnDeathblowImpact event here
    public float deathblowVerticalRange = 2f;                // P
    public float deathblowApproachTime = 0.12f;              // P
    public float deathblowStandDistance = 1f;                // P

    [Header("Hit-stop, real seconds")]
    public float hitstopLight = 0.04f;                       // GDD
    public float hitstopHeavy = 0.07f;                       // GDD
    public float hitstopPerfectParry = 0.10f;                // GDD
    public float hitstopNormalParry = 0.06f;                 // P
    public float hitstopGuard = 0.03f;                       // P
    public float hitstopPlayerHurt = 0.05f;                  // P
    public float hitstopPostureBreak = 0.12f;                // P
    public float hitstopDeathblow = 0.12f;                   // P

    [Header("Giant punch")]
    public float spectacle_slowmo_scale = 0.20f;             // GDD
    public float spectacle_prompt_window = 0.60f;            // GDD, real time
    public float spectacle_assist_window = 0.90f;            // GDD, real time
    public float spectacle_success_posture = 40f;            // GDD
    public float spectacle_fail_damage = 35f;                // GDD
    public float spectacleReturnRamp = 0.15f;                // GDD, real time

    [Header("Focus")]
    public float focusMax = 100f;                            // GDD
    public float focusPerfectParry = 10f;                    // GDD
    public float focusNormalParry = 2f;                     // GDD
    public float focusPerHit = 4f;                           // GDD
}
```

```csharp
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Tuning/Camera")]
public class CameraTuning : ScriptableObject
{
    public float distance = 4.5f;                 // GDD
    public float pivotHeight = 1.5f;              // P
    public float shoulderOffset = 0.35f;          // P
    public float fovBase = 70f;                   // GDD
    public float fovRun = 78f;                    // GDD
    public float fovSmoothTime = 0.20f;           // P
    public float defaultPitch = 15f;              // P
    public float minPitch = -30f;                 // P
    public float maxPitch = 65f;                  // P
    public float stickYawSpeed = 180f;            // P
    public float stickPitchSpeed = 120f;          // P
    public float recenterDelay = 2f;              // P
    public float recenterSpeed = 45f;             // P
    public float collisionRadius = 0.25f;         // P
    public float collisionReturnTime = 0.25f;     // P
    public float minDistance = 1f;                // P
    public float lockAcquireRange = 15f;          // P
    public float lockAcquireAngle = 60f;          // P, from camera center
    public float lockReleaseRange = 25f;          // GDD
    public float titanLockRange = 52f;            // GDD, release and reacquisition
    public float lockOcclusionTime = 1.5f;        // P
    public float lockSwitchThreshold = 0.70f;     // P
    public float lockSwitchCooldown = 0.25f;      // P
    public float lockFramingPlayerWeight = 0.70f; // P
    public float lockRotationSmoothTime = 0.12f;  // P
    public float lockDistance = 5f;               // P
    public float dashPullback = 0.5f;             // P
    public float dashFov = 82f;                   // P
    public float dashBlendIn = 0.05f;             // P
    public float dashBlendOut = 0.20f;            // P
    public float wallRunRoll = 4f;                // P
    public float wallRunSideOffset = 0.35f;       // P
    public float wallRunFov = 78f;                // P
    public float wallRunBlendIn = 0.15f;          // P
    public float wallRunBlendOut = 0.20f;         // P
    public float railFov = 80f;                   // P
    public float railPullback = 0.3f;             // P
    public float titanCameraP1 = 5f;              // GDD
    public float titanCameraP2 = 6f;              // P, GDD §5
    public float titanCameraP3 = 8f;              // P, GDD §5
    public float titanTargetHeightP2 = 5f;        // P
    public float titanTargetHeightP3 = 10f;       // P
    public float titanAimHeightP2 = 3f;           // P
    public float titanAimHeightP3 = 4.5f;         // P
    public float titanCameraBlend = 0.8f;         // P
    public float parryImpulse = 0.10f;            // P
    public float spectacleImpulse = 0.25f;        // P
    public float impulseDuration = 0.15f;         // P
}
```

Copy remaining boss-combat fields from GDD §4.5 into the same `CombatTuning` asset, retaining their existing names. The snippet above covers the player controller only.

### 10.2 State machine

Use a C# state machine and one `CharacterController` movement call per simulation tick. Gameplay timers drive hitboxes; Animator matches those timers, with root motion off (**proposed**).

| State | Enter from / behavior | Exit to |
|---|---|---|
| `Idle`, `Walk`, `Run`, `Sprint` | Grounded locomotion | All grounded actions; `Fall` when leaving ground |
| `JumpRise`, `JumpFall` | Jump, double jump, wall jump, leaving ground | `Idle`/`Run` on landing, `AirDash`, `WallRun`, `RailGrind`, `Mantle`, `Attack`, `Parry` |
| `Dash` | Grounded or airborne dash; store flag for which | Previous grounded/airborne locomotion, `Attack` via dash strike, `Parry`, `WallRun` |
| `WallRun` | Valid airborne wall contact | `JumpRise` via wall jump, `JumpFall`, `Dash`, `Mantle`, `RailGrind` |
| `RailGrind` | Descend onto rail | `JumpRise`, `Dash`, `JumpFall` |
| `Mantle` | Automatic ledge detection | `Idle`/`Run` after 0.35 s; `JumpFall` if dropped |
| `Attack` | Light, heavy, aerial, plunge, dash strike; subphases Startup, Active, Recovery | Next attack, locomotion, `Dash`, `Parry`, `Deathblow` |
| `Parry` | Parry press | `Guard` if held; locomotion if released and window ends |
| `Guard` | Hold after parry window | `Idle`/`Run`/`JumpFall`, `Dash`, `Attack` |
| `Deathblow` | Fresh press with valid target; impact at 0.40 s via `OnDeathblowImpact` | Unlocked after 0.90 s; no impact at the end |
| `HitReact` | Player takes a hit; 0.20 s grounded / 0.15 s airborne (**proposed**) | Locomotion or `PostureBroken` |
| `PostureBroken` | Player posture reaches max | Locomotion after 1.2 s |
| `Slide` | Stretch only | `Run`, `JumpRise` |
| `Respawn`, `Dead`, `Cutscene` | Void, HP 0, scripted sequence | `Idle` when complete; `Dead` only to respawn |

Priority (**proposed**): `Dead` → `Respawn` → `PostureBroken` → `Deathblow` → `HitReact` → other states. Deathblow invulnerability prevents hits while it is active. Dash i-frames are a separate timer, so changing state does not shorten them.

### 10.3 Input buffering

| Input | Buffer | Behavior |
|---|---|---|
| Jump | 0.12 s (GDD) | Execute immediately if valid; otherwise keep latest press |
| Light / heavy combo | 0.20 s (GDD) | Keep one latest attack input |
| Dash | 0.12 s (proposed) | Execute at first legal cancel point |
| Parry | 0.12 s (proposed) | **Never delay a legal parry.** Execute in the same tick. If buffered because the current state blocks it, start the parry window when the parry actually executes |
| Light during dash | 0.12 s (proposed) | Starts dash strike immediately if valid |
| Deathblow | **None** | Requires a fresh press while a valid prompt exists |
| Parry during giant punch | **None** | Any fresh parry press during the spectacle window succeeds immediately |

- Buffer only a fresh Heavy press (levels 1–3) or a valid Heavy release (level 4 onward). Never create another buffered Heavy because the button remains held. Clear a pending charge when the player dashes, parries, takes damage or dies.
- Store each buffered press with a timestamp and consume it once. Expire buffers in scaled gameplay time (**proposed**).
- If several buffered actions become legal in the same tick, priority is Parry → Dash → Jump → Attack (**proposed**).
- Clear all buffers on player stagger, death, respawn, cutscene start and pause (**proposed**).
- Use Input System event timestamps where possible. Convert the event's age to the gameplay clock so a press between frames is not lost. Do not poll only at fixed physics ticks.
- Hitstop: retain presses made during hitstop until it ends, and evaluate them once gameplay resumes (**proposed**).

### 10.4 Time scale and clocks

| System | Clock | Rule |
|---|---|---|
| **Normal and perfect parry windows** | **Scaled** (`Time.time`, `Time.deltaTime`) | Perfect = 0.10 scaled s; normal ends at 0.20 scaled s. At 0.20× these last 0.50 s and 1.00 s of real time |
| **Giant-punch spectacle parry** | **Unscaled real time** | Any fresh Parry press within **0.60 s real time** succeeds; **0.90 s** with assist. Overrides the normal window and ignores spam penalty (**proposed**) |
| Movement, dash i-frames, cooldowns, wall-run, attacks, posture, deathblow windows | Scaled | Stay synchronized with character animation |
| Parry spam and spam recovery | Scaled (proposed) | Same clock as normal parry |
| Boss intro and music-synced phase sequence | Pause-aware music clock | GDD §8.1. The overall 2.67 s phase sequence and `phase_transition_stinger_01` (`SFX/Stingers`) both start with the non-final deathblow, and the sequence includes the deathblow hit-stop; the deathblow itself still lasts 0.90 s of animation time |
| Hit-stop | Unscaled, excluding pause | Hit-stop sets global `Time.timeScale = 0`; a scaled timer would never finish |
| Input buffers | Scaled | Freeze during hitstop and pause |
| Slow-mo ramp back | Unscaled | 0.15 s real time |
| UI, camera blends, Cinemachine spectacle shots | Unscaled, excluding pause | Set Cinemachine Brain and UI accordingly; explicitly pause them with the pause menu |

- All changes to time go through the single `TimeController` in GDD §13. Priority: pause → hitstop → slow-mo → normal (**proposed** priority).
- Implement a pause-aware real clock, `RealClock += paused ? 0 : Time.unscaledDeltaTime`, and use it for spectacle timing and hitstop.
- During hitstop, freeze scaled gameplay clocks. If hitstop occurs during a spectacle countdown, freeze that countdown too, then resume (**proposed**).
- When slow-mo is active, set `Time.fixedDeltaTime = baseFixedDeltaTime × timeScale`. During hitstop or pause at 0, leave the last nonzero fixed timestep unchanged. Restore time scale 1 and the base fixed timestep on death, scene unload, interruption and encounter end.
- If a parry starts before slow-mo or continues through the return ramp, keep accumulating its elapsed **scaled** time; do not restart or resize the window.
- Split integration at gameplay boundaries (dash end, jump apex, attack phase changes) when a frame crosses them. Use `y += v × dt − 0.5 × g × dt²` for vertical movement.
- If the player controller runs in `Update`, use `Time.deltaTime`. If it runs in `FixedUpdate`, use `Time.fixedDeltaTime`. Choose one and apply platform movement in the same loop.
- Pause menu must freeze both clocks; unscaled UI for the pause menu itself can still animate.

## 11. Playtest checklist

Run at 30, 60 and 120 FPS where marked "all FPS". Pass/fail values are **proposed**.

| # | Test | Pass | Fail |
|---|---|---|---|
| 1 | Run and stop on flat ground | Reaches 8.0 m/s in 0.20 ± 0.03 s; stops within 0.75 m | Sliding, sluggish start, or input ignored |
| 2 | Reverse direction while running | Turns 180° and moves the new way within 0.25 s | Noticeable pivot or loss of control |
| 3 | Walk up 30°, 45° and 55° slopes | 30° and 45° are walkable; 55° slides; no jitter on 45° edge | Sticking, bouncing, or climbing the steep slope |
| 4 | Full jump and tap jump, all FPS | Full jump 2.2 ± 0.1 m, apex 0.38 ± 0.03 s; tap clearly lower | Arc changes noticeably with frame rate |
| 5 | Coyote and jump buffer | Jump works 0.10 s after leaving edge; jump pressed 0.10 s before landing fires on landing | Extra midair jumps or missed buffered jumps |
| 6 | Ground dash and air dash | Each moves 5.0 ± 0.2 m; only 1 air dash before reset | Passing through walls or gaining dashes from enemy hits |
| 7 | Dodge red Duelist charge | A dash whose i-frames overlap impact avoids damage; a dash ending too early does not | Damage during i-frames or protection outside them |
| 8 | Wall-run entry and chain | 8 of 10 attempts by a new player attach successfully; full run ≤1.6 s and ≤13.6 m | Repeated attachment to same wall, or frequent failed entries at shallow angles |
| 9 | Wall-jump between two walls | Player crosses a 3 m gap reliably | Wall jump pushes into the original wall or camera loses the player |
| 10 | Rail and ledge | Rail ride stays at 11 m/s; jump off works; mantle completes in 0.35 s | Snapping to wrong rail, mantle through ceiling, or ledge grab when holding away |
| 11 | Moving platform and car | Standing player does not drift more than 0.05 m relative to platform; jumping inherits platform velocity | Player slides off, jitters, or launches unexpectedly |
| 12 | Main-route gaps in §9 | New player clears each suggested main-route gap in at least 9 of 10 attempts | Required route needs near-perfect timing or an upgrade |
| 13 | Light combo and heavy | Three-light combo completes smoothly; heavy feels committed; combo input 0.20 s early still chains | Dropped inputs or accidental heavy attacks on taps |
| 14 | Parry boundaries, all FPS | At 0.00 and 0.10 s: perfect; just after 0.10 and at 0.20 s: normal; after 0.20 s holding: guard | Inconsistent results between frame rates |
| 15 | Attack cancellation | Dash and parry cancel recovery immediately; neither cancels startup or active frames | Attacking makes defense feel stuck during recovery |
| 16 | Parry spam | Repeated presses within 0.30 s give windows 0.20, 0.14, 0.098, then 0.08 s; full window after 0.60 s idle | Mashing gives full perfect-parry windows continuously |
| 17 | Guard and posture | Duelist blade hit (20 posture): 0 / 5 / 12 / 20 posture for perfect / normal / guard / hit | Wrong posture or HP damage |
| 18 | Posture recovery and break | Recovery starts after 1.5 s at 15/s; break locks controls for 1.2 s; next damaging hit does +25% | Player can act during stagger or posture recovers too early |
| 19 | Deathblow | Prompts work only within 2.2 m, or 6.0 m for forced break; forced prompt never expires | Buffered pre-prompt press triggers deathblow, or a boss dies without deathblow |
| 20 | Giant punch at 0.20× | Fresh parry anywhere in 0.60 s real time succeeds; assist gives 0.90 s | Normal 0.20 s parry limit cuts off the spectacle window |
| 21 | Pause during slow-mo and hitstop | Resume restores the correct time scale; end of encounter returns to 1× | Game remains frozen or slowed |
| 22 | Hit-stop feel | Perfect parry feels stronger than light hit; no hitstop overlap lasts longer than the longest single value | Combat feels mushy or impacts feel weightless |
| 23 | Camera and lock-on | Lock-on releases beyond 25 m; camera stays out of walls; dash and wall-run offsets remain subtle | Camera clipping, motion discomfort, or hidden enemy telegraphs |
| 24 | Overall feel | At least 4 of 5 playtesters describe movement as responsive after the first traversal lane | Repeated complaints about missed jumps, missed parries or camera control |

## 12. Resolved in GDD v0.4

Historical record of recommendations made against GDD v0.3 and resolved in GDD v0.4. If a recommendation here differs from the sections above, the current values above and in [GDD.md](GDD.md) v0.6.8 apply.

| # | GDD issue | Recommendation |
|---|---|---|
| 1 | Jump height 2.2 m, apex 0.38 s and rising gravity 30 m/s² are inconsistent. 30 m/s² with 0.38 s gives 2.166 m; 30 m/s² with 2.2 m gives 0.383 s | Keep 2.2 m and 0.38 s, and state that rising gravity is derived (30.471 m/s²). Alternatively keep 30 m/s² and derive the apex time. Choose one before blocking out final gaps |
| 2 | Parry boundaries overlap at exactly 0.10 s | Add explicit inclusive/exclusive boundaries as in §7.2 |
| 3 | Parry spam rule does not say whether it shortens the perfect window or the total window, or which press receives the penalty | Define it as shortening the total parry window of the repeated press, with the perfect window scaled proportionally |
| 4 | Air parry is target tier in §4.2 and stretch in §12 | Put air parry in one tier and update the other section |
| 5 | Dash cooldown does not specify when it starts | Specify that cooldown starts at dash start |
| 6 | Dash i-frames run 0.05–0.22 s while dash movement ends at 0.18 s | Keep the values, but state that the remaining 0.04 s of protection persists after dash movement |
| 7 | GDD does not define parry timing relative to `Time.timeScale` | Add: normal parry uses scaled time; giant-punch spectacle parry uses unscaled real time |
| 8 | Player posture break does not specify when posture resets or how long the +25% vulnerability lasts | Add the reset and vulnerability rules from §7.3 |
| 9 | Left mouse is used for both light attack (click) and heavy attack (hold) | Clarify the hold behavior, or make heavy input right mouse / Y only |

---

*Written with Grok Bot, Jan 1, 2027.*

## 13. Previous dash timing

The historical §12 dash entry records the v0.4 window, **0.05–0.22 s**. The current proposed window is **0.00–0.20 s** (§3).

## 14. Traversal unlocks and gating (v0.6.1)

Traversal powers come only from boss steals and are **permanently available in passive traversal slots**; they do not occupy an active ability slot. They persist through death and reloads.

| Unlock | Source | Event IDs | Controller values |
|---|---|---|---|
| **Double jump** | Whoever fills **slot 1** | `OnAbilityAcquired(DoubleJump, girlId, 1)` | **1.6 m** upward from the current position, once per airtime (**PROPOSED**). Launch velocity **9.875 m/s**, apex **0.324 s**. Resets on landing or completed mantle only |
| **Wall run** | Whoever fills **slot 2** | `OnAbilityAcquired(WallRun, girlId, 2)` | Marked walls only; **8.5 m/s**, maximum **1.6 s / 13.6 m**. Existing values |
| **Wall jump** | Whoever fills **slot 2** | `OnAbilityAcquired(WallJump, girlId, 2)` | Jump during a wall run: **2.2 m** high, **6 m/s** away from the wall. Without along-wall input, launch angle is **62.6° above horizontal**. With along-wall input, also **8.0 m/s** tangent. Up to 3 wall runs per airtime |
| **Cliff dive and self-catch** | Whoever fills **slot 2** | `OnAbilityAcquired(CliffDiveSelfCatch, girlId, 2)` | **PROPOSED:** dive from an edge when solid ground is at least **6 m** below. Walking off a marked dive cliff starts the dive after coyote time; elsewhere, press **Left Ctrl / L3** while airborne. After a **0.10 s** tuck, descend at **10 m/s** and move forward at up to **4 m/s**. Press **Jump** from **0.10 s after the dive starts until 0.2 m above the ground** to self-catch |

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

### Routes by stage

| Stage | Available traversal | Critical path | Optional routes |
|---|---|---|---|
| T0, home-base K1, Sector 1, before boss 1 | Single jump, air dash, ledge grab | 4 m jumps, 8 m jumps + air dash, stepping platforms across former wall-run gaps. No double jump, wall run or cliff dive | Existing O1 and O2 remain reachable with starter movement |
| After boss 1, Sector 2 | Add double jump | At least one **12 m level gap**, beyond jump + air dash (**10.54 m**) and within jump + double jump + air dash (**13.92 m**), with no wall | A **5 m** raised cache platform, beyond jump + ledge grab (**4.2 m**) and within jump + double jump + ledge grab (**5.8 m**) |
| After boss 2, Sector 2 exit, Sector 3 and final approach | Add wall run, wall jump, cliff dive and self-catch | Sector 2 exit teaching route (GDD §8.2), then Sector 3: a **20 m** wall-run gap, a wall-jump crossing, and an **8 m** cliff dive + self-catch | Raised or side caches using wall run or a second dive |

Calculate reach without Twin Thrusters. Kaede's blink requires a target and cannot cross traversal gates. Before boss 2, keep drops safe. **Both MVP and Target include Sector 2** (`sector2-greybox-spec.md`). The post-boss Sector 2 exit teaches the acrobatics pack; Sector 3 requires double jump and acrobatics in both builds.

*Written with Grok Bot, Jan 1, 2027.*
