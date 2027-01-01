# Parallel Work Breakdown — GDD v0.6.4

*Written with Grok Bot, Jan 1, 2027 (America/Detroit). Schedule dates are **PROPOSED**.*

**Plan: full scope, no cuts (Peter, Jan 1).** Keep the **21 person-day** boss and main-cast scope and work in parallel across bots and cloud agents. Not everything has to be finished, but every integrated build must allow a complete run from a beginning to an ending.

Starting point: `claude-mode` at `f3ef876`. The repository already has title, opening, tutorial, home-base, Sector 1, Sector 3, final and ending scenes, plus Lian and prototype Conductor and Heptarch controllers. Sector 2 is still missing, and Sector 1 currently leads to Sector 3. Concept turnarounds already exist under `concept-art/placeholders/2027-01-01/turnarounds/`; review and finish those rather than starting over.

## Owners

| Owner | Responsibility |
|---|---|
| **Designer** | Specs and GDD |
| **Character Artist** | 2D concepts, turnarounds and portraits |
| **3D Modeler** | Jam 3D Character Modeler: meshes, rigs and animation |
| **World** | Jam World & Level Artist: greyboxes, environments and skyboxes |
| **Audio** | Jam Audio & Trailer Producer: SFX, ambience and trailer. Music is on hold until Peter and Elf decide who owns it |
| **Unity agent** | Claude Code/Grok Build cloud agents: implementation |
| **Elf** | Boss and robot-girl art and boss spectacle direction; approves character and spectacle art |
| **Peter** | REX MODE: systems, GitHub and final calls |

All characters are clearly adult and livestream-safe, and are original archetypes.

## a) MVP-critical path first

Order of play and first integration:

**Title → Pairing Lounge (pick 1 of 8) → kidnapping → T0 tutorial → K1 home base and printer → Sector 1 mobs → Boss 1 (Lian) → Sector 2 lean → Iris → Sector 3 → Astra → Heptarch Engine → ending card.**

The printer is also used after each sector boss.

1. **Jan 1–2:** connect the opening, Sector 1 and Lian. Start a temporary ending card after Lian so this first slice has an ending.
2. **Jan 2–3:** add lean Sector 2 and a placeholder Iris fight with the acrobatics grant. Move the temporary ending to the latest completed stage.
3. **Jan 3–5:** connect Sector 3, Astra, the final approach, the Heptarch Engine and the ending card. Remove temporary endings from the normal run. This is **M1**.
4. **Jan 6–12:** replace temporary boss fights with the full default movesets, two phases, Titan giant punch and Heptarch mechanics, still using placeholder art where needed. This is **M2**.
5. After the default bosses work, add substitutes (§c). Meanwhile art, models, environments and SFX are produced in parallel and swapped into the existing prefabs.

Only picking Lian, Iris or Astra changes a boss in a normal run. All eight girls must still be selectable, kidnapped and shown in the ending; use portrait cards until their models arrive.

| Milestone | Proposed date | Exit test |
|---|---|---|
| **M1 — playable greybox run, end-to-end** | **Tue Jan 5** | A fresh run goes from title through all three sectors to the Heptarch Engine and an ending card. Greybox and capsule placeholders are allowed. Double jump and acrobatics are granted by the real gear-tears and are required later. Death and retry work. No MVP bypass. All eight picks complete without a blocker, using substitute fallbacks if needed |
| **M2 — all MVP bosses with placeholder art** | **Tue Jan 12** | Lian, Iris, Astra and the Heptarch Engine have their full MVP movesets, telegraphs, phases, deathblows and rewards. Astra and the Heptarch Engine include the Titan/giant-punch sequence. M2 covers the default bosses; substitutes follow at the checkpoint below. Strikers, Gunners, scrap-as-XP and free printer refinements work throughout |
| **Substitute checkpoint** | **Fri Jan 15** for Kaede, Rhea and Vela; **Wed Jan 20** for Mireille and Noa | Substitutes use their own kits on placeholder art. Runs still work if one is late |
| **M3 — art and audio pass** | **Sun Jan 17** for default-path art; **Wed Jan 20** for remaining MVP and substitutes | Hero, default bosses, robots, arenas and three skyboxes swapped in; all eight girls have portraits and a presentation in the kidnapping and ending. Core SFX and ambience are integrated. Subtitles carry dialogue. Music is added only if its owner is decided |
| **M4 — Target extras and content freeze** | **Sun Jan 24** | Add Target extras in priority order until the freeze. Freeze a Windows build that passes the full-run test, whether or not every extra is done |
| **Submission period** | **Jan 25–28** | Fix blockers, test the Windows build, finish and check the trailer and cover image, update AI disclosure, and submit before the deadline |

