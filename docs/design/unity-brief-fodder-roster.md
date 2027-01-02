# Unity brief — fodder robot roster — PROPOSED tuning

> Build from [fodder-roster-spec.md](fodder-roster-spec.md). Baseline: `zurgace/aigamejamarpg`, `claude-mode` **`f716ecc`**. Death-handling references were rechecked at **`86fc257`**. Code paths are relative to `Assets/_Game/Scripts/`. All new tuning is **PROPOSED**. Elf owns final art.

## 1. Build order

Keep the coordinator's existing order first: resources, then sector structure with Sector 4 deferred, then signature moves. Integrate these robots into the hallway squads after that restructure. Until then, build and test them in a test arena.

| Step | Work | Done when | Placeholder fallback |
|---:|---|---|---|
| **1** | **Shared foundation.** Add enemy kinds and data, prefab spawning, per-move cooldowns, token checks, shared death at 0 HP and optional bonus deathblows. Add low-target hurtboxes and camera anchors | One test robot of each type dies immediately at 0 HP, breaks apart mechanically, and credits scrap once; a broken one with HP left can instead take an optional deathblow | Primitive assemblies below, using the same gameplay root and data |
| **2** | **Dog.** Flanking, Snap bite and Pounce; then Low rush for Sector 3 onward | Dog appears in S2-S1 wave 2; both bites can be parried separately; jump or sideways dash avoids Low rush | Committed Dog FBX with procedural crouch, lean and hop; or grey box body with four legs |
| **3** | **Rig cleanup and Bear.** The modeler cleans the **Bear and Spider rigs before animation**. Then add Bear armour, three attacks and parry stagger | Frontal lights are halved; side, rear and Heavy hits are full damage; charge stops at cover and deck edges | Committed Bear held in bind pose with whole-body procedural tilt, or a large grey box with slate-blue back plates. If the entire Bear is unavailable, spawn the original robot |
| **4** | **Spider.** Authored hallway wall and ceiling anchors, Filament bolt in 3D, Drop, Foreleg stab, climb and descent | Spider cycles between perch and floor; reflected bolt returns upward to it; a break on the ceiling drops it to a safe floor point | Committed Spider in static pose after confirming deformation is safe; procedural movement of the whole model. Or an oval body with eight grey legs. With no anchors, use floor-only Spider |
| **5** | **Knight.** Shield, two cuts, Shield bash and Line thrust; Humanoid retargets | Frontal lights are blocked; Heavy, flanking and successful parries open the guard | Committed Knight with Humanoid reuse; or dark teal capsule with separate grey sword and shield. If unavailable, original robot |
| **6** | **Route integration.** Apply §6 substitutions to MVP and Target, add hints, audio and animations, and run both routes | All four introduced by end of Sector 3 in MVP and Target; XP/scrap **1,129 / 842**; no new robots in jump quests; resets leave no tokens or projectiles | Per-slot disable flag restores the original robot and its loadout. Restore Target S2-S1 clear bonus to 10 if its Dog is disabled |
| **7** | **Animation pass.** Replace procedural poses as clips arrive | Every clip retimed to gameplay data; no root motion; Knight keeps sword right and shield left | Keep procedural poses |
| **8** | **Optional jump-quest Spider — disabled.** Documentation only; do not build. **DECIDED (coordinator), open to change if REX MODE objects** | All tests in §4 of this brief pass for the optional Spider | Leave disabled |

## 2. Data and spawning

