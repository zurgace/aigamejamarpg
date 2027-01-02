# Parallel Work Breakdown — GDD v0.6.7

*Written with Grok Bot, Jan 1, 2027 (America/Detroit). Schedule dates are **PROPOSED**.*

**Plan: full scope, no cuts (REX MODE, Jan 1).** Keep the **21 person-day** boss and main-cast scope and work in parallel across bots and cloud agents. Not everything has to be finished, but every integrated build must allow a complete run from a beginning to an ending.

## Current progress — refreshed Jan 1, 2027 against `claude-mode` `45da707`

| Piece | Status |
|---|---|
| Hero 3D | **Done.** The hair-slot hero model is in the game (`Assets/_Game/Characters/Protagonist/`) |
| Lian 3D | **In progress.** Her outfit and plug suit are in 3D cleanup, per the coordinator; no final Lian mesh is committed at `45da707` |
| Sector 1 and Sector 2 environments | **Committed.** Skybridge kit v2 (`57153dc`) and Foundry kit (`45da707`). Skybox images for all three sectors also exist under `concept-art/world/2027-01-01/skyboxes/` |
| Sector 2, Iris and acrobatics | **Playable at `45da707`; QA pending.** Sector 1 leads to Sector 2, and Iris's gear-tear grants wall run, wall jump and cliff-dive self-catch. Iris still uses a capsule in the checked code |
| Rhea and Noa | **Stub.** Both reuse Iris's fight through `IrisBossController`. The spawn bug that gave Rhea's picker Noa instead of Iris is **fixed in code since `eb4072c`, pending a playtest**; picking Rhea now gives Iris |
| Audio and concepts | Shared combat, robot, Lian, Astra, Titan and Brawler SFX already exist, as do concept turnarounds for the cast. Iris-specific SFX were not found in the checked audio files |

## Owners

| Owner | Responsibility |
|---|---|
| **Designer** | Specs and GDD |
| **Character Artist** | 2D concepts, turnarounds and portraits |
| **3D Modeler** | Jam 3D Character Modeler: meshes, rigs and animation |
| **World** | Jam World & Level Artist: greyboxes, environments and skyboxes |
| **Audio** | Jam Audio & Trailer Producer: SFX, ambience and trailer. Music is on hold until REX MODE and Elf decide who owns it |
| **Unity agent** | Claude Code/Grok Build cloud agents: implementation |
| **Elf** | Boss and robot-girl art and boss spectacle direction; approves character and spectacle art |
| **REX MODE** | REX MODE: systems, GitHub and final calls |

All characters are clearly adult and livestream-safe, and are original archetypes.

## a) MVP-critical path first

Order of play and first integration:

**Title → Pairing Lounge (pick 1 of 8) → kidnapping → T0 tutorial → K1 home base and printer → Sector 1 mobs → Boss 1 (Lian) → Sector 2 lean → Iris → Sector 3 → Astra → Heptarch Engine → ending card.**

The printer is also used after each sector boss.

1. **Done by Jan 1:** Sector 1 connects to Sector 2, Iris's fight grants acrobatics, and Sector 3 receives the player after the acrobatics route. QA is pending.
2. **Jan 1–2:** verify the whole run from title through Astra and the Heptarch Engine to the ending, using `integration-checklist.md`. This is **M1**.
3. **Jan 3–8:** finish the full default movesets, two phases for Lian and Iris, Astra's Titan giant punch and Heptarch mechanics, using placeholder art where needed. This is **M2**.
4. After the default bosses work, replace substitute stubs with unique fights (§c). Art, models, environments and SFX continue in parallel and swap into existing prefabs.

Only picking Lian, Iris or Astra should change a boss in a normal run. All eight girls must still be selectable, kidnapped and shown in the ending; use portrait cards until their models arrive.

