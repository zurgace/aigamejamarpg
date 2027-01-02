# Gameplay camera spec — PROPOSED tuning

> **Status:** Proposal, Jan 1, 2027, for GDD v0.7.0. Checked read-only against `zurgace/aigamejamarpg` `claude-mode` at **`556f613`**; the later commit **`d78093a`** only adds the world-style choice and does not change the scripts cited here.
> **Coordinator calls — DECIDED (coordinator), open to change if REX MODE objects:** exploration stays 3.3 m back with the right shoulder; Camera motion intensity defaults to 100%; Skybridge lock-on release stays 25 m; the mask reveal uses the fixed E4 face-and-shoulders shot; the Titan grows from 8 m to 15 m. See §7.
>
> **Every other tuned number in this document is PROPOSED**, including every other value in every table. Values quoted from the current build are identified as current values. Existing gameplay timings (deathblow, intro lengths, slow-mo windows, gear-tear) stay as they are.
> **Conventions:** All FOVs are Unity vertical FOV. Distances are metres behind the follow pivot. `f` = elapsed frames at 60 fps, counting the start as 0. Code paths are relative to `Assets/_Game/Scripts/` unless they start with another top-level folder. Events marked **new** do not exist yet.
> **Goal:** A close, low, character-focused action camera with fast but stable movement, strong feedback on parries, and short finishers. Original camera work only; nothing is reused from `zurgace/placeholder-mmo`. Character names are placeholders.

## 0. Current camera at `556f613`

### 0.1 What exists

| Area | Current behaviour | Source |
|---|---|---|
| Base rig | Distance 4.5 m; pitch starts at 12°, clamped −25° to 55°. Pivot at the hero's feet + 1.4 m, set directly each frame. Shoulder offset (0.4, 0.2, 0), vertical arm 0.4 m, right side. Cinemachine damping (0.1, 0.15, 0.2) | `Player/ThirdPersonCameraRig.cs:16-29`, `:90-95`, `:135-136` |
| FOV, idle, sprint, parkour | The rig never sets FOV. No idle pull-in, sprint or parkour framing, or automatic corridor yaw | `Player/ThirdPersonCameraRig.cs` (whole file) |
| Collision | No sphere cast, de-occluder or fade is configured | `Player/ThirdPersonCameraRig.cs:84-96` |
| Lock-on | Snaps yaw to the target's horizontal direction. Pitch stays manual. Acquires the nearest enemy, not the one nearest screen centre. Range 25 m by default | `Player/ThirdPersonCameraRig.cs:21`, `:117-125`, `:160-243` |
| Titan | Moves the pivot toward a blend of hero and boss in **every** phase, including P1 (0.25 s time constant). It computes a 6 m / 8 m distance for P2 / P3 and writes `Camera.main` directly using a per-frame 0.15 lerp, which depends on frame rate. It never changes Cinemachine's `CameraDistance` | `Player/TitanCameraFraming.cs:25-49`; added in `Greybox/Sector3ArenaBootstrap.cs:35-36` |
| Shake | Random offset added to the pivot. It does not decay during its duration. A smaller shake is ignored while a larger one runs | `Player/ThirdPersonCameraRig.cs:47-55`, `:128-135`; `Combat/GameFeel.cs:11-19`, `:28-33` |
| Hit-stop | Real-time hit-stop; overlapping requests keep the longest. The only caller is the deathblow: 0.12 s hit-stop and 0.18 shake for 0.12 s. **No perfect-parry or posture-break hit-stop or camera kick was found** | `Combat/HitStop.cs:14-50`; `Combat/DeathblowFeedback.cs:12-19`; `Combat/GameFeel.cs:32` |
| Deathblow | Starts on `KatanaCombatController.DeathblowStarted`. Duration 0.90 s, approach 0.12 s, impact at 0.40 s. The timer or the animation event calls the same once-only impact handler | `Player/KatanaCombatController.cs:23`, `:1035-1042`, `:1062-1103`; `Data/CombatTuning.cs:74-80` |
| Gear-tear | Disables the rig, then every frame places a camera at the midpoint of hand and gear + (0.6, 0.35, −1.4). It returns to the **saved** camera position over 0.5 s **after** the 2.50 s beat ends | `Flow/GearTearSequence.cs:64-93`, `:176-203`, `:269-303` |
| Ending | `EndingBeat` changes lighting and text only; it sets no ending camera | `Flow/EndingBeat.cs:17-79` |
| Events | Combat telegraphs, Titan growth, giant punch, gear-tear and cliff dive are in `Combat/CombatEvents.cs:27-51`. Parries are in `Combat/ParryResolver.cs:19` (`OnParryResolved(ContactResult, attacker, defender, attackId)`) | as listed |

### 0.2 Lock-on release distances

Proposed rule: keep the existing **25 / 30 / 52 / 40 / 44 m** values. The brief lists Skybridge as 24 m; at this commit 24 m is the **diameter** of the Sector 1 arena, and its release distance is 25 m (`docs/GDD.md:1280-1287`). Nothing in the closer framing changes these distances.

| Arena | Existing release | Code and data | Finding |
|---|---|---|---|
| Skybridge, Sector 1 | 25 m | `Assets/_Game/Resources/Boss/Sector1.asset:24`; `Bosses/DuelistContentFactory.cs:24`; `Bosses/DuelistBossController.cs:33`; `Bosses/KaedeBossController.cs:24` | **Keep 25 m**, just over the 24 m arena diameter. **DECIDED (coordinator), open to change if REX MODE objects** |
| Foundry, Sector 2 | 30 m | `Assets/_Game/Resources/Boss/Sector2.asset:25`; `Bosses/IrisBossController.cs:25`; `Bosses/RheaBossController.cs:24` | **Likely bug:** lock stores the child `Torso` (`Player/ThirdPersonCameraRig.cs:252-255`; `Greybox/Sector2FoundryBootstrap.cs:357-359`), but release uses `GetComponent` on that child (`Player/ThirdPersonCameraRig.cs:152-155`), so it falls back to 25 m. Store the boss root separately from the aim anchor |
| Sector 3, Titan | 52 m | `Assets/_Game/Resources/Boss/Sector3.asset:25`; `Bosses/ConductorContentFactory.cs:23`; `Bosses/ConductorBossController.cs:35` | Also used for acquisition (`Player/ThirdPersonCameraRig.cs:168-170`) |
| Sector 4, Miyako | 40 m | `Assets/_Game/Resources/Boss/Sector4.asset:26`; `Bosses/MiyakoBossController.cs:24` | **Likely bug:** `MiyakoBossController` is not an `ISector2Boss` (`Bosses/MiyakoBossController.cs:11`), is spawned alone (`Greybox/Sector4LanternWardBootstrap.cs:336`), and `ThirdPersonCameraRig` never lists it. From the code, she cannot be locked onto |
| Heptarch | 44 m | `Greybox/CradleChamberBootstrap.cs:230`; `Bosses/HeptarchBossController.cs:30` | Its root is 6 m above the floor (`Greybox/CradleChamberBootstrap.cs:213-214`) |
| Squad robots | 25 m | `Player/ThirdPersonCameraRig.cs:138-158`; `Data/SectorData.cs:18` | Keep 25 m |