1. Append to `RobotKind` (**`Data/EnemyData.cs:5-10`**): `Dog = 3`, `Bear = 4`, `Spider = 5`, `Knight = 6`. Preserve existing numeric values 0–2.
2. Create runtime data and authored assets under `Assets/_Game/Resources/Enemies/`: `EnemyData_R7_Dog`, `EnemyData_R8_Bear`, `EnemyData_R9_Spider`, `EnemyData_R10_Knight`. Add explicit cases to both switches in `Enemies/EnemyContentFactory.cs:12-21,48-54`. At present both default to Striker, so a missing case silently creates the wrong enemy. Log an error for an unknown kind and spawn the slot's saved original robot.
3. Add `deathblowOnly`, `originalKind`, enable flag, prefab reference, movement and defence settings. Store the original loadout on the slot as well, because replacing an arsenal variant must restore that exact variant.
4. Apply substitutions after the arsenal assigns loadouts. Keep `slotId`, spawn positions, wave triggers and `ClearBonusXp` (**`Enemies/SquadDirector.cs:207-222,273-289`**), except Target S2-S1: **10 → 12**.
5. Spawn a prefab or an instantiated gameplay root from `SquadDirector.Spawn`. Keep existing capsule spawning for old robots. New roots remain on layer 7 and register through `SquadRobot` so squad clearing, lock-on and barriers still work.
6. **Height:** existing slots spawn at origin + 0.9 m (**`Enemies/SquadTrigger.cs:364-375`**), and `SquadRobot` stores the initial root height (**`Enemies/SquadRobot.cs:159-160,711-716`**). Use a floor-origin root for new prefabs: spawn at the slot position minus its authored offset above the floor, or compute the floor from the squad deck. Do not assume every sector floor is Y = 0; Sector 1 and Sector 4 floors are below zero. Store `floorY` separately for the Spider so it can perch and return.
7. Audit every `RobotKind` branch, especially `Audio/PrototypeAudio.cs:471-480,949-951,1149-1170`. Add default swing, telegraph and reflection sounds or use a per-enemy audio set. Keep the standard white chime and red alarm.

## 3. Prefab setup

Suggested hierarchy:

```text
<existing slotId>                 layer 7, SquadRobot, FodderBehaviour
  MovementCollider                movement only
  Hurtbox                         separate collider used by player attacks
  Visual                          model / FBX, Animator
    Telegraph markers             eyes, visor, weapon or attacking limb
    ProjectileOrigin              Spider only
    Knight sword / shield sockets Right hand / left forearm
  LockAnchor
  DeathblowAnchor                 floor-level centre
```

| Prefab | Movement collider | Hurtbox | Import |
|---|---|---|---|
| Dog | Capsule or box, 0.6 m wide × 1.2 m long × 0.75 m high | 0.8 × 1.3 m footprint, from 0.1 to 1.05 m high | Dog, **Generic**; 24 bones; scale to 0.8 m |
| Bear | Box or capsule, 1.3 m wide × 1.8 m long × 1.5 m high | Similar to movement collider | Bear, **Generic**; 28 bones; 1.6 m; clean rig first |
| Spider | Capsule radius 0.45 m, height 0.65 m | Floor: radius 0.65 m, from 0.1 to 1.05 m high. Perched: body-centred sphere radius 0.65 m | Spider, **Generic**; 30 bones; clean rig first |
| Knight | Capsule radius 0.4 m, height 2.0 m | Same capsule; weapon and shield colliders disabled | Knight, **Humanoid**; 67 bones including fingers; 2.0 m |

- Verify imported dimensions in Unity. The committed GLBs contain no clips. The Dog GLB's raw mesh bounds are about 1.05 m high; check the deformed mesh and scale the visual child to 0.8 m without changing gameplay colliders.
- The player's current attack is an overlap sphere centred 1.0 m above the player (**`Player/KatanaCombatController.cs:941-945`**), with radius 0.7 m (**`Data/CombatTuning.cs:72`**). Tall hurtboxes let this sphere reach low robots. Deduplicate hits when one attack overlaps both a movement collider and a hurtbox, or exclude movement colliders from the attack mask.
- Set `LockAnchor` and deathblow anchors from the roster. Implement `IDeathblowTarget.DeathblowAnchor` (**`Combat/CombatTypes.cs:69-78`**). Leave `ForcedBreak` false for all fodder. Add per-target normal range and stand distance for the Bear.
- Use `MaterialPropertyBlock` or separate marker renderers for telegraphs. Do not tint the whole model: current `SetTint` changes the single placeholder material (**`Enemies/SquadRobot.cs:972-981`**), and `Configure` replaces its base colour (**`:150-156`**).
- Disable movement colliders during Spider wall and ceiling states, or make them non-blocking, while leaving the hurtbox active. Disable all combat colliders on shutdown. Debris has no blocking collision.
- Animator: no root motion, one controller per animal rig, and a Knight override controller for Humanoid clips. Drive states from `RobotState`; animation events do not decide hit timing.