| Milestone | Proposed date | Exit test |
|---|---|---|
| **M1 — playable greybox run, end-to-end** | **Sat Jan 2** (was Jan 5) | A fresh run goes from title through all three sectors to the Heptarch Engine and an ending card. Greybox and capsule placeholders are allowed. Double jump and acrobatics are granted by the real gear-tears and are required later. Death and retry work. No MVP bypass. All eight picks complete without a blocker, using substitute fallbacks if needed |
| **M2 — all MVP bosses with placeholder art** | **Fri Jan 8** (was Jan 12) | Lian, Iris, Astra and the Heptarch Engine have their full MVP movesets, telegraphs, phases, deathblows and rewards. Astra and the Heptarch Engine include the Titan/giant-punch sequence. M2 covers the default bosses; substitutes follow at the checkpoint below. Strikers, Gunners, scrap-as-XP and free printer refinements work throughout |
| **Substitute checkpoint** | **Mon Jan 11** for Kaede, Rhea and Vela; **Fri Jan 15** for Mireille and Noa (was Jan 15 and Jan 20) | Substitutes use their own kits on placeholder art. Runs still work if one is late |
| **M3 — art and audio pass** | **Thu Jan 14** for default-path art; **Sun Jan 17** for remaining MVP and substitutes (was Jan 17 and Jan 20) | Hero, default bosses, robots, arenas and three skyboxes swapped in; all eight girls have portraits and a presentation in the kidnapping and ending. Core SFX and ambience are integrated. Subtitles carry dialogue. Music is added only if its owner is decided |
| **M4 — Target extras and content freeze** | **Sun Jan 24** | Start Target extras as soon as parallel agents are free; concentrate on them Jan 18–24. Add them in priority order until the freeze. Freeze a Windows build that passes the full-run test, whether or not every extra is done |
| **Submission period** | **Jan 25–28** | Fix blockers, test the Windows build, finish and check the trailer and cover image, update AI disclosure, and submit before the deadline |

The FAQ says to submit **"by January 28 at 11:59 PM Central"**, which is **Jan 29, 12:59 AM ET**. Submit earlier if possible; aim for **Jan 27 (PROPOSED)**.

Target extras, proposed priority: full Sector 2 and its third squad; Sector 3 and remaining stolen abilities; Lancer, Bulwark and Captain; full Heptarch Engine; extra ability slots, grind rails and aerial parry; personal banter, operator holograms and gamepad polish; music once an owner is chosen. Miyako and Sector 4 remain stretch.

## b) Parallel lanes

### Dependencies

```mermaid
flowchart LR
  S[Designer: existing specs] --> G[World: remaining environments]
  S --> R[3D Modeler: placeholder shared rig]
  S --> F[Unity agent: fights and systems]
  G --> F
  R --> F
  F --> M1[M1: complete greybox run]
  M1 --> M2[M2: full default bosses]
  S --> C[Character Artist: concepts and portraits]
  C --> E[Elf: art approval]
  E --> A[3D Modeler: final mesh and animation]
  R --> A
  G --> W[World: environments and skyboxes]
  A --> U[Unity agent: swap art into prefabs]
  W --> U
  AU[Audio: SFX and ambience] --> U
  M2 --> SUB[Substitutes: Kaede, Rhea, Vela, then Mireille, Noa]
  U --> M3[M3: art and audio pass]
  SUB --> M4[M4: Target extras]
  M3 --> M4
  M4 --> P[REX MODE: release decision and submission]
  MU[REX MODE and Elf: music owner] --> MUSIC[Music]
  MUSIC --> P
```

### Ordered queues

Work down each list. If an item is blocked, move to the next independent item and report the blocker. Several Unity cloud agents may take separate items at once if they own different files.

#### Designer

1. **Done, Jan 1:** end-to-end integration checklist (`integration-checklist.md`), cinematic spec (`cinematic-spec.md`) and Kaede fight doc (`boss-slot1-kaede.md`).
2. **Done, Jan 1:** Vela (`boss-slot3-vela.md`), Mireille (`boss-slot1-mireille.md`) and Noa (`boss-slot2-noa.md`) fight docs, plus Sector 2 and Sector 3 encounters (`sector2-encounters-spec.md`, `sector3-encounters-spec.md`). Final-approach squads still need an encounter spec.
3. Stolen abilities and printer UI spec.
4. Target extras spec.
5. Balance and documentation fixes from playtests.