Release currently uses horizontal distance from the player to the locked transform (`Player/ThirdPersonCameraRig.cs:119-124`). Keep that, measured to the boss root.

Proposed acquisition (**PROPOSED**): Middle mouse / R3 picks the visible enemy with the lowest score **distance / 25 + angle / 90°**, within 25 m and 90° of the camera centre. Keep the wider acquisition for the Titan (52 m) and Heptarch (44 m); add 40 m for Miyako. Prefer an enemy that is currently telegraphing by subtracting 0.25 from its score. Flick the right stick at ≥ 0.70 to switch, with a 0.25 s cooldown. On target death, switch to the nearest visible enemy within 15 m; release if none. Release after the target has been hidden for 1.5 s, except during transitions already exempt.

### 0.3 Cinemachine decision

**Cinemachine is present and used.** `Packages/manifest.json:3` lists `com.unity.cinemachine` 6.7.0, and `Packages/packages-lock.json` locks it. The rig imports `Unity.Cinemachine` unconditionally and creates a `CinemachineBrain`, one `CinemachineCamera` and `CinemachineThirdPersonFollow` at runtime (`Player/ThirdPersonCameraRig.cs:2`, `:84-95`). The comment on line 9 says it uses Cinemachine "when the package is loaded", but there is no compile guard.

**Recommendation: extend the existing `ThirdPersonCameraRig` and keep the one Cinemachine camera already there.** Do not add packages or migrate to authored virtual cameras. The rig is created at runtime in several bootstraps, and the player can read its pivot (`Player/ThirdPersonPlayerController.cs:555-568`).

- Cache the `CinemachineThirdPersonFollow` created on line 91 and drive `CameraDistance`, `ShoulderOffset`, `VerticalArmLength`, `Damping` and the virtual camera's lens FOV from one state struct.
- Make `ThirdPersonCameraRig` the **only** writer. Fold `TitanCameraFraming` into it and remove that component's direct writes. Apply collision, shake and cuts last, after the `CinemachineBrain`, through a `CinemachineExtension`.
- Add fixed cinematic shots as poses inside the same rig: on a cut, disable the brain, apply the pose, and on return re-enable it and snap the follow state.
- Movement stays relative to the gameplay pivot. Freeze the movement yaw during a cinematic cut so control returns in the same direction.
- **Cheap fallback:** add a legacy-camera switch that restores the current 4.5 m rig and skips punctuation and cinematic shots. If Cinemachine ever has to be removed, the same state struct can place `Camera.main` directly behind the pivot. That plain transform fallback is optional (about 0.5 person-day); do not build it unless needed.

Priority, highest first: death/retry reset and ending → gear-tear → deathblow → boss intro → giant-punch slow-mo → posture break → perfect parry → combat or exploration base. Collision constrains every gameplay state, and telegraph visibility overrides decorative effects. When two effects compete, use the larger offset; do not add them together.

## 1. Exploration camera — values PROPOSED unless marked decided

### 1.1 Rig values — PROPOSED

Base exploration stays **3.3 m** behind the hero with the **right shoulder (0.45 m)**, as specced: **DECIDED (coordinator), open to change if REX MODE objects**.

| State | Distance | Pivot height | Vertical FOV | Shoulder offset (right) | Default pitch | Blend in / out | Hook |
|---|---:|---:|---:|---:|---:|---|---|
| Idle, after 3.0 s (180f) still | 2.8 m | 1.30 m | 55° | 0.50 m | keep player's pitch | 1.5 s (90f) in / 0.30 s (18f) out | grounded and planar speed < 0.2 m/s |
| Walk / run (base) | 3.3 m | 1.35 m | 60° | 0.45 m | 8° down | 0.35 s (21f) | `PlanarVelocity` |
| Sprint | 4.1 m | 1.40 m | 67° | 0.40 m | keep player's pitch | 0.40 s (24f) / 0.50 s (30f) | speed above 8.5 m/s while sprinting |
| Wall-run | 4.0 m | 1.40 m | 68° | 0.60 m away from the wall | keep | 0.15 s (9f) / 0.30 s (18f) | `ThirdPersonPlayerController.WallRunStarted`, `WallRunEnded`, `IsWallRunning` |
| Wall-jump | 4.3 m | 1.45 m | 70° | 0.45 m, toward the open side | keep | 0.15 s (9f); hold until landing | `WallJump()` |
| Double jump | 3.9 m | 1.40 m | 65° | 0.45 m | keep | 0.12 s (7.2f); hold until landing | double-jump branch of the input handler |
| Cliff dive and drop shaft | 5.0 m | 1.20 m | 72° | 0.25 m | 25° down, to show the landing | 0.35 s (21f) / 0.50 s (30f) | `CombatEvents.OnCliffDiveStarted`, `OnSelfCatch`, `OnSelfCatchLanded`, `InDropShaft` |
| Dash or air dash | current + 0.4 m | current | current + 4°, max 74° | current | keep | 0.05 s (3f) / 0.20 s (12f) | `IsDashing` |

Sources for hooks: `Player/ThirdPersonPlayerController.cs:15-17`, `:38`, `:41-42`, `:94`, `:241`, `:267`, `:320-324`, `:499`, `:524-539`. Add **new** `ThirdPersonPlayerController.DoubleJumped` and `WallJumped` events. Current run speed is 8.0 m/s and sprint is 10.5 m/s (`Data/MovementTuning.cs:9-10`).

- Lower the existing vertical arm from 0.4 m to **0.20 m (PROPOSED)**. With the 8° default pitch, the camera is closer and lower than the current rig while staying near the hero's shoulders or above. The hero appears at about **40% of screen width**, seen from behind and slightly to his right. A **Camera side** option switches to the left shoulder over 0.30 s.
- Set manual pitch limits to −15° to 55° (**PROPOSED**). Keep the camera at least 0.6 m above the floor below it, except when following the hero off an edge.
- Idle framing ends immediately on movement, a combat event or lock-on.
- If sprint, double jump and dash overlap, choose the largest distance and the largest FOV.
- No camera roll. This replaces the earlier proposed 4° wall-run roll in `player-controller-tuning.md` §8.
- On a wall-run, place the camera 0.6 m toward the open side regardless of the chosen shoulder. The Sector 1 floating-building view (`docs/design/sector1-greybox-spec.md:347`) can remain a one-off trigger at 5.5 m.

### 1.2 Follow damping — PROPOSED

Use a single damping stage. Compute the follow point in the rig and set Cinemachine's own `Damping` to zero once the custom damping is active, otherwise the two stages add up.

| Axis / state | Smooth time | Limit |
|---|---|---|
| Exploration, lateral (camera X) | 0.08 s (4.8f) | max lag 0.6 m |
| Exploration, forward (camera Z) | 0.12 s (7.2f) | max lag 1.0 m at sprint |
| Exploration, vertical | 0.18 s (10.8f) | max lag 0.8 m |
| Combat and lock-on | 0.05 s lateral, 0.07 s forward, 0.10 s vertical | max lag 0.5 m |
| Cliff dive | 0.20 s vertical | max lag 1.5 m; keep landing area visible |