## 4. AI setup

Extend `SquadRobot` with a `FodderBehaviour` component rather than duplicating squad accounting.

- **Neutral movement:** current movement goes directly toward or around the player (**`Enemies/SquadRobot.cs:687-709`**). Clamp new robots to the hallway combat deck. Use the same navigation available to the scene, or swept checks against walls and edges. Prefer NavMesh if the deck provides one.
- **Dog:** choose a flank point 60–75° to the camera-side of the hero. Recalculate every 0.5 s. If no point is valid, approach from the front.
- **Bear and Knight defence:** apply modifiers at the start of `ReceiveAttack` and `ReceiveReflectedShot` (**`Enemies/SquadRobot.cs:232-265`**). `AttackInfo` currently has no attack category (**`Combat/CombatTypes.cs:23-34`**); add a category field for light, heavy, plunge and signature attacks, preserving defaults for existing callers.
- **Selection:** check distance, per-move cooldown, line of sight and tokens before `TryAcquireToken`. Current `ChooseMove` selects the highest weight (**`Enemies/SquadRobot.cs:490-566`**); rotate among valid new-robot moves using the priority rules in the roster. Set `enabledFromFight = 1` for all new moves and gate Low rush by sector, because fight indices are local to each sector.
- **Movement attacks:** current `forwardStep` moves without checking edges (**`Enemies/SquadRobot.cs:400-404`**). Sweep new robots' movement and stop at cover or 1 m before an open edge. Store locked direction and clip the warning lane to the same stopping point.
- **Hit geometry:** current melee checks ignore most height data (**`Enemies/SquadRobot.cs:611-654`**). For new robots, test player height relative to the deck floor so low attacks can be jumped and every attack works at negative world heights.
- **Spider anchors:** add `SpiderPerchAnchor` components to each Spider deck, with floor landing points. Use authored paths between perch and floor; do not require a full wall-running navigation mesh. Rotate the visual child to align with the surface and keep the gameplay root's facing usable for attacks.
- **Spider projectile:** launch from `ProjectileOrigin`. Current projectiles start 1.2 m above the root (**`Enemies/SquadRobot.cs:656-669`**), and reflections zero the vertical component (**`Enemies/GunnerProjectile.cs:83-90`**). Make the new bolt and its reflection move in 3D. Explicitly set reflected damage to 16 HP.
- **Death at 0 HP (DECIDED (REX MODE, 4:48 PM ET, and the coordinator)):** reuse the existing path for old and new robots. At `86fc257`, `Enemies/SquadRobot.cs:242-246` calls `Shutdown()` when `ReceiveAttack` reduces HP to 0, and `:263-264` does the same in `ReceiveReflectedShot`. Route hazards and other HP damage to `Shutdown()` when HP reaches 0. `Shutdown()` (`:787-798`) releases tokens, disables colliders and calls `_director.NotifyShutdown`; add the break-apart effect there, with the larger burst for a deathblow. Make `Shutdown()` return immediately if the robot is already shut down. Destroying objects during reset must not award scrap.
- **Bonus deathblow:** `Enemies/SquadRobot.cs:81` allows it only in `RobotState.Broken`; `:315-320` shuts the robot down. The hero applies the cut at 0.40 s and grants `deathblowMana` in `Player/KatanaCombatController.cs:1195-1211`; `Data/ResourceTuning.cs:24` sets that value to **15**. Keep the cut at 0.40 s. Record whether the robot was alive before `ReceiveDeathblow` and grant its mana only if that call killed it; the current controller grants mana without checking the result. Preserve existing boss-segment rewards.
- **Break timer:** `Enemies/SquadRobot.cs:219-226` counts down the broken state, and `SquadRobot` does not implement `BeginDeathblowLock` / `EndDeathblowLock` (`Combat/CombatTypes.cs:74-75`). Implement them to pause the timer and ignore other damage during a deathblow.
- **Rewards and hints:** `Enemies/SquadDirector.cs:153-163` credits scrap once per slot ID for either kill. Do not add scrap for deathblows. Change the hint `"Press Deathblow."` at `:162` to `"Optional: E / RB for a deathblow on a broken robot."`, or show that hint when a robot breaks. Waves and squad clearing (`:165-193`) already use shut-down robots.
- **Existing cleanup:** on break, death at 0 HP or deathblow, release tokens and destroy hostile projectiles. For reflected Spider projectiles, follow the arsenal rule that a reflected projectile survives its sender.
- **Save and retry:** keep using existing `slotId` credit. On retry, recreate only unkilled slots. A previously broken but unkilled robot resets to full HP with the squad.
- **Area guard:** reject default spawns of new robots outside hallway combat volumes. The optional Spider flag defaults to false and stays disabled (**DECIDED (coordinator), open to change if REX MODE objects**). All four new robots are in MVP (**DECIDED (coordinator), open to change if REX MODE objects**).