#### Character Artist

1. Iris: finalize turnaround, twin rings, thruster rig and ring launchers. **Depends on:** existing Iris concept and spec; Elf approves.
2. Striker and Gunner robots. **Depends on:** GDD §9.1 and existing robot concept; Elf approves.
3. Basic selection portraits for all eight girls, reusing existing turnarounds.
4. Astra Titan growth and Heptarch Engine. **Depends on:** existing concepts; Elf directs.
5. Substitute gear and plug-suit details: Kaede, Rhea, Vela, then Mireille and Noa.
6. Second portraits and expressions, kidnapping and mask-slip ending art, cover image.
7. Target robot types.

Hero and Lian concept work are removed from the active queue; support Lian's cleanup only if the 3D Modeler requests a reference change.

#### 3D Modeler

1. Finish Lian's outfit and plug-suit cleanup; deliver her rig, glaive, detachable gear and animations. **Depends on:** current cleanup; Elf reviews.
2. Iris mesh and animations on the shared adult rig, including detachable thruster rig and ring launchers. **Depends on:** Iris concept; shared rig conventions from Lian.
3. Striker and Gunner meshes and animations. **Depends on:** robot concepts.
4. Astra mesh, Titan scaling and shared giant-punch animation. **Depends on:** approved Astra concept.
5. Heptarch Engine mesh and animations. **Depends on:** approved final-boss concept and shared giant punch.
6. Substitutes: Kaede, Rhea, Vela, then Mireille and Noa. **Depends on:** their concepts and fight specs.
7. Shared kidnapping, hero gear-refit attachments, reunion and mask-slip animation polish, reusing the finished hero.
8. Target robots.

#### World

1. Fix any Sector 1 and Sector 2 issues found by QA, and install the existing Sector 1 and Sector 2 skyboxes. **Depends on:** committed Skybridge v2 and Foundry kits.
2. Sector 3 Crown Spire environment and skybox, keeping the existing S3-A, S3-B and S3-C gates, plus Astra's Titan arena. **Depends on:** Sector 3 greybox spec and existing Sector 3 scene.
3. Pairing Lounge, T0, printer rooms, final approach and Cradle Chamber environment art. **Depends on:** existing scenes and specs.
4. Target Sector 2 extension and grind rails.

#### Audio

1. Iris ring, kick, thruster and ring-trap SFX. **Depends on:** Iris spec and current Iris fight.
2. Missing traversal sounds: double jump, cliff dive and self-catch; reuse existing wall-run and wall-jump sounds. **Depends on:** GDD §5.1.
3. Heptarch Engine SFX; reuse existing Astra and Titan sounds where suitable. **Depends on:** final boss spec.
4. Lian gear-tear and shared gear-refit SFX, plus any gaps found while mapping existing sounds.
5. Substitute boss SFX: Kaede, Vela, then Mireille and Noa; reuse existing Brawler sounds for Rhea.
6. Mix pass and trailer from captured gameplay. Start collecting trailer footage after M2.
7. **Music: on hold.** Prepare cue timings only. Produce music after REX MODE and Elf decide ownership.

#### Unity agent

1. Run the full playable route and fix M1 blockers found in QA of `45da707`. **Fixed in code since `eb4072c`, pending a playtest:** `Sector2FoundryBootstrap.ResolveGirl()` now reads the saved lineup, so picking Rhea gives Iris. **Depends on:** `integration-checklist.md`.
2. Connect or verify the remaining Sector 3 → Astra → final approach → Heptarch Engine → ending route, and make every substitute stub safe for all eight picks. **Depends on:** [`heptarch-build-order.md`](heptarch-build-order.md).
   - **Unity fix — Heptarch twin blades:** parrying the twin blades must add engine posture: 27 perfect, 18 normal per hit.
   - **Unity fix — plinths:** keep P5 dark in MVP; the current code shows a fifth hologram. Order P1–P4 and their speakers by the GDD §7.2 roster order, not girl ID.
   - **Unity fix — final approach:** restore both final-approach squads and the printer. Players currently arrive at the final boss at level 8 instead of 10.