Use `Vector3.SmoothDamp` in camera-local axes. Snap without damping on retry, respawn, teleport, scene load, or any displacement over 6 m in one frame (**PROPOSED**). At sprint, add up to 0.8 m of look-ahead along the movement direction, blended over 0.4 s (**PROPOSED**); no look-ahead while locked on.

### 1.3 Corridor auto-framing — PROPOSED

Sectors are linear corridors (`docs/GDD.md:750`). World marks them with `CameraCorridor` trigger volumes carrying a direction. MVP can use one trigger per straight segment.

1. Auto-framing runs only inside a marked corridor, only while the hero moves forward at more than 2 m/s, and only after **1.5 s (90f)** without camera look input.
2. Ramp strength from 0 to full over **0.75 s (45f)**. At full strength, close the remaining angle at a rate equivalent to **20% per 0.2 s**, capped at **30°/s**. Ignore errors under **5°**. Pitch returns toward 8° at no more than **10°/s**, and only if it is more than 15° away from 8°.
3. Choose the corridor direction that matches the hero's movement, forward or backward, and keep it until the hero has moved the other way for 0.5 s.
4. Any look input (mouse delta above 0.01, or stick above 0.15) **stops auto-framing on that frame** and restarts the 1.5 s delay.
5. Disabled when locked on, in combat, during cinematics, while the hero stands still, or when the hero moves toward the camera (more than 110° from camera forward).
6. Settings: **Auto camera in corridors**, default **On**.

### 1.4 Collision and obstruction — PROPOSED

- Cast a **0.25 m** sphere from the hero pivot to the desired camera position against world geometry only. Ignore triggers, the hero, enemies and operator holograms. Also cast along the shoulder offset so it cannot cross a wall.
- On a hit, stop **0.10 m** before the surface. **Pull in immediately**, in the same frame. Wait **0.10 s (6f)** after the path clears, then return over **0.35 s (21f)**.
- In tight corridors, first reduce the shoulder offset toward 0, then shorten distance. Do not flip shoulders automatically during normal play.
- Preferred minimum distance is **1.0 m**. If the wall is closer, continue inward rather than entering the wall.
- Below **1.2 m**, fade the hero to **35%** opacity; restore above **1.6 m**. Fade over 0.10 s.
- If a marked pillar or scenery object blocks the line to the hero or a telegraphing enemy, fade that occluder to **25%** when the level allows it; otherwise move the camera. Restore opacity over 0.20 s.
- Raise the camera by up to **0.6 m** only if raising it clears the obstruction and the ceiling allows it.

## 2. Combat camera — all values PROPOSED

Enter combat when an active `SquadDirector` has live enemies engaged, a boss fight starts, or the player locks on. Leave **1.5 s (90f)** after the last active enemy is gone and no telegraph is active. Blend into combat over **0.30 s (18f)** and back to exploration over **0.60 s (36f)**.

### 2.1 Framing — PROPOSED

| State | Distance | Pivot height | Vertical FOV | Shoulder offset | Default pitch |
|---|---:|---:|---:|---:|---:|
| Combat, 1–2 enemies, free or locked | **3.8 m**; +0.12 m per metre of target separation above 4 m, max **4.6 m** | 1.40 m | **62°** | 0.40 m | 10° |
| 3 or more active enemies | **5.0 m**, max **5.8 m** | 1.65 m | **70°** | 0.30 m | 14° |
| Off-screen ranged token holder, or emergency telegraph framing | up to **6.2 m** | 1.75 m | up to **78°** | reduce toward 0.15 m if needed | up to 18° |

The current lock-on design is 5.0 m (`docs/design/player-controller-tuning.md` §8), so the duel framing is tighter.

### 2.2 Soft lock-on with a target group — PROPOSED

Keep the player's yaw and pitch when unlocked, apart from §2.4. When locked, blend toward group framing over **0.25 s (15f)**. Use anchors at the hero's chest (1.35 m) and each enemy's chest or core.

| Group member | Base weight |
|---|---:|
| Hero | **0.60** |
| Locked target | **0.30** |
| Current telegraphing token holders, shared | **0.10** |
| Other active enemies | 0 for the aim point; used only to decide distance and FOV |

If no enemy is telegraphing, give that 0.10 to the hero.

- The position pivot follows the hero; the **aim point** is the weighted group centre. Limit the aim point to **1.5 m** horizontally from the hero in human-scale fights.
- Rotate toward the locked target, blended 80% toward the target and 20% toward the group direction, using smooth time **0.12 s**, capped at **360°/s**. Ignore yaw changes under **1°**. If the hero and target are closer than 0.75 m horizontally, hold the previous yaw.
- Locked pitch moves toward the pitch that shows both anchors, clamped to **0°–30°** for human-scale fights, smooth time **0.20 s**.
- With the right shoulder, the hero sits around **35–40%** of screen width and the target around **55–65%**.
- **Soft:** the lock does not switch when another enemy starts attacking, except when the current target dies. Small manual camera input while locked may add up to **15°** of temporary yaw, which returns after 0.5 s; a larger flick switches targets.

### 2.3 Pull-back and attack tokens — PROPOSED

Count **active enemies** as live, engaged enemies within **25 m** across all active squads. Engaged cloaked Lancers still count. Waves not yet spawned do not count.

| Trigger | Response | Timing |
|---|---|---|
| 3 or more active enemies | Use the 3+ framing in §2.1 | Out over **0.30 s (18f)**. Return only after the count is 2 or fewer for **1.0 s (60f)**, then over **0.60 s (36f)** |
| The single ranged-token holder is outside the safe frame, behind the camera, or occluded | Use off-screen ranged framing and turn toward that attacker as §2.4 describes | Start before the telegraph when the pre-check below is used; otherwise on `OnEnemyAttackStarted`. Hold until the ranged token is released, plus **0.50 s (30f)** |

Read tokens from `SquadDirector` across the scene: `HoldsToken`, `HoldsRangedToken` (`Enemies/SquadRobot.cs:47-49`), `TryAcquireToken` (`Enemies/SquadDirector.cs:116-141`). The rules remain those of [robot-arsenal-spec.md](robot-arsenal-spec.md) §5: at most two attackers, one ranged attacker, one red attack, and at most one token holder outside the camera view. The camera never grants or removes a token.

- The ranged token lasts through startup, projectiles in flight, chakram hover and return, and glyph eruption. Do not end the pull-back on `OnEnemyAttackActive`.
- For a returning chakram, also track the chakram itself. For a glyph, raise the pitch enough to show the whole floor circle and a way out of it.
- A boss with adds uses the larger of its own framing and the squad framing.
- If both triggers apply, take the larger distance and FOV; do not add them.

### 2.4 Telegraph visibility — hard rule