## 5. Acceptance tests

Run at 30, 60 and 120 rendered FPS where timing is involved.

1. **Data:** each new kind loads its own ID, HP, posture and scrap. Missing data does not silently become a Striker. Existing Striker, Lancer and Gunner data are unchanged.
2. **Telegraphs:** every attack shows exact white **#FFFFFF** or red **#E0402F** on its first startup frame with the correct icon and sound. No white warning is shorter than 20f; no red warning is shorter than 48f. Each chained hit raises a separate warning.
3. **Tokens:** in mixed squads, including two overlapping squads, there is at most one ranged attacker and one red attacker. Each squad respects its existing cap of 1 or 2 attackers. A Spider bolt waits while a Gunner holds the ranged token, and vice versa. A Bear charge waits while any red attack is active. First appearances run alone.
4. **Cleanup:** interrupt, break, death at 0 HP, deathblow, player death, reset and boss intro each release tokens once and remove hostile effects. Barriers open as soon as the last hallway robot dies, either at 0 HP or at the 0.40 s deathblow cut, without waiting for debris to fade.
5. **Dog:** at close range it performs two separately parryable bites. Turn away from it: a bite from behind cannot be parried. Dash sideways through Pounce. Jump over Low rush. Dog remains mostly in camera view.
6. **Bear:** frontal Light 1 deals 5 HP and 4 posture; rear Light 1 deals 10 HP and 8 posture. Frontal Heavy deals its full damage. Light hits do not interrupt its windup. Parrying Rearing slam staggers it. Charge stops before walls and edges.
7. **Spider:** it fires from wall and ceiling anchors. Perfect parry reflects 16 HP to the perched Spider. Normal parry destroys the bolt. Drop circle stays fixed and does not damage the player before 72f. The last Spider descends and remains reachable.
8. **Knight:** frontal light attacks against the raised shield deal 0 HP and 25% posture. Side attacks deal full damage. Heavy opens the guard for 90f; parrying the second cut or Shield bash opens it for 72f. Delayed second cut can be parried after waiting.
9. **Deaths:** test old and new robots. Reduce each robot to 0 HP with a basic attack, a signature move and a reflected shot. Each dies immediately without a deathblow prompt, gives its normal scrap and 0 direct mana, and breaks into mechanical parts only. A perched Spider killed by a reflected shot dies at once and its debris hurts no one. Posture breaks expire after 3.0 s. Reduce a broken robot to 0 HP with a normal attack: it dies and the prompt disappears. Kill fresh broken robots of each type with E and RB: each survives until the 0.40 s cut, then gives normal scrap and **+15 mana** once. Overlapping killing hits never duplicate rewards. Bosses at 0 HP still remain broken after 10 s and die only to a deathblow.
10. **Camera:** lock onto Dog, Bear and floor Spider at 0.7 m, 2 m and 8 m, with both one enemy and three or more enemies. Hero, target and telegraph remain visible. Keep lock when a Spider drops from the ceiling. Repeat at Sector 4's negative floor height. Ground light attacks hit the Dog and floor Spider once per swing.
11. **Economy and route:** run MVP and Target with a main-girl pick and with Miyako picked. Each squad gives its previous XP/scrap; totals are **1,129** and **842**. Clear a squad, die, retry and reload: no duplicate scrap. All four robots appear by the end of Sector 3.
12. **Fallbacks:** disable each new robot in turn. Every affected slot restores its original robot and loadout, and Target S2-S1 restores its original clear bonus.
13. **Jump quests:** no new robot appears there; the Spider is hallway-only and the optional flag stays off (**DECIDED (coordinator), open to change if REX MODE objects**). If the optional Spider is enabled, leave its zone during a telegraph and during projectile flight: both cancel. Start a required gap: it never attacks. Force a fall: recovery returns the player to the last safe platform and refills stamina. Set stamina to 0: a required traversal move still executes.
14. **Presentation:** capture each robot beside the astral hand under combat lighting, using the dimmed accent colours proposed to Elf. Dimmed eyes and bodies are distinct from all reserved colours, and telegraphs remain readable. Break-apart shows only metal parts, sparks and shutdowns.