3. Finish full default movesets for Lian (including the decided **0.80 s** red low spinning sweep), Iris, Astra and Heptarch; Titan giant punch; stolen abilities and printer. Add the Target override for slot 2 health: `Sector2.asset` currently stores the MVP value, 280.
4. Swap in Lian's cleaned model, then Iris and robots, as they arrive. This can run in parallel with other Unity work.
5. Replace substitute stubs: Kaede, Rhea and Vela, then Mireille and Noa. For Rhea, follow the **Build readiness** order in [`boss-sector2-rhea.md`](boss-sector2-rhea.md). **Depends on:** M2 defaults and each fight spec.
6. Kidnapping and mask-slip ending for all eight girls. **Depends on:** `cinematic-spec.md` (done), portraits or models.
   - **Unity fix — kidnapping:** `PairingLoungeBootstrap` still runs the old **22 s, two-boss** kidnapping. Replace it with the **26 s, three-boss** timeline and bind all three bosses from the saved lineup.
   - **Unity fix — ending:** `EndingBeat` starts about **0.9 s late**, at the end of the final deathblow lock. Start its clock when the final deathblow starts.
7. Integrate remaining environments, skyboxes and SFX.
8. Target extras in the order listed in §a.
9. Daily Windows smoke build throughout; release candidate after Jan 24.

#### Elf

1. Review Lian's cleaned outfit and plug suit. **Depends on:** 3D Modeler's cleanup.
2. Review Iris and answer the art questions in `boss-sector2-iris.md` §12. **Depends on:** Iris concept.
3. Review Striker and Gunner concepts, then direct Astra's Titan growth, slow-motion giant punch and the Heptarch Engine.
4. Review substitute concepts and models as each arrives.
5. Review the ending and final art pass. If REX MODE and Elf decide Elf owns music, take over music production.

#### REX MODE

1. Review QA of the current build, including the playtest of the fixed Rhea-pick lineup (Iris must fight), and approve M1. **Depends on:** Unity agent's full-run test.
2. Review system changes: lineup, double jump and acrobatics, and scrap-as-XP progression. **Depends on:** integrated builds.
3. Agree music ownership with Elf. **Proposed:** decide by Jan 8; no other lane waits for this.
4. Play and approve M2, M3 and M4.
5. Make final calls on any late fallback and approve the Windows submission.

### What runs at the same time

| Period | Designer | Character Artist | 3D Modeler | World | Audio | Unity agent | Elf and REX MODE |
|---|---|---|---|---|---|---|---|
| **Jan 1–2 → M1** | Integration checklist, cinematics and all substitute fight docs on Jan 1; encounters | Iris, robots, basic portraits | Finish Lian cleanup; start Iris | Fix QA issues in Sectors 1 and 2; install skyboxes | Iris and remaining traversal SFX | Full-run test, lineup fix, final route and substitute fallbacks | Elf reviews Lian; REX MODE approves M1 |
| **Jan 3–8 → M2** | Abilities and printer UI spec; playtest fixes | Astra Titan and Heptarch; substitute concepts | Iris, robots; start Astra | Sector 3 environment and skybox | Heptarch SFX and remaining gear SFX | Full default bosses, Titan punch, abilities; swap in Lian | Elf reviews Iris and directs Titan; REX MODE and Elf settle music by Jan 8; REX MODE approves M2 |
| **Jan 9–17 → substitutes and M3** | Target extras spec; balance notes | Remaining portraits, ending art | Astra, Heptarch, substitute models | Lounge, printer rooms and final environments | Substitute SFX; mix | Substitute fights, cinematics, art and audio swaps | Elf approves batches; REX MODE approves M3 |
| **Jan 18–24 → M4** | Target playtest fixes | Target robots, cover image | Finish remaining cast; Target robots | Full Sector 2 and grind rails | Target SFX, trailer; music only if assigned | Target extras, playtests, performance fixes, freeze build | Elf reviews final art; REX MODE approves freeze |
| **Jan 25–28** | Fix only blocking design issues | Cover image fixes if needed | Fix only blocking asset issues | Fix only blocking level issues | Final mix and trailer | Fixes and Windows release builds | Elf reviews trailer; REX MODE submits |