**The camera must never hide a white `#FFFFFF` (parry) or red `#E0402F` (dodge) telegraph.** This applies to the enemy's telegraph point (visor or weapon), active projectiles, and floor telegraphs at the hero's feet. No post-process, fade, letterbox, shake or foreground object may cover them. Comfort settings never disable this rule.

Safe frame (**PROPOSED**): viewport **x 0.10–0.90, y 0.12–0.85**, excluding the boss bar and other fixed HUD areas. The hero's pivot must also stay inside it.

1. **Before granting a token:** after choosing a move and before `TryAcquireToken`, test the candidate against the current view. Prefer a candidate already in the safe frame with a clear line from the camera. If none is visible, choose the candidate the camera can bring into view fastest and start correcting the camera during the existing gap between attacks. Keep the chakram rule that a Lancer throws only while visible.
2. **When a telegraph starts** (`CombatEvents.OnEnemyAttackStarted`): cancel any decorative push-in that would interfere. If every active telegraph is already inside the safe frame, do nothing else.
3. Otherwise solve in this order, using the smallest change that works (**PROPOSED**): **(a)** centre the shoulder offset; **(b)** widen FOV up to **78°**; **(c)** extend distance up to **6.2 m** (giant caps in §2.6); **(d)** raise pitch up to **22°**, or **30°** for giants; **(e)** rotate yaw toward the telegraphing enemy, preferring red, then the earliest contact; **(f)** fade or bypass an occluder using §1.4.
4. If camera motion would push a visible telegraph out of the safe frame, stop that motion. A telegraph behind the camera cannot be shown by widening; solve that case before the telegraph starts, using step 1.
5. **Guarantee before the attack:** if the camera has not brought the candidate into a valid view before the telegraph begins, do not start that attack from that robot; try another candidate or wait. Apply the same pre-check to boss attacks. Once a telegraph has started, its colour and full warning time continue unchanged.
6. If a telegraph or projectile later leaves the safe frame, correct within **0.10 s (6f)**; if necessary, make one cut to a prevalidated gameplay view showing the hero and the telegraph. Show the edge cue on the first frame.
7. If the player manually turns the camera away during a telegraph, show the edge cue immediately. While the player holds manual look, do not rotate automatically; once released, restore visibility.

The current robot sets its colour and raises `OnEnemyAttackStarted` together (`Enemies/SquadRobot.cs:446-455`). White warnings are at least 20f and red at least 48f (`robot-arsenal-spec.md` §2).

### 2.5 Off-screen edge cues

Keep the directional audio cue and indicator rule (GDD §9.1, `docs/GDD.md:1651`) and the chakram indicator (`robot-arsenal-spec.md` §4.4).

Current code has only text labels for the test dummy and one boss (`UI/CombatHud.cs:120-126`, `:170-177`); `robot-arsenal-spec.md` §5.1 records that no squad off-screen indicator exists. Add the missing indicators in build step 4.

- **PROPOSED:** 48 px icon at 1920×1080, inset **56 px** from the screen edge. White diamond for white, red triangle for red, using the telegraph colours. Point toward the attacker; for a chakram or other live projectile, point toward that projectile.
- Show on the same frame the telegraph leaves the safe frame or becomes occluded, and keep it until the hostile effect ends. One icon per threat.
- Keep edge cues visible during deathblows and giant-punch shots whenever another threat is active. Comfort settings do not affect them.
- Miyako's curse pips and heal warning must remain visible and uncovered.

### 2.6 Large bosses — PROPOSED

**DECIDED (coordinator), open to change if REX MODE objects:** Astra or Vela grows to **about 8 m in P2 and 15 m in P3** (`docs/design/boss-sector3-astra.md` §6.4; scales 4 and 7.5 in `Data/TitanModuleData.cs:9-10`). The Heptarch is a separate boss and remains about **12 m** (`Greybox/CradleChamberBootstrap.cs:213-214`). Drive framing from the boss's actual bounds.

| Boss | Distance | Pivot height | Vertical FOV | Shoulder offset |
|---|---:|---:|---:|---:|
| Astra / Vela P1 | 3.8–4.6 m | 1.40 m | 62° | 0.40 m |
| Titan P2, about 8 m | **7.0 m**, max 10 m | 2.0 m | **68°** | 0.60 m |
| Titan P3, about 15 m | **10.0 m**, max 14 m | 2.8 m | **74°** | 0.80 m |
| Heptarch, about 12 m, all phases | **9.0 m**, max 13 m | 2.4 m | **72°** | 0.70 m |

**Giant-framing recheck for 8 m and 15 m:** keep the distances above. This is a geometric check, not a Unity test. With the camera directly behind the hero and the boss root 5 m in front of the hero, P2 at 7.0 m camera distance and 2.0 m height spans about **42.5°** from the hero’s feet to the Titan’s head (FOV 68°); P3 at 10.0 m and 2.8 m spans about **54.8°** (FOV 74°). The P3 body is 8 m wide (`boss-sector3-astra.md`), so the hero is normally at least about 4–5 m from its root. In that P3 case, a centred view aims about **11.7° upward**. If the head leaves the frame, the existing priority still keeps the hero and nearby floor telegraphs visible. Both maximum pull-backs (10 m P2, 14 m P3) remain subject to camera collision near the edges of the 48 × 48 m Titan arena. The 52 m Sector 3 lock-on release is unchanged.

- Giant aim weights: hero 0.65, active attacking limb or core 0.25, other anchors 0.10. Pitch usually sits between **−8° and 12°**. Priority: hero → floor telegraphs near the hero → the limb that is telegraphing → core → rest of the boss. The top of a giant's head may leave the frame when the hero stands close; its telegraph may not.
- If adds make 3 or more active enemies, add **1.0 m**, within the maximum.
- Unless the fixed growth shot in §3.4 is used, blend between Titan phases over **0.8 s (48f)** on `OnTitanGrowthStarted`.
- On `OnTitanGauntletLanded`, blend over **0.3 s** to **6 m**, aim about **2 m**; return over **0.4 s** if the break expires. Use the same for the Heptarch core-down.
- Measure lock-on horizontally to the floor position below the boss root. Exclude the giant's own body from camera collision; if its body blocks the hero, swing to the side by up to 20°.
- Heptarch: the dome is 24 m high at the centre and 16 m at the rim. Keep the camera inside it.

## 3. Punctuation moments — all tuned values PROPOSED

Camera offsets are at 100% comfort. Shake amplitude is in metres, applied as a decaying offset to the rendered camera only. Call the existing `Shake(amplitude, seconds)`, which keeps the stronger shake when two overlap.

**Timers:** punctuation uses unscaled real time and freezes when the pause menu is open. Deathblow cuts follow the deathblow's own clock and hold during its hit-stop. Intro timers follow each boss's existing intro timer.