## 6. Placeholder fallback details

- Keep the gameplay root, data, tokens and tests identical when swapping between the committed FBX, primitive assembly and final art.
- Primitive assemblies: Dog = long grey box with four short legs and a wedge head; Bear = wide grey box with slate-blue back plates; Spider = grey oval with eight segmented legs and antique-gold plates; Knight = 2.0 m dark-grey capsule with separate sword and shield. Use the colours in roster §8.
- Procedural animation: bob the visual child while moving, tilt it backward during startup, tilt forward during active frames, and lower it when broken. A separate telegraph icon above the root is mandatory.
- If a committed model deforms badly before rig cleanup, disable its skinning deformation by using a primitive assembly. Do not animate the Bear or Spider on their current hierarchies.
- If the whole new enemy cannot be completed, restore that slot's original enemy. Never remove the slot or change its total scrap.

## 7. v0.7.6 addendum — Boar and Hawk

Build from [fodder-roster-spec.md](fodder-roster-spec.md) §12. Checked against `claude-mode` **`c485b09`**, which already contains the R-7–R-10 implementation. The Boar and Hawk placeholder models were subsequently pushed under `Assets/_Game/Art/Characters/Placeholders/Fodder/Boar` and `.../Hawk` and are present at **`8fd54a9`**. They are not yet wired into squads.

| Step | Work | Done when | Fallback |
|---|---|---|---|
| **A1** | Add both data types and prefabs; clean both rigs before animation | Both spawn with their own stats and scale | Boar: graphite box body 1.86 m long, 1.0 m high, with bumper. Hawk: dark body with two hinged wings, 1.6 m span |
| **A2** | Boar two-pass chain, Bumper toss and Vent stamp | Parrying Pass 1 cancels Pass 2; both passes stop before cover and edges | Whole-body procedural movement |
| **A3** | Hawk flight, dives, landing, hurtbox switching and camera | Hawk is unreachable in high flight, reachable during dives and on the floor, and readable in the close camera | Use floor-only Hawk if flight is unavailable; keep the same stats |
| **A4** | Apply the 12 swaps in roster §12.7 | Both robots appear in both builds, introduced in `S3-S3`, before Sector 4 on both routes; XP/scrap **1,129 / 842**. **DECIDED (REX MODE, 5:20 PM, via designer chat).** | Disable either type to restore the v0.7.5 robots |