The FAQ says to submit **"by January 28 at 11:59 PM Central"**, which is **Jan 29, 12:59 AM ET**. Submit earlier if possible; aim for **Jan 27 (PROPOSED)**.

Target extras, proposed priority: full Sector 2 and its third squad; Sector 3 and remaining stolen abilities; Lancer, Bulwark and Captain; full Heptarch Engine; extra ability slots, grind rails and aerial parry; personal banter, operator holograms and gamepad polish; music once an owner is chosen. Miyako and Sector 4 remain stretch.

## b) Parallel lanes

### Dependencies

```mermaid
flowchart LR
  S[Designer: existing specs] --> G[World: greyboxes]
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
  M4 --> P[Peter: release decision and submission]
  MU[Peter and Elf: music owner] --> MUSIC[Music]
  MUSIC --> P
```

### Ordered queues

Work down each list. If an item is blocked, move to the next independent item and report the blocker. Several Unity cloud agents may take separate items at once if they own different files.

#### Designer

1. End-to-end integration checklist for M1, covering each transition, ability grant and retry. **Depends on:** nothing new.
2. Ending and opening cinematic build spec for all eight girls. **Depends on:** GDD §6.
3. Kaede fight doc. **Depends on:** existing Duelist spec.
4. Vela fight doc, including turrets.
5. Mireille fight doc.
6. Noa dedicated fight doc.
7. Remaining specs in §d, then balance notes from playtests.

The full missing-spec list is in §d.

#### Character Artist

1. Hero: finalize the existing adult faceless hero turnaround, six hair colours and cyan astral left hand. **Depends on:** existing GDD protagonist spec; Peter reviews.
2. Lian: finalize turnaround, glaive, detachable gear and plug-suit state. **Depends on:** Boss #1 spec; Elf approves.
3. Striker and Gunner robots. **Depends on:** GDD §9.1; Elf approves.
4. Iris: turnaround, twin rings, thruster rig and ring launchers. **Depends on:** Iris spec; Elf approves.
5. Basic selection portraits for all eight girls, reusing existing turnarounds. **Depends on:** existing concepts.
6. Astra, Titan growth and Heptarch Engine. **Depends on:** Astra and final boss specs; Elf directs.
7. Substitutes: Kaede, Rhea, Vela, then Mireille and Noa. **Depends on:** existing GDD kits; use new fight docs for gear details when available.
8. Second portraits and expressions, kidnapping and mask-slip ending art, cover image.
9. Target robot types.

#### 3D Modeler

1. Shared adult humanoid placeholder rig with standard sockets, idle, locomotion, hit, break, deathblow and defeat clips. **Depends on:** existing specs only.
2. Hero mesh, rig, six hair-colour setup, astral hand and remaining hero animations. **Depends on:** approved hero concept.
3. Lian mesh, rig, glaive and detachable gear. **Depends on:** shared rig and approved Lian concept.
4. Striker and Gunner meshes and animations. **Depends on:** robot concepts.
5. Iris mesh and animations, sharing locomotion with the common rig. **Depends on:** approved Iris concept and Iris spec.
6. Astra mesh, Titan scaling and shared giant-punch animation. **Depends on:** approved Astra concept.
7. Heptarch Engine mesh and animations. **Depends on:** approved final-boss concept and shared giant punch.
8. Substitutes: Kaede, Rhea, Vela, then Mireille and Noa. **Depends on:** their concepts and fight specs; reuse shared clips.
9. Shared kidnapping, gear-tear, reunion and mask-slip animation polish.
10. Target robots.

#### World

1. Finish and align Sector 1 Skybridge and Lian's arena greyboxes, including T0 and K1. **Depends on:** Sector 1 greybox spec.
2. Sector 2 lean Foundry greybox: 230 m MVP route, double-jump gap, 28 m arena, four walls, two platforms, steam vents and acrobatics exit. **Depends on:** Sector 2 greybox spec.
3. Sector 3 Crown Spire greybox with S3-A, S3-B and S3-C, plus Astra's Titan arena. **Depends on:** Sector 3 greybox spec.
4. Pairing Lounge, printer rooms, final approach and Cradle Chamber greybox fixes. **Depends on:** existing specs.
5. Sector 1 environment and skybox, then Sector 2 environment and skybox, then Sector 3 environment and skybox. **Depends on:** corresponding greybox passing traversal tests.
6. Opening lounge, printer rooms, final arena and ending environment art.
7. Target Sector 2 extension and grind rails.