Add **new** events only where none exist:
- `CombatEvents.OnPostureBreak(GameObject enemy, bool forced)`, raised once from each enemy's and boss's break and forced-break entry, for example `Bosses/DuelistBossController.cs:732-748` and `Enemies/SquadRobot.cs:774`. Until then, poll `ICombatTarget.IsBroken`.
- `CombatEvents.OnBossIntroStarted(GameObject boss, bool isRetry)` and `OnBossIntroEnded(GameObject boss, bool skipped)`, raised where each boss enters and finishes its intro. The cinematic spec names similar events `OnBossIntroStarted(bossId, isRetry)` and `OnBossCombatStarted`; use one shared definition for both specs.
- `CombatEvents.OnGiantPunchEnded(GameObject boss, bool success)`, raised from both bosses' `EndSpectacle`, because the Heptarch miss does not emit `OnParryResolved` (`Bosses/HeptarchBossController.cs:596-616`).

Only one system triggers each hit-stop. `HitStop.Pulse` keeps the longest remaining duration (`Combat/HitStop.cs:14-23`).

### 3.1 Perfect parry — PROPOSED

Hook: `ParryResolver.OnParryResolved` with `ContactResult.Perfect` and the defender equal to the hero (`Combat/ParryResolver.cs:5-19`). Do not also use the boss or robot parry events.

| Time | Action |
|---|---|
| 0 s (0f) | `HitStop.Pulse(0.0667 s)`, **4f**. Start push-in |
| 0–0.05 s (0–3f) | Distance **−0.35 m**, FOV **−4°**. Shake **0.06 m for 0.10 s (6f)** |
| 0.05–0.10 s (3–6f) | Hold |
| 0.10–0.30 s (6–18f) | Ease back |

Normal parry and guard: no camera push-in. Projectile reflections use the same perfect-parry effect. Cooldown **0.15 s** between visual push-ins. Against giants, keep the FOV change but reduce the distance change to **−0.20 m**. If another telegraph is active, reduce or skip the push-in per §2.4. If the parry also breaks posture, play only the posture-break effect.

### 3.2 Posture break — PROPOSED

Hook: new `OnPostureBreak`. Add `HitStop.Pulse(0.0833 s)`, **5f**, for a normal break.

| Time | Action |
|---|---|
| 0–0.08 s (0–4.8f) | Distance **−0.55 m**, FOV **−6°**; shake **0.12 m for 0.15 s (9f)** |
| 0.08–0.20 s (4.8–12f) | Hold; deathblow prompt remains readable |
| 0.20–0.55 s (12–33f) | Return |

Giant bosses: FOV **−3°**, no inward distance change, shake **0.15 m for 0.18 s (10.8f)**; then use the core-down framing of §2.6. Player posture break: shake only, **0.08 m for 0.12 s (7.2f)**.

### 3.3 Deathblow — cut at impact

**Frame 13 is the 30 fps animation frame.** `docs/animation/anim-refs/hero_deathblow.md` counts from frame 1: (13 − 1) / 30 = **0.40 s** (lines 26–28). At 60 fps that is **24 elapsed frames**. The code agrees: `Data/CombatTuning.cs:76-77` sets duration **0.90 s (54f)** and impact **0.40 s (24f)**; `Player/KatanaCombatController.cs:1073-1075` fires the impact when the timer reaches it, and the animation event uses the same handler (`:1090-1103`). **Cut on the impact event, never on a separate 13-frame timer.** Cutting at 13 elapsed frames at 60 fps would cut at 0.217 s, before the hit.

All camera values below are **PROPOSED**.

| Deathblow time | Shot | FOV | Shake | Hook |
|---|---|---|---|---|
| 0–0.12 s (0–7.2f) | Stay on gameplay camera during the approach | unchanged | 0 | `KatanaCombatController.DeathblowStarted` |
| 0.12–0.40 s (7.2–24f) | Cut to fixed rear three-quarter shot, **3.0 m** from the pair's midpoint, **1.50 m** high. Show the hero from behind, the katana and the target's weapon or armor lock | **50°** | 0 | `DeathblowStarted`, stored target |
| At impact, **0.40 s (24f; 30 fps frame 13)** | Hard cut to a fixed closer three-quarter shot on the **same side**, **2.3 m** from the contact point, **1.40 m** high, framing blade contact and sparks | **45°** | existing **0.18 m for 0.12 s (7.2f)** | `DeathblowFeedback.OnDeathblowImpact` |
| Hit-stop, +0.12 s real time | Hold the impact shot | unchanged | existing | existing `HitStop.Pulse(0.12f)` |
| 0.65–0.90 s (39–54f) | At 0.65 s, cut back to the gameplay camera on the same side | base | 0 | deathblow timer |

- The whole deathblow remains 0.90 s plus the existing hit-stop, about **1.02 s** real time, matching trailer B07.
- Both shots stay on the side nearer the current camera, within 35–70° behind the hero's facing direction, so the hero's eyes are not shown. Do not mirror the animation.
- Giant bosses: first shot is the existing three-quarter side shot **4 m** from the core and **1.8 m** high, FOV **50°**; at impact cut to **3.5 m** from the core, **1.8 m** high, FOV **50°**. After a non-final Titan deathblow, hand over to growth framing. On the final Titan deathblow, cut to a wide shot for the 1.2 s shrink, then gear-tear.
- Final Heptarch deathblow: the first shot is E0. After impact, hold the core shot until 0.90 s, then cut to E1.
- If the first side is blocked, test the other rear three-quarter side before starting. If both are blocked, stay in the gameplay camera and use FOV −5° at impact.
- **Squad robots:** use the full sequence for the last robot of a squad. For other robots, stay in gameplay and apply FOV −5° and distance −0.4 m at impact, returning by 0.90 s. If another enemy is telegraphing when a robot deathblow starts, stay in gameplay.

### 3.4 Boss intros — camera values PROPOSED

Use fixed shots and cut at the existing nameplate time. Keep every existing intro duration. During the final **0.40 s (24f)**, cut to the lock-on camera behind the hero if a blend would swing around a girl; otherwise blend directly. No shake during intros. Retries use one fixed two-shot from behind the hero, with the nameplate at the start.

