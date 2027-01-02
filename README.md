# AI Game Jam ARPG

Project files for the AI game jam ARPG.

## Project docs

- [`docs/PROJECT_CONTEXT.md`](docs/PROJECT_CONTEXT.md) — **start here.** Single source of truth: vision, design pillars, cast, decisions log, workflow, ownership, current state, open questions and quoted jam rules.
- [`AGENTS.md`](AGENTS.md) — instructions for every AI agent and tool (also loaded through `CLAUDE.md`, `GEMINI.md` and `.cursor/rules/`).
- [`docs/branch-guideline.md`](docs/branch-guideline.md) — guideline for `main`, the mode branches, and Elf's `the-nose-branch`.
- [`docs/team-plan.md`](docs/team-plan.md) — team and AI alignment plan (written as a pre-kickoff brainstorm; the full game design doc comes next).
- [`docs/overview.md`](docs/overview.md) — game overview (one page, current design).
- [`docs/lore.md`](docs/lore.md) — story and lore: premise, timeline, Great Houses, ending and the eight-world plan.
- [`docs/boss-art-answers.md`](docs/boss-art-answers.md) — Elf's answers on boss looks, the Heptarch Engine and what is still open.
- [`docs/GDD.md`](docs/GDD.md) — game design doc (current version in its header).
- [`docs/design/boss1-duelist-spec.md`](docs/design/boss1-duelist-spec.md) — Boss #1 Sector 1 Duelist build spec.
- [`docs/design/player-controller-tuning.md`](docs/design/player-controller-tuning.md) — player controller tuning targets.
- [`docs/design/sector1-greybox-spec.md`](docs/design/sector1-greybox-spec.md) — Sector 1 greybox layout spec.
- [`docs/design/sector1-encounters-spec.md`](docs/design/sector1-encounters-spec.md) — Sector 1 enemy encounter spec for robot-girl squads.
- [`docs/unity-setup.md`](docs/unity-setup.md) — Unity 6.7 LTS project setup, controls, and what still needs the editor.
- [`docs/audio/unity-audio-integration.md`](docs/audio/unity-audio-integration.md) — Unity URP audio integration for mixer, ducking, and playback.
- [QA checklists](docs/qa/) — first-open smoke test, Windows build, and jam compliance.
- [`docs/qa/proton-test-recipe.md`](docs/qa/proton-test-recipe.md) — Proton/CachyOS recipe for launching and measuring the Windows build.
- [`docs/trailer/`](docs/trailer/) — trailer plan (53.6 s, within the jam's 60-second cap).
- [`docs/references/x-links.md`](docs/references/x-links.md) — X posts REX MODE shared as references, with takeaways and decisions.

## Unity project

The Unity project lives at the repository root. Open it with **Unity 6000.7.1f1**. See [`docs/unity-setup.md`](docs/unity-setup.md) before the first open.

## Concept art

- [`concept-art/placeholders/2027-01-01/`](concept-art/placeholders/2027-01-01/) — placeholder style tests from 2027-01-01. Elf owns the final boss designs.
- [`concept-art/placeholders/2027-01-01/robot-girls/`](concept-art/placeholders/2027-01-01/robot-girls/) — robot-girl placeholders (final designs by Elf).
- [`concept-art/placeholders/2027-01-01/robot-girls/weapons/`](concept-art/placeholders/2027-01-01/robot-girls/weapons/) — R-1 Striker, R-2 Lancer and R-3 Gunner weapon concept sheets.
- [`concept-art/placeholders/2027-01-01/robot-girls/visors/`](concept-art/placeholders/2027-01-01/robot-girls/visors/) — R-1 Striker, R-2 Lancer and R-3 Gunner visor-state sheets.
- [`concept-art/placeholders/2027-01-01/turnarounds/`](concept-art/placeholders/2027-01-01/turnarounds/) — placeholder hero, glaive and robot turnaround sheets.
- [`concept-art/placeholders/2027-01-01/expressions/`](concept-art/placeholders/2027-01-01/expressions/) — placeholder hero and glaive expression sheets.
- [`concept-art/world/2027-01-01/`](concept-art/world/2027-01-01/) — placeholder world concepts.
- [`concept-art/world/2027-01-01/sector1-skybridge/`](concept-art/world/2027-01-01/sector1-skybridge/) — Sector 1 modular kit concepts.
- [`concept-art/world/2027-01-01/sector2/`](concept-art/world/2027-01-01/sector2/) — Sector 2 (Foundry Stacks) environment concepts.
- [`concept-art/world/2027-01-01/sector3/`](concept-art/world/2027-01-01/sector3/) — Sector 3 (Crown Spire) environment concepts.
- [`concept-art/world/2027-01-01/skyboxes/`](concept-art/world/2027-01-01/skyboxes/) — skybox set for Sectors 1–3.
- [`concept-art/world/2027-01-01/key-locations/`](concept-art/world/2027-01-01/key-locations/) — key location concepts: Sector 3 printer hub, Heptarch Engine arena, and Pairing Lounge. The Sector 1 checkpoint alcove pick is held back pending a redo for the greybox boss gate.
- [`concept-art/world/2027-01-01/key-locations/MODELER_NOTES.md`](concept-art/world/2027-01-01/key-locations/MODELER_NOTES.md) — modeler notes for key locations 01, 03, and 04.
- [`concept-art/world/2027-01-01/MODELER_NOTES_sectors2-3_skyboxes.md`](concept-art/world/2027-01-01/MODELER_NOTES_sectors2-3_skyboxes.md) — modeler notes for Sectors 2–3 and skyboxes.
- [`concept-art/world/2027-01-01/cover-study/`](concept-art/world/2027-01-01/cover-study/) — cover composition study: wide, capsule and vertical layouts, plus 630×500 itch crops and guides.

## Audio

- [`Assets/_Game/Audio/`](Assets/_Game/Audio/) — runtime SFX sets and ambience loops imported by Unity.
- Generator scripts and READMEs for those sets now live beside the WAVs under `Assets/_Game/Audio/`.

## Animation mock-up

- [`hero-animation-mockup/`](hero-animation-mockup/) — placeholder hero and mob robots with stand, jog, sprint, attack, hit and dodge clips, plus a browser viewer.