#### Audio

1. Shared combat SFX: white and red telegraphs, sword hits, parries, guard, dodge, posture break and deathblow. **Depends on:** existing combat events.
2. Striker, Gunner and Lian SFX; Lian gear-tear. **Depends on:** existing boss and encounter specs.
3. Traversal SFX: double jump, wall run, wall jump, cliff dive and self-catch. **Depends on:** GDD §5.1.
4. Iris ring, kick, thruster and ring-trap SFX; Foundry steam vents. **Depends on:** Iris spec.
5. Astra, Titan giant punch and Heptarch Engine SFX. **Depends on:** Astra and final boss specs.
6. Lounge, kidnapping, printer, UI and ending ambience and SFX.
7. Substitute boss SFX in the order Kaede, Rhea, Vela, Mireille, Noa.
8. Mix pass and trailer from captured gameplay. Start collecting trailer footage after M2.
9. **Music: on hold.** Prepare cue timings only. Produce music after Peter and Elf decide ownership.

#### Unity agent

1. Connect title, lounge, kidnapping, T0, K1, Sector 1 and Lian; add the temporary ending card. Replace the seeded lineup with fixed slots. **Depends on:** existing scenes and GDD §7.2.
2. Build Sector 2 and Iris; grant acrobatics and connect all gates per GDD §13.1. Remove MVP bypasses. Apply the two accepted decisions: remove extra MVP squads; slot 2 boss has 2 × 280 HP in MVP and 2 × 360 in Target. **Depends on:** Iris spec (done), Sector 2 greybox, placeholder rig.
3. Connect Sector 3, Astra, final approach, Heptarch Engine and ending; build the universal substitute fallback. **Depends on:** greyboxes and existing boss specs.
4. Finish full default movesets for Lian, Iris, Astra and Heptarch; Titan giant punch; stolen abilities and printer. **Depends on:** M1 and existing specs.
5. Substitutes: Kaede, Rhea and Vela, then Mireille and Noa. **Depends on:** M2 defaults and each fight spec.
6. Swap in character prefabs, environments and SFX as they arrive. This can run in parallel from M1. **Depends on:** stable prefab interfaces and delivered assets.
7. Kidnapping and mask-slip ending for all eight girls. **Depends on:** portraits or models and ending spec.
8. Target extras in the order listed in §a.
9. Daily Windows smoke build throughout; release candidate after Jan 24.

#### Elf

1. Review the first batch: hero (with Peter), Lian, Striker and Gunner. **Depends on:** concepts from Character Artist.
2. Review Iris and answer the art questions in `boss-sector2-iris.md` §12. **Depends on:** Iris concept.
3. Direct Astra's Titan growth, slow-motion giant punch and the Heptarch Engine. **Depends on:** Astra and final boss specs.
4. Review substitute concepts and models as each arrives.
5. Review the ending and final art pass. If Peter and Elf decide Elf owns music, take over music production.

#### Peter

1. Set integration rules and merge the M1 build. **Depends on:** Unity agent's passing full-run test.
2. Agree music ownership with Elf. **Proposed:** decide by Jan 8; no other lane waits for this.
3. Approve hero presentation and review system changes: lineup, progression and traversal. **Depends on:** integrated builds.
4. Play and approve each milestone build, M1 through M4.
5. Make final calls on any late fallback and approve the Windows submission.

### What runs at the same time

