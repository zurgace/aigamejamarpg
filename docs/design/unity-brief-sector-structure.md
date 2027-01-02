# Unity brief: sector structure (hallway → rest → hallway → jump quest → printer + boss)

> **For:** Unity agent. Follow `docs/branch-guideline.md`. Do not commit from this brief's author; the coordinator commits.
> **Code reference:** `zurgace/aigamejamarpg` `claude-mode` at **`58a5f9b`** (read-only). Paths are relative to `Assets/_Game/Scripts/` unless they start with `Assets/` or `docs/`.
> **Design:** [sector-structure-spec.md](sector-structure-spec.md), [resources-spec.md](resources-spec.md), GDD v0.7.2.
> **Status:** structure **DECIDED (REX MODE, 4:19 PM)**; layout sizes and minutes **PROPOSED**. Build with greybox placeholders until World delivers kit pieces.
> **Coordinator calls, 4:36 PM, each DECIDED (coordinator), open to change if REX MODE objects:** S2 wall-run trial inside the S2 jump-quest map only, never saved, from a salvaged gear shard at the entrance that burns out at the exit; final approach hallway → rest → Cradle; S1 skybridge after the city; keep the current lengths.
> **Coordinator Unity build order (4:36 PM):** resources first, then the sector structure with Sector 4 deferred, then the signature moves. This brief is second, and its step 6 (Sector 4) is deferred.
> **Depends on:** home-base step 1 link and return (`Flow/HomeBaseTravel.cs`), and the stamina bar with its soft-lock guard from [unity-brief-resources.md](unity-brief-resources.md) step 1 before jump quests are tuned.

## Build order (cheapest playable slice first)

| # | Step | Person-days (PROPOSED) | Done when |
|---|---|---:|---|
| 1 | **Rest checkpoint prefab**: safe room trigger, checkpoint, refill hook, base link and return | 0.6 | A greybox rest room in Sector 2 sets the checkpoint, refills, and links to the base and back |
| 2 | **Sector 2 restructure** with the wall-run trial: move G1, add rest room, new W1/W2 course, trial scope | 1.2 | Sector 2 plays hallway A → rest → hallway B → jump quest → printer + boss, with the trial working only inside the course |
| 3 | **Sector 1 restructure**: city first, rest, S3 and drop, skybridge gaps and tunnels as the jump quest, printer + boss | 1.2 | Sector 1 plays in the new order with starter moves only |
| 4 | **Sector 3 restructure**: two Crown halls with the three squads moved off the spiral, rest room, spiral as jump quest | 1.2 | Sector 3 plays in the new order; spiral squad decks are open passage |
| 5 | **Final approach rest**: make `final_approach` printer a rest stop | 0.2 | Final approach plays hallway → rest → Cradle |
| 6 | **Sector 4 restructure** (stretch): rest room, Lantern Span jump quest | 1.0 | Sector 4 plays in the new order; skip path unchanged |
| 7 | **Checkpoint, Retry and save pass** across all sectors and both routes | 0.5 | Death, Retry, quit/continue and base travel restore the right checkpoint everywhere |
| | **Total** | **5.9** (4.9 without stretch S4) | |

## Step 1 — Rest checkpoint prefab

### Files
- New `Greybox/RestCheckpoint.cs` (prefab `RestCheckpoint`).
- `Flow/HomeBaseTravel.cs` — linked list at `:31-38`.
- `Flow/RunState.cs` — `SetCheckpoint`.
- `Player/PlayerVitals.cs` — `Heal`.
- `UI/CombatHud.cs` — "Rested" notice.

### Build
- Room: 12 × 12 m greybox, no enemies, one rest pad (reuse checkpoint pad look, purple `#8E5BD8` as other checkpoints).
- Entering the room: set the route checkpoint; refill HP, mana and stamina to full and posture to 0 (resources spec §4). Refill hooks may be stubs until the resource bars exist; HP refill works now.
- Base link: add rest IDs `s1_rest`, `s2_rest`, `s3_rest`, `s4_rest` to the link allow-list. Open the rest UI with **E / RB** at the pad; **Home base** button; return anchor saved; one-button return to the rest pad. Never Q / LB.
- Travelling to the base does not change the route checkpoint.

### Acceptance tests
- [ ] Entering the rest room sets the checkpoint; dying later in the sector respawns there.
- [ ] HP is full after resting; mana and stamina full once implemented.
- [ ] Home base → return puts the hero back at the rest pad, facing as saved.
- [ ] Retry after death returns to the rest checkpoint, not the base.

### Placeholder fallback
A K1 printer room with the printer hidden and a rest pad added.

## Step 2 — Sector 2 restructure and wall-run trial

### Files
- `Greybox/Sector2FoundryBootstrap.cs` — printers `:160-161`, checkpoints `:162-169`, squads `:313-314`, exit `:73`.
- `Player/ThirdPersonPlayerController.cs` — wall-run start `TryStartWallRun` `:454`, acrobatics check `:312`.
- `Flow/RunState.cs` — `AcrobaticsUnlocked`.