## c) Substitutes

Substitutes are needed only when the player picks the default girl of that slot. Build their unique fights **after the default bosses and before Target extras**.

| Order | Girl | Slot chain | Current status | Target date (PROPOSED) |
|---:|---|---|---|---|
| 1 | **Kaede** | Lian → **Kaede** → Mireille | Spec **done**: `boss-slot1-kaede.md`; needs its unique Unity kit (`KaedeArchetype.asset`) | Jan 11 |
| 2 | **Rhea** | Iris → **Rhea** → Noa | Unique-kit spec refreshed for v0.6.7: `boss-sector2-rhea.md` (Rhea only), with build readiness and replacement order. Unity uses **Iris's fight as a stub** | Jan 11 |
| 3 | **Vela** | Astra → **Vela** | Spec **done**: `boss-slot3-vela.md`; needs its unique Unity kit | Jan 11 |
| 4 | **Mireille** | Second reserve in slot 1 | Spec **done**: [`boss-slot1-mireille.md`](boss-slot1-mireille.md); needs its unique Unity kit (`MireilleArchetype.asset`) | Jan 15 |
| 5 | **Noa** | Second reserve in slot 2 | Spec **done**: [`boss-slot2-noa.md`](boss-slot2-noa.md); needs its unique Unity gun-kata kit. Unity uses **Iris's fight as a stub** | Jan 15 |

**Interim fallback (PROPOSED), for new runs only:**

1. Use the normal girl if her fight is ready.
2. Otherwise, skip forward to the next ready unpicked girl in the same slot: Lian → Mireille if Kaede is missing; Iris → Noa if Rhea is missing.
3. If no later girl in that chain is ready, keep the normally assigned substitute and give her a **placeholder kit**: the default boss's moves on the shared rig, with her own name, portrait, banter and colour. This is how Rhea uses Iris's stub now.
4. Never use the picked girl as a boss, never duplicate a girl, and never skip a sector or boss. Recalculate the four Heptarch operators from the actual lineup.
5. Every fallback grants the slot's traversal unlock and XP. It gives the substitute's own signature ability if ready; otherwise give a generic copy of that slot's default signature ability.
6. If only Vela's turrets are deferred, disable only her turret module; she keeps her own fight. Vela's fallback keeps Astra's Titan growth and giant punch. Sector 2 fallbacks never get Titan growth.
7. Save the resolved lineup at run start and read that saved lineup in every arena. Retries and reloads keep it.

The full matrix is in [`integration-checklist.md`](integration-checklist.md) §3.

## d) Handoff artifacts

| Piece | Designer → all | Character Artist → 3D Modeler | 3D Modeler → Unity agent | Unity agent → REX MODE |
|---|---|---|---|---|
| Boss or cast member | Fight or story spec: moves, timings, telegraphs, phases, gear-tear parts | Approved concept and front/side/back turnaround, weapon, detachable gear, plug suit and portrait; Elf approves | FBX or GLB on the shared adult rig, materials, animation clips, sockets for weapons and `SignatureGear` | Unity prefab with boss data, collider, animator override, detachable gear and a retained placeholder fallback |
| Robot | Enemy and encounter spec | Robot concept and telegraph placement | Mesh, rig and attack clips | Enemy prefab using existing `EnemyData` and `SquadTrigger` |
| Level, arena or skybox | Greybox spec with dimensions and gates | Not required; World makes environment concepts | Not required | World delivers a greybox scene or prefab, then a drop-in environment and skybox with unchanged collision and pivots; Unity agent adds gameplay, NavMesh and checkpoints |
| Audio set | Event list in the relevant spec | — | Animation event timing where needed | Audio delivers named WAV/OGG files mapped to events; Unity agent adds them to `AudioClipBank` |
| System or cinematic | GDD section or short build spec | Portraits and storyboard if needed | Shared animation clips if needed | Scripts, ScriptableObjects and scene connections, plus a full-run smoke test |