| Boss | Existing length and hook | First shot | Second shot, from nameplate | Return | Retry |
|---|---|---|---|---|---|
| **Lian** (also Kaede, Mireille) | **5.33 s = 16/3 s (320f)**; `Bosses/DuelistBossController.cs:153-163` | 0–2.67 s (0–160f): fixed wide shot, **6.0 m** from her, **1.60 m** high, FOV **50°**, showing her stance and glaive | 2.67 s (160f): cut to rear over-the-shoulder shot behind the hero, **4.5 m**, FOV **55°**, her salute centered | 4.93–5.33 s | **2.67 s (160f)** |
| **Iris** | Design **6.00 s (360f)**; `boss-sector2-iris.md` §7.1. **Code ends her intro at 2.67 s** (`Bosses/IrisBossController.cs:166-168`); fix that to 6.00 s before syncing the camera; **in progress in Unity** | 0–3.00 s (0–180f): fixed wide shot, **7.0 m**, **1.70 m** high, FOV **55°**, including the ring she tosses | 3.00 s (180f): cut to rear over-the-shoulder shot behind the hero, **4.5 m**, **1.60 m** high, FOV **55°**, showing her bow and kicking stance | 5.60–6.00 s | **3.00 s (180f)** |
| **Astra** | **6.40 s (384f)**; `Data/TitanModuleData.cs:27-29` | 0–3.20 s (0–192f): fixed wide shot, **10.0 m**, **1.80 m** high, FOV **60°**, showing human-size Astra, her astrolabe and the Titan Core behind her | 3.20 s (192f): cut to rear shot behind the hero, **4.5 m**, FOV **55°**, Astra and the core visible | 6.00–6.40 s | **3.20 s (192f)** |
| **Titan** | No separate intro; Astra is human-size during hers. Growth runs within **6.40 s (384f)** from the non-final deathblow start | 0–0.90 s: deathblow camera. At **0.90 s (54f)**, `OnTitanGrowthStarted`: cut to a fixed wide shot **16 m** from the growth marker, **2.0 m** high, FOV **65°**, showing the hero and her full height | Hold through growth; `OnTitanGrowthEnded` at **3.30 s (198f)** | Cut or blend **0.80 s (48f)** to the new giant framing, ending at **6.40 s** | No replay |
| **Miyako** | **6.00 s (360f)**; nameplate at 3.00 s; `Bosses/MiyakoBossController.cs:168-171` | 0–3.00 s: fixed eye-level wide shot among the lantern posts, **6.5 m**, **1.60 m** high, FOV **52°**; she taps her staff at 1.0 s | 3.00 s: cut to **4.5 m**, **1.60 m** high, FOV **55°**, from behind the hero; face, shoulders and staff in view | 5.60–6.00 s | **3.00 s (180f)** |
| **Heptarch** | **6.86 s = 48/7 s (about 411.4f)**; `Bosses/HeptarchBossController.cs:215-220` | 0–3.43 s: fixed wide shot near the entrance, **28 m** from the engine's centre mark, **3.0 m** high, FOV **60°**, showing the engine and operator plinths | 3.43 s (24/7 s): cut to **18 m**, **1.50 m** high, FOV **65°**, behind the hero, showing all four arms spread and the core | final 0.40 s | **3.43 s** |

Keep the Titan growth shot at **16 m**, **2.0 m** high and FOV **65°** for both transitions. At 8 m the Titan spans about 27.7°; aim about **7° upward**. At 15 m she spans about 46.2°; aim about **16° upward**. Choose the fixed aim before the cut to match the target height, so the full 15 m body fits with margin. If a growth wide shot does not fit, use the normal giant blend instead. Skipping an intro cuts straight to the lock-on camera and clears the cinematic state. Vela reuses Astra's and the Titan's shots.

### 3.5 Titan giant-punch slow-mo parry — PROPOSED

Applies to Astra and Vela (`Bosses/ConductorBossController.cs:627` wind-up, `:842-852` slow-mo) and to the Heptarch's core overdrive punch (`Bosses/HeptarchBossController.cs:358`, `:560-572`).

| Time | Camera | FOV | Shake | Hook |
|---|---|---|---|---|
| Wind-up, **1.20 s (72f)** | Adjust within the giant camera so the fist, its white flash, the hero and the floor impact area are visible | giant FOV, up to **+3°** | 0 | `OnGiantPunchWindupStarted` |
| Slow-mo start to **0.12 s (7.2f)** real time | Blend to a three-quarter side camera **4.5 m** from the hero, **1.30 m** high, 40° off the line from hero to boss. Frame the hero from his rear side, the raised katana and the incoming fist | **60°** | 0 | `OnGiantPunchSlowMoStarted`; game time drops to 0.20× |
| Rest of prompt: to **0.60 s (36f)**, or **0.90 s (54f)** with assist | Hold position while keeping the fist and hero framed | **60°** | 0 | existing prompt |
| Success | Move back **+0.20 m** over **0.05 s (3f)** as the fist is knocked away; hold until **0.25 s (15f)** after success | **64°** | **0.22 m for 0.15 s (9f)** | `ParryResolver.OnParryResolved` Perfect; new `OnGiantPunchEnded` |
| Miss | Hold the side shot for **0.25 s (15f)** | **68°** | **0.18 m for 0.15 s (9f)** | new `OnGiantPunchEnded` |
| After the outcome hold | Blend back to giant framing over **0.30 s (18f)** | giant FOV | 0 | same |

- Keep the existing time-scale code. **Do not add a separate hit-stop** during the spectacle: both spectacle controllers write `Time.timeScale` every tick (`Bosses/ConductorBossController.cs:855-881`, `Bosses/HeptarchBossController.cs:574-580`), which would fight `HitStop`. Suppress the normal perfect-parry push-in during this sequence.
- If the success breaks posture, go from the side shot to the core-down framing.
- Double punch: if the second wind-up starts during the return, reverse smoothly from the current pose and stay on the same side.
- The side camera must keep the white fist visible for the entire prompt. If the chosen side is blocked, use the other side; if both fail, stay in the wide giant camera.
- Pause freezes the camera. Death, retry or scene change restores the gameplay camera immediately.

### 3.6 Gear-tear — camera values PROPOSED

Keep the design timing in GDD §2.2 (`docs/GDD.md:301-313`).

| Time | Camera | FOV | Shake | Hook |
|---|---|---|---|---|
| 0–0.90 s (0–54f) | Fixed close shot **1.5 m** from the midpoint of the astral hand and the gear, **0.35 m** above that midpoint | **45°** | 0 | `OnBossGearTearStarted` |
| 0.90–1.30 s (54–78f) | Hold the same shot as armor and tech break away | **45°** → **42°** over 0.05 s (3f) | **0.08 m for 0.10 s (6f)** | `OnBossGearTear` |
| 1.30–2.00 s (78–120f) | Cut to a fixed close shot **1.1 m** from the astral hand | **40°** | 0 | `OnBossGearAcquired` |
| 2.00–2.50 s (120–150f) | Cut back to the live gameplay camera at 2.00 s | gameplay | 0 | `OnBossGearTearEnded` at 2.50 s |

Compute each fixed shot once at its cut. The current code moves the camera every frame (`Flow/GearTearSequence.cs:269-281`); replace that. Also fix the return blend, which currently adds 0.5 s after the beat and blends to a saved position (`:176-203`). Astra and Vela start this beat only after shrinking, as now. The Heptarch has no gear-tear. Only armor and tech come off; she stays in her full-coverage plug suit. A skip ends the camera immediately.

### 3.7 Mask reveal — ending E4

Follow `cinematic-spec.md` §6 for E0–E3 and all ending times.

| Ending time | Camera | FOV | Shake | Hook |
|---|---|---|---|---|
| 12.00–13.00 s (720–780f) | Hold E3 while the chamber light turns red | 50° | 0 | existing `EndingBeat` clock |
| **13.00–18.00 s (780–1080f)** | **Hard cut to fixed E4** at **(0.65, 1.60, 11.8)**, looking at **(0, 1.58, 13.2)**. Frame only her face and shoulders. No push-in, pan, tilt or roll | **32°** | 0 | add a branch at 13.0 s in `Flow/EndingBeat.cs`, or the cinematic spec's `OnCinematicExpression(chosenId, possessive)` |
| 18.00 s (1080f) | Hard cut to black | — | 0 | existing ending clock |