### Build
- Order: hallway A (entry, S2-S1) → **S2-RC** → hallway B (S2-S2, Target S2-S3) → jump quest (salvaged gear shard, G1, W1, W2) → pre-boss K1 → boss. Keep the post-boss route.
- Keep squad IDs `S2_S1`, `S2_S2`, `S2_S3`.
- **Trial:** `WallRunTrial` true only inside the jump-quest volume. Allow wall run and wall jump when `AcrobaticsUnlocked || WallRunTrial`. Cliff dive still needs `AcrobaticsUnlocked`. Clear the trial at the exit gate before the pre-boss printer. Never save it as an unlock; re-grant on load if the saved checkpoint is inside the course.
- Pickup: the salvaged gear shard at the entrance, taken with the astral left hand. Prompt: "Salvaged gear shard: wall run and wall jump until the exit." At the exit gate the shard burns out (small spark burst) and the trial clears.
- Fallback A (double-jump gaps only, wall-run lanes as unreachable previews) applies only if REX MODE objects to the trial.

### Acceptance tests
- [ ] Before slot 2, wall run works inside the S2 jump quest and nowhere else in Sector 2.
- [ ] Cliff dive does not work in the S2 jump quest.
- [ ] After the exit gate, wall run is off until the slot 2 gear-tear.
- [ ] The shard is picked up at the entrance and visibly burns out at the exit; nothing about the trial is saved.
- [ ] Death inside the course respawns at S2-JQ with the trial on.
- [ ] G1 still fails without double jump.
- [ ] XP after Sector 2 is unchanged (345 before boss, 445 after, main path).

## Step 3 — Sector 1 restructure

### Files
- `Greybox/Sector1SkybridgeBootstrap.cs` — route `:28-46`, checkpoints `:99-102`, printer `:104`, squads `:117-119`.

### Build
- New arrival deck from the home-base lift, with the loudspeaker taunt.
- Hallway A: city Z 304–448 block with S1 and S2. **S1-RC**. Hallway B: S3 deck and drop D1. Jump quest: skybridge Z 0–304 block, then tunnels. Printer + boss unchanged.
- Join the tunnel floor to the skybridge start with a lift or ramp; keep the tunnel end → K1 join.
- Required moves: single jump and air dash. Keep stepping platforms at G09–G11.
- Move CP_S1_PRE to hallway A start and CP_S1_POST to tunnel junction; add **S1-JQ**.

### Acceptance tests
- [ ] Sector 1 can be finished with single jump and air dash only.
- [ ] No robots in the jump quest, rest room or printer room.
- [ ] Squad IDs and XP unchanged (108 from squads).
- [ ] Boss retries still start at CP2.

## Step 4 — Sector 3 restructure

### Files
- `Greybox/Sector3ApproachBootstrap.cs` — checkpoints `:144`, `:157`, `:174`, `:185-191`, printer `:184`, squads `:280-282`.

### Build
- After the Crown Anchor connectors, add hallway A (S3-S1 deck moved from tier 1), **S3-RC**, hallway B (S3-S2 and S3-S3 decks moved from tiers 2 and 3).
- Spiral becomes the jump quest: former squad decks become open passage with barriers and triggers disabled. Keep gates S3-A/B/C, rings and caches.
- Add **S3-JQ** at the spiral start.

### Acceptance tests
- [ ] No robots on the spiral.
- [ ] Spiral gates still require cliff dive, double jump, wall run and wall jump.
- [ ] Sector 3 squad XP unchanged (162).

## Step 5 — Final approach rest

- `Greybox/CradleChamberBootstrap.cs` — printer `:130`, squads `:146-147`.
- Make `final_approach` a rest stop: refill on entering its room; keep its base link (`Flow/HomeBaseTravel.cs:37`).
- [ ] Final approach plays hallway (2 squads) → rest → Cradle. Final-approach XP unchanged (115).

## Step 6 — Sector 4 restructure (stretch)

- `Greybox/Sector4LanternWardBootstrap.cs` — printers `:107`, `:111`, checkpoints `:108-121`, squads `:349-351`.
- Hallway A (S4-S1) → **S4-RC** → hallway B (S4-S2, S4-S3) → Lantern Span (L1 double jump, L2 wall run + wall jump, L3 cliff dive) → printer + Miyako.
- [ ] Miyako-picked runs still skip Sector 4.
- [ ] Sector 4 XP unchanged (167 + 120).

## Step 7 — Checkpoint, Retry and save pass

- [ ] Every sector: death before the boss returns to the last of sector start, rest, jump-quest start or pre-boss printer.
- [ ] Boss retries at the boss-gate checkpoint.
- [ ] Quit/continue inside a jump quest restores position checkpoint and, in S2, the trial.
- [ ] Base travel from a rest stop returns to the same rest pad.

## QA checks
- Both routes (Miyako fought and picked), MVP and Target.
- Every pick: jump quests require only guaranteed moves (sector-structure spec §2).
- XP totals **1,129** fought / **842** picked.
- No squad ID lost; cleared squads stay cleared after reload.
- Timed runs for the §7 estimates in the sector-structure spec.

## Placeholder fallbacks
- Greybox boxes for new halls, rest rooms and jump-quest pieces.
- Existing kit pieces duplicated where World has not delivered new ones.