| Period | Designer | Character Artist | 3D Modeler | World | Audio | Unity agent | Elf and Peter |
|---|---|---|---|---|---|---|---|
| **Jan 1–5 → M1** | Integration checklist, opening and ending spec | Finish hero, Lian and robot concepts | Placeholder shared rig; start hero and Lian | Sector 1, Sector 2, Sector 3 and final greyboxes | Shared combat, robot and Lian SFX | Connect opening and Sector 1, then Sectors 2 and 3, final boss and ending | Elf reviews first concepts; Peter approves M1 |
| **Jan 6–12 → M2** | Kaede and Vela fight docs; M1 playtest fixes | Iris, eight basic portraits, Astra and Heptarch | Lian, robots, Iris; start Astra | Sector 1 environment and skybox; Sector 2 environment | Traversal, Iris and Astra SFX | Full default bosses, Titan punch, Heptarch, abilities; first art swaps | Elf reviews Iris and directs Titan; Peter and Elf settle music by Jan 8; Peter approves M2 |
| **Jan 13–20 → substitutes and M3** | Mireille and Noa fight docs; Sector 2 and 3 encounter specs | Kaede, Rhea, Vela, Mireille, Noa; ending art | Astra and Heptarch; substitute models | Sector 3, lounge and final environments; skyboxes | Heptarch, story and substitute SFX; mix | Substitute fights, story cinematics, art and audio swaps | Elf approves batches; Peter reviews substitute checkpoint and approves M3 |
| **Jan 21–24 → M4** | Target specs and balance fixes | Second portraits, Target robots, cover image | Finish remaining cast; Target robots | Full Sector 2 and grind rails | Target SFX, trailer footage; music only if assigned | Target extras, performance fixes, freeze build | Elf reviews final art; Peter approves freeze |
| **Jan 25–28** | Fix only blocking design issues | Cover image fixes if needed | Fix only blocking asset issues | Fix only blocking level issues | Final mix and trailer | Fixes and Windows release builds | Elf reviews trailer; Peter submits |

## c) Substitutes

Substitutes are needed only when the player picks the default girl of that slot. Build their unique fights **after the default bosses and before Target extras**. Their basic portraits are still needed in M1 for selection and story cards.

| Order | Girl | Slot chain | Current design coverage | Target date (PROPOSED) |
|---:|---|---|---|---|
| 1 | **Kaede** | Lian → **Kaede** → Mireille | Shared Duelist spec and GDD §6.4; dedicated fight doc missing | Jan 15 |
| 2 | **Rhea** | Iris → **Rhea** → Noa | **Done:** `boss-sector2-rhea.md` | Jan 15 |
| 3 | **Vela** | Astra → **Vela** | Short reuse notes in `boss-sector3-astra.md` §1.2; dedicated fight doc missing | Jan 15 |
| 4 | **Mireille** | Second reserve in slot 1 | Shared Duelist spec and GDD §6.4; dedicated fight doc missing | Jan 20 |
| 5 | **Noa** | Second reserve in slot 2 | Gun-kata subsection in `boss-sector2-rhea.md` §12.2; dedicated fight doc missing | Jan 20 |

Mireille and Noa do not appear as bosses in a normal run when the first substitutes are ready, but they can temporarily replace a missing first substitute. Rhea's implementation uses her existing spec, so the Designer writes Vela's missing spec next.

**Interim fallback (PROPOSED), for new runs only:**

1. Use the normal girl if her fight is ready.
2. Otherwise, skip forward to the next ready unpicked girl in the same slot: Lian → Mireille if Kaede is missing; Iris → Noa if Rhea is missing.
3. If no later girl in that chain is ready, keep the normally assigned substitute as the character and give her a **placeholder kit**: the default boss's moves on the shared rig, with her own name, portrait, banter and colour. This covers Vela, who has no later reserve, and any slot with no ready substitute.
4. Never use the picked girl as a boss, never duplicate a girl, and never skip a sector or boss. Recalculate the four Heptarch operators from the actual lineup.
5. Every fallback grants the slot's traversal unlock and XP. It gives the substitute's own signature ability if ready; otherwise give a generic copy of that slot's default signature ability, so the player still receives a working ability.
6. Vela's fallback uses Astra's moves but keeps Astra's Titan growth and giant punch. Sector 2 fallbacks never get Titan growth.
7. Save the resolved lineup at run start. Retries and reloads keep it even if another substitute becomes ready later.

Test all eight picks with (1) only default bosses ready, (2) only some substitutes ready and (3) every substitute ready. Each test must reach the ending.

## d) Handoff artifacts

| Piece | Designer → all | Character Artist → 3D Modeler | 3D Modeler → Unity agent | Unity agent → Peter |
|---|---|---|---|---|
| Boss or cast member | Fight or story spec: moves, timings, telegraphs, phases, gear-tear parts | Approved concept and front/side/back turnaround, weapon, detachable gear, plug suit and portrait; Elf approves | FBX or GLB on the shared adult rig, materials, animation clips, sockets for weapons and `SignatureGear` | Unity prefab with boss data, collider, animator override, detachable gear and a retained placeholder fallback |
| Robot | Enemy and encounter spec | Robot concept and telegraph placement | Mesh, rig and attack clips | Enemy prefab using existing `EnemyData` and `SquadTrigger` |
| Level, arena or skybox | Greybox spec with dimensions and gates | Not required; World makes environment concepts | Not required | World delivers a greybox scene or prefab, then a drop-in environment and skybox with unchanged collision and pivots; Unity agent adds gameplay, NavMesh and checkpoints |
| Audio set | Event list in the relevant spec | — | Animation event timing where needed | Audio delivers named WAV/OGG files mapped to events; Unity agent adds them to `AudioClipBank` |
| System or cinematic | GDD section or short build spec | Portraits and storyboard if needed | Shared animation clips if needed | Scripts, ScriptableObjects and scene connections, plus a full-run smoke test |