The mask reveal uses **one fixed E4 face-and-shoulders shot**, not the former slow push-in: **DECIDED (coordinator), open to change if REX MODE objects**. `cinematic-spec.md` §6.1–6.2 now matches. E4 is beside the hero, so his head does not cover her face and his own face is not in frame. Set a fixed height offset per character to match her face; do not track her.

Current `EndingBeat` uses unscaled time and does not pause its clock during the deathblow hit-stop (`Flow/EndingBeat.cs:29-31`). Use the existing ending as the fallback until the ending cameras are built.

## 4. Lighting and readability — Synthwave

REX MODE picked **Synthwave** on Jan 1, 2027 at 3:50 PM ET (`concept-art/world/2027-01-01/style-directions/PICK.md` at `d78093a`). It is a cyan-dominant grid that dims near combat, with a sunset skybox, chrome and low bloom. Telegraph colours remain **white `#FFFFFF`** and **red `#E0402F`**. The earlier concept image used a magenta grid; REX MODE's chosen direction replaces that with the cyan-dominant grid. All numeric values in this section are **PROPOSED**.

1. **Dim backgrounds behind telegraphs.** Start dimming the grid when a squad or boss fight starts, over **0.30 s (18f)**, to **30%** of its exploration emission. Restore over **0.80 s (48f)** after combat ends. Keep combat floors dark navy. Dim grid lines on walls and distant scenery behind the arena too.
2. **Camera bias.** The camera should not leave a bright grid or the sunset directly behind a telegraphing enemy. Among otherwise equivalent positions, prefer a view where the enemy is backed by a dark wall, shadow or dimmed structure. World provides a preferred dark-background direction per arena. Before the fight and when acquiring a new lock, test the base yaw and yaws **±15°** and **±30°**; choose the smallest change whose background samples behind the enemy are dark.
   - During a telegraph, do **not** swing the camera just to improve the background. Telegraph visibility (§2.4) and player input always win.
   - Where the sunset cannot be avoided, give every telegraph a thin **dark keyline** around its existing colour, and add dark backdrop geometry or locally dim the sky in that arena. Do not change telegraph colours. Keep the orange-red part of the sunset out from directly behind red telegraphs.
   - Use the same preference when choosing positions for boss intros, deathblow cuts and giant-punch shots. Choose between fixed positions; do not pan.
3. **Low bloom.** Use URP bloom intensity **0.35** and threshold **1.1** in combat so white telegraphs stay crisp. Telegraph materials are unlit and keep their exact colours. Disable motion blur and depth of field during gameplay.
4. **Chrome.** Keep chrome to small trim. Tint its reflections cyan, blue or dark violet. As a starting point, cap chrome brightness in combat to **70%** and use roughness no lower than **0.35**. No chrome highlight may look like a white or red telegraph. Limit reflections of telegraphs on chrome. Check chrome from every proposed camera angle, including giant and deathblow shots, because moving the camera changes reflections.
5. **Astral hand.** The hand is cyan **`#00F0FF`** and can blend into the cyan grid. Keep its colour, but give it a thin dark outline or dark translucent edge and keep the constellation lines visible. Dim the grid behind the hero as well as behind enemies. Use a dark background behind the hand in gear-tear close-ups. Do not make the hand white.
6. **Magenta.** The chosen girl's magenta **`#E83BD0`** stays off combat floors: no magenta grid lines, decals, floor lights or floor reflections in arenas or squad areas. Her own magenta accent remains on her and her UI.
7. **Ending and exposure.** Keep the ending's red shift at 12.00–13.00 s; it is not a combat telegraph. Keep her face readable against a darker background in E4. Use fixed exposure and do not animate colour filters on parries. The comfort slider does not change lighting.

Acceptance check: in each sector, capture a white and a red telegraph on the floor and on an enemy, with the hero's astral hand in frame, from the duel, squad and giant cameras. Both telegraphs and the hand must be distinguishable without relying on HUD text.

## 5. Framing rules and comfort

- **Hero:** he stays faceless. Never frame his eyes or face close up. Use rear, rear three-quarter and wide shots. If a collision or cinematic choice would put the camera in front of his face within **3 m (PROPOSED)**, choose another position or fade the hero as in §1.4. Do not add an idle camera that circles to his front.
- **Girls:** all are clearly adult. Use fixed shots and cuts for authored shots of them. No lingering camera and no slow pans, orbits or tilts over a body. Gear-tear frames only the hand and the gear (`docs/GDD.md:317`). Normal gameplay tracking follows player movement and remains allowed.
- **Livestream-safe:** authored shots stay around eye level or use wide framing. No low angles aimed under clothing, no nudity, no sexual framing and no gore. Keep the existing outfit rules.

### 5.1 Comfort option

Place these controls in the pause menu **directly after Hide ending subtitles** (`Flow/PauseMenu.cs:141-147`). Add them to both the development and release layouts, and update `PauseButtonCount` and keyboard/gamepad navigation.

| Control | Range | Default |
|---|---|---|
| **Camera motion intensity** | slider **0–100%**, in steps of 10%; scales camera shake, FOV and distance push-ins, parry and posture kicks, and traversal FOV changes | **100%** — **DECIDED (coordinator), open to change if REX MODE objects** |
| **Hit-stop zoom** | On / Off | **On** |

- At 50%, a −4° parry push becomes −2° and a 0.12 m shake becomes 0.06 m. At **0%**, there is no shake and no decorative push-in.
- **Hit-stop zoom Off** disables the visual push-in on perfect parries, posture breaks and deathblow impacts. Gameplay hit-stop itself remains, so combat timing does not change.
- At 0%, skip decorative deathblow cuts and stay on the gameplay camera. The giant-punch sequence also stays on the normal giant camera, which still shows the fist. Boss intros and the ending still use their fixed story shots.
- Base framing, collision, lock-on, pull-backs, edge cues and telegraph visibility are **never** reduced by this setting.
- Persist as `settings.cameraIntensity` and `settings.hitStopZoom`. Apply changes immediately.
- Replace the current **Shake: On/Off** button with these controls. Migration: if `settings.shake` was off, set camera motion intensity to **0%** and hit-stop zoom to **Off** for that player. Otherwise use the defaults. Apply the intensity in `ThirdPersonCameraRig.Shake` so existing callers are covered too.
- Put camera side (default right) and corridor auto-framing (default on) in the separate settings page.

### 5.2 Trailer