1. **Data:** append `Boar = 7` and `Hawk = 8` to `RobotKind` (**`Data/EnemyData.cs:5-14`**). Add cases to `Enemies/FodderContent.cs:12-39`, `Enemies/EnemyContentFactory.cs:27,68` and the model switch in `Enemies/FodderBehaviour.cs:733` onward. Add enable flags and hints to `Enemies/FodderRoster.cs:38-43,80-86`.
2. **Slots:** add build-specific replacements to `Enemies/FodderRoster.cs:122-169`. That mapping currently does not distinguish MVP and Target. For example, `:131` turns `S3_S2_Striker_B` into a Knight in both builds, while the roster gives Target `S3-S2` a Dog replacement elsewhere in that wave; Target's new Hawk uses `S3_S2_Striker_B`. Check and separate the Target mapping before adding these swaps. When a new type is disabled, return to the slot's **v0.7.5** robot.
3. **Prefabs:** Boar movement capsule radius **0.45 m**, height **1.0 m**, plus a body hurtbox covering its length; Boar LockAnchor **0.75 m**. Hawk movement collider radius **0.35 m**, non-blocking, and body hurtbox radius **0.45 m**; LockAnchor at body centre. Keep Boar and Hawk on the existing enemy layer.
4. **Hawk:** gate all damage in `Enemies/FodderBehaviour.cs:68` (`FilterIncoming`) as well as disabling the hurtbox, so area abilities cannot damage it in high flight. Drive flight through `FodderBehaviour`; do not let floor navigation snap it to the ground during flight. Use roster §12.4–§12.5 for camera and edge checks.
5. **Death:** reuse `Enemies/SquadRobot.cs:285` and `:308` for death at 0 HP, `:360` for deathblows, and `:923-936` for `Shutdown`. `Player/KatanaCombatController.cs:1257-1280` already grants +15 mana only if the deathblow killed the robot. Do not add mana to 0-HP deaths.
6. **Hallways:** keep `FodderRoster`'s existing jump-quest rejection (**`Enemies/FodderRoster.cs:172-179`**) and also require the hallway combat volume. Neither new robot has a jump-quest option.
7. **Tests:**
   - Boar first and second passes are white; Vent stamp and Hawk stoop are red. Verify minimum warning times at 30, 60 and 120 FPS.
   - The Hawk's high-flight state takes no damage from any attack. It lands after 3.0 s without an attack and stays down when it is the last robot.
   - Lock onto the Hawk in flight and during a dive, with one enemy and with three or more. On every hallway deck, the hero, floor telegraph and parry or dodge icon remain visible.
   - Stand near a hallway edge, jump, and enter a jump quest: no Hawk dive starts or crosses a gap. Leave the deck during a telegraph: the attack cancels and tokens are released.
   - Kill each type at 0 HP on the floor, and kill the Hawk during a dive: mechanical break-apart only, 8 scrap, 0 direct mana. Break each type, wait through most of 3.0 s, and use a deathblow: cut at 0.40 s, 8 scrap and +15 mana once. Let another break expire.
   - Run both builds and both routes: 1,129 / 842 XP/scrap. Disable each new type and check fallback.

## AI tools used

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: Unity implementation brief. Add to `AI_DISCLOSURE.md` when committed.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: updated fodder death implementation notes against claude-mode 86fc257 for GDD v0.7.5. Add to `AI_DISCLOSURE.md` when committed.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: v0.7.6 Boar and Hawk Unity addendum. Add to `AI_DISCLOSURE.md` when committed.