Every handoff includes its source path, version and AI tools used for `AI_DISCLOSURE.md`. Unity can start with the spec, a greybox and a placeholder rig; final art swaps in later without changing gameplay timings.

Existing boss specs: Lian (`boss1-duelist-spec.md`), Iris (`boss-sector2-iris.md`), Astra (`boss-sector3-astra.md`), Heptarch Engine (`boss-final-heptarch.md`) and Rhea (`boss-sector2-rhea.md`). All three sector greybox specs, Sector 1 encounters and player-controller tuning also exist.

### Designer specs still to deliver, in priority order

The cinematic spec and the Kaede, Vela, Mireille and Noa documents are done and integrated into GDD v0.6.6. The Designer coordinator edits the GDD and this breakdown.

| Priority | Spec | Delivery |
|---:|---|---|
| — | [`integration-checklist.md`](integration-checklist.md): end-to-end integration and substitute fallback | **Written today, Jan 1** |
| 1 | [`cinematic-spec.md`](cinematic-spec.md): opening, kidnapping and ending | **Done, Jan 1; integrated into GDD v0.6.6** |
| 2 | [`boss-slot1-kaede.md`](boss-slot1-kaede.md): Kaede fight | **Done, Jan 1; integrated into GDD v0.6.6** |
| 3 | [`boss-slot3-vela.md`](boss-slot3-vela.md): Vela fight | **Done, Jan 1; integrated into GDD v0.6.6** |
| 4 | [`sector2-encounters-spec.md`](sector2-encounters-spec.md) and [`sector3-encounters-spec.md`](sector3-encounters-spec.md) | **Done, Jan 1**; final-approach squad encounter spec remains |
| 5 | [`boss-slot1-mireille.md`](boss-slot1-mireille.md): Mireille fight | **Done, Jan 1; integrated into GDD v0.6.6** |
| 6 | [`boss-slot2-noa.md`](boss-slot2-noa.md): Noa fight | **Done, Jan 1; integrated into GDD v0.6.6** |
| 7 | Stolen abilities and printer UI spec | **Then, Jan 3 (PROPOSED)** |
| 8 | Target extras spec | **Jan 9 (PROPOSED)** |

## e) Risks and bottlenecks

| Risk | Mitigation |
|---|---|
| **3D Modeler throughput.** Eight girls, robots and a final boss still need meshes, rigs and animation; the hero is done | Finish Lian's shared-rig setup first. Model in critical-path order. Reuse locomotion and reactions. Keep placeholder rigs playable and swap final models one at a time. If the queue stalls, REX MODE can assign parallel cloud work to separate characters using the same rig standard |
| **Music owner is undecided** between REX MODE and Elf | Keep music on hold. Ask for a decision by Jan 8. Ship with SFX, ambience and subtitles if still undecided. No gameplay timing depends on music |
| **Unity cloud agents editing the same files** | Give each agent separate scenes or data files. One agent or REX MODE owns `GameFlow`, `RunState`, `LineupRoller` and Build Settings. Integrate small changes daily |
| **Art approval waiting on Elf** | Send review batches, continue with placeholder art, and let the next independent task start while waiting |
| **Sector 2 is playable but QA is pending; substitutes use stubs** | Run `integration-checklist.md` before approving M1. Playtest the Rhea pick: the spawn bug is **fixed in code since `eb4072c`, pending a playtest**; picking Rhea must give Iris. Keep current stubs playable until unique kits replace them |
| **Breaking the complete run during integration** | Run an end-to-end smoke test after every integration. REX MODE reverts or holds a change that prevents reaching the ending |
| **Titan and Heptarch spectacle taking longer than expected** | Build one shared giant-punch sequence for Astra and the Heptarch Engine, first with placeholders |
| **Run length shorter than 30 minutes** | Measure a first-time playtest at M2 and again at M3. Add the existing encounters or traversal back only through design decisions; the removed extra MVP squads stay removed |
| **Windows build or submission problems** | Use the existing Windows build pipeline from M1 onward and keep Jan 25–28 free of new content |
| **Late fallback becoming the default plan** | Keep full scope. Only REX MODE activates a fallback, in the order in `schedule-check.md` |