The official FAQ (https://joinaigamejam.com/community.js, checked Jan 1, 2027) says: **"Provide at least 15 minutes of gameplay with a clear start and finish. A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips. For example, 59 seconds can qualify, but 63 seconds is too long. A cover image is required. A YouTube thumbnail counts."**

It also says: **"Yes. Several unedited gameplay clips can add up to at least 30 seconds. For example, two unedited 15-second clips in a 59-second trailer can qualify. Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less. A 63-second trailer is too long."**

The camera runs inside the shipped game during normal play. Record counted beats at default comfort settings, HUD on, with no zoom or reframing added in the edit. Beats are from `docs/trailer/trailer-beat-sheet.md`.

| Beat | Length | How the camera helps |
|---|---|---|
| **B01** Lian parries | 3.00 s, unedited | Close duel lock-on shows the white glaive warning; perfect parries add the push-in and micro hit-stop |
| **B05** starter squad | 4.00 s, unedited | Squad pull-back keeps the robots and their telegraphs readable through the light string and quick draw |
| **B07** break and deathblow | 4.50 s, unedited | Shows perfect parry into posture break, then the deathblow cut at 0.40 s (clip time 2.40 s). The 3.02 s phase transition is unchanged |
| **B10** Iris ring | 4.00 s, unedited | Ranged framing keeps Iris, the white ring and the hero visible; edge cues cover the ring if it leaves view |
| **B16** Titan giant punch | 4.00 s, unedited | Wide giant framing during the wind-up, then the side camera for the slow-mo parry |
| **B18** Heptarch laser and twin blades | 4.00 s, unedited | Giant framing shows the red laser on the floor and the white twin-blade warning; the parry kick lands at the end |
| **B09, B12, B13** | 3.50 s, 4.00 s, 2.50 s, unedited | Double-jump, wall-run, wall-jump and cliff-dive pull-outs show speed and landing areas |
| **B14** | 2.50 s, unedited | Squad framing keeps the group visible during the spinning kicks |
| **B08, B11, B15, B17, B19** | not counted | Fixed gear-tear shots, Titan growth, Heptarch intro and fixed E4 mask reveal |

The six requested beats total **23.50 s** of the trailer's **36.00 s** of unedited gameplay; all ten unedited beats benefit. Whether the game's own slow motion in B16 counts is still **unconfirmed**; without B16 the total is **32.00 s**. If the organizers question the built-in deathblow cut in B07, the reserve capture C-R can replace that clip. Record after the captured camera version matches the one that will ship.

## 6. Unity build order — estimates PROPOSED

Start immediately with step 1. Each step leaves the game playable.

**In progress in Unity (as reported by the coordinator):** camera step 1, plus three fixes: adding Miyako to the lock-on search, measuring lock-on release from the boss root, and setting Iris’s intro to 6 s.

| # | Step | Person-days | Done when | Placeholder fallback |
|---|---|---:|---|---|
| 1 | **Exploration rig values.** Cache Cinemachine follow; set base, idle, sprint and parkour values; add damping, collision and corridor auto-framing | **1.0** | In Sector 1, standing 3 s pulls in, sprinting pulls out, and wall-run, wall-jump, double jump and cliff dive use their values. Look input stops auto-yaw immediately. The camera never enters a tunnel wall, and the legacy switch restores the old rig | Use base exploration values only; drive sprint and parkour framing from speed and existing booleans. Use simple trigger boxes for auto-framing |
| 2 | **Lock-on framing.** Add group framing, fix root-based lookup for Sector 2, add Miyako, fold Titan framing into the rig | **1.0** | Lock onto every boss and a squad robot. Hero and target stay framed while circling. Release distances match §0.2; Iris releases beyond 30 m and Miyako can be locked | Keep current nearest-target acquisition and change only distance, pivot and FOV while locked; add Miyako to the existing search loops |
| 3 | **Parry and break punctuation, plus comfort.** Add effects, hit-stop and comfort controls with migration | **0.75** | A perfect parry produces one 4f hit-stop and one push-in. A parry that breaks posture produces only the break effect. At 0%, neither moves the camera. Settings persist after restart | Reuse `Shake()` and change only FOV; poll `IsBroken` for posture breaks |
| 4 | **Pull-back, telegraph safety, edge cues and Synthwave readability** | **1.0** | A fight with 3 robots pulls back and returns after 1 s at 2 or fewer. A ranged attack started behind the camera is visible from its first telegraph frame. No decorative push-in covers a white or red telegraph. The grid dims during combat | Fixed 5.0 m / 70° whenever 3 or more enemies are active; screen-edge IMGUI icons; one global dimming value on the grid material |
| 5 | **Deathblow camera** | **0.6** | In 20 deathblows, including robots and giants, the impact cut occurs on `OnDeathblowImpact` at 0.40 s (24f), holds through hit-stop, and control returns at 0.90 s. No shot shows the hero's eyes; blocked sides fall back cleanly | Stay on the gameplay camera and apply a −5° FOV kick at impact |
| 6 | **Boss intros.** Fix Iris intro timing; add shared intro events and fixed shots | **1.0** | Each intro and retry matches §3.4, skips return control once, and gameplay starts on the intended frame | One fixed wide camera behind the hero for every intro |
| 7 | **Giant-punch, gear-tear and ending cameras** | **0.9** | Successful, missed, assisted and double giant punches work for Astra, Vela and Heptarch, and time scale returns to 1. Gear-tear ends at 2.50 s. E4 frames only face and shoulders from 13.00 to 18.00 s | Keep the giant gameplay camera for the punch; keep one fixed gear shot; use a portrait card for E4 |
| | **Total** | **6.25** | | Steps 1–4: **3.75**; steps 1–6: **5.35** |

If time is short, ship steps 1–4 and use the fallbacks for steps 5–7. The comfort controls must ship in the same build as the first punctuation effect.

## 7. Open questions

### REX MODE
1. **Closed — DECIDED (coordinator), open to change if REX MODE objects:** exploration keeps **3.3 m** back with the **right shoulder**, as specced in §1.1.
2. **Closed — DECIDED (coordinator), open to change if REX MODE objects:** Camera motion intensity defaults to **100%**.
3. **Closed — DECIDED (coordinator), open to change if REX MODE objects:** Skybridge lock-on release stays **25 m**.
4. **Closed — DECIDED (coordinator), open to change if REX MODE objects:** the mask reveal uses the **fixed E4 face-and-shoulders shot**, not the slow push-in.
5. **Closed — DECIDED (coordinator), open to change if REX MODE objects:** the Titan grows from **8 m to 15 m**, per the design. Framing is rechecked in §2.6 and §3.4.

### Elf
1. Where should the chest, core and telegraph anchors sit on each final character model, especially the Titan and the Heptarch?
2. Do the proposed intro distances and heights suit each final outfit and weapon silhouette, including Lian's glaive and Iris's tossed ring?
3. Approve the astral hand's dark edge, the combat dimming amount, chrome limits and bloom values for Synthwave.
4. Does a dark keyline around white and red telegraphs fit the final visual style?
5. Does E4 work for every girl's face and hair at the proposed height, and does the hero's hair keep his eyes hidden in rear three-quarter shots?

## AI tools used

- Grok Bot (Jam Game & Boss Designer): camera spec and GDD v0.7.0 update, based on a read-only check of `claude-mode` at `556f613` and `d78093a`, Jan 1, 2027 (America/Detroit). Log in `AI_DISCLOSURE.md`.