Every handoff includes its source path, version and AI tools used for `AI_DISCLOSURE.md`. Unity can start with the spec, a greybox and a placeholder rig; final art swaps in later without changing gameplay timings.

Existing boss specs: Lian (`boss1-duelist-spec.md`), Iris (`boss-sector2-iris.md`), Astra (`boss-sector3-astra.md`), Heptarch Engine (`boss-final-heptarch.md`) and Rhea (`boss-sector2-rhea.md`). All three sector greybox specs, Sector 1 encounters and player-controller tuning also exist.

### Missing Designer specs, in priority order

| Priority | Missing spec | Needed by (PROPOSED) | Contents |
|---:|---|---|---|
| 1 | **End-to-end integration and substitute-fallback checklist** | Jan 2 | Scene transitions, ability grants, checkpoints, retries and the eight-pick test matrix |
| 2 | **Opening, kidnapping and ending cinematic spec** | Jan 4 | One build sheet combining existing GDD story and lounge notes: shots, timings, lines for all eight girls, mask slip, credits and art swaps |
| 3 | **Kaede fight doc** | Jan 7 | Slot 1 substitute: iaido slashes, teleport dashes, delayed red slash and Foldstep Draw |
| 4 | **Vela fight doc** | Jan 9 | Slot 3 substitute: prism beams, gravity well, turrets, misfire opening and Titan phase |
| 5 | **Sector 2 and Sector 3 encounter specs** | Jan 10 | Squad waves, placement, rewards and final-approach squads, equivalent to `sector1-encounters-spec.md` |
| 6 | **Mireille fight doc** | Jan 12 | Slot 1 second reserve: ballet fencing, echoes, ripostes and Second Step |
| 7 | **Noa fight doc** | Jan 14 | Slot 2 second reserve: dedicated gun-kata fight adapted from `boss-sector2-rhea.md` |
| 8 | **Stolen abilities and printer UI spec** | Jan 16 | Consolidate acquisition, switching, free refinements and hero animations from GDD §10 |
| 9 | **Target extras spec** | Jan 18 | Full Sector 2, grind rails, additional robot types and ability slots |

## e) Risks and bottlenecks

| Risk | Mitigation |
|---|---|
| **3D Modeler throughput.** The hero, eight girls, robots and a final boss all need meshes, rigs and animation | Finish the shared rig first. Model in critical-path order. Reuse locomotion and reactions. Keep placeholder rigs playable and swap final models one at a time. If the queue stalls, Peter can assign parallel cloud work to separate characters using the same rig standard |
| **Music owner is undecided** between Peter and Elf | Keep music on hold. Ask for a decision by Jan 8. Ship with SFX, ambience and subtitles if still undecided. No gameplay timing depends on music |
| **Unity cloud agents editing the same files** | Give each agent separate scenes or data files. One agent or Peter owns `GameFlow`, `RunState`, `LineupRoller` and Build Settings. Integrate small changes daily |
| **Art approval waiting on Elf** | Send review batches, continue with placeholder art, and let the next independent task start while waiting |
| **Sector 2 missing from the current build** | Put Sector 2 immediately after Sector 1 in the critical path. M1 requires the real acrobatics grant and gated routes |
| **Breaking the complete run during integration** | Run an end-to-end smoke test after every integration. Peter reverts or holds a change that prevents reaching the ending |
| **Titan and Heptarch spectacle taking longer than expected** | Build one shared giant-punch sequence for Astra and the Heptarch Engine, first with placeholders |
| **Run length shorter than 30 minutes** | Measure a first-time playtest at M2 and again at M3. Add the existing encounters or traversal back only through design decisions; the removed extra MVP squads stay removed |
| **Windows build or submission problems** | Use the existing Windows build pipeline from M1 onward and keep Jan 25–28 free of new content |
| **Late fallback becoming the default plan** | Keep full scope. Only Peter activates a fallback, in the order in `schedule-check.md` |
