# Hero — Light 2 (return cut)

- Clip ID / target filename: hero_light_2 / hero_light_2.fbx
- Character: Hero (protagonist). Adult, faceless, eyes hidden by bangs. Katana on his **left hip**, drawn with his **right hand**; the astral left hand (#00F0FF) steadies the scabbard. Never mirror this clip.
- Status: draft reference complete (Jan 1, 2027). Key-pose images **not yet made**; awaiting coordinator approval. **Do not build before sign-off.**
- Source motion and license: Adapted from mock-up HeroRobot.fbx action Attack_Light2 (commit 80ed908, project-made). The mock-up clip is 0.667 s and must be retimed to 0.38 s.
- Total length: 0.38 s = 12 frames at 30 fps (11.4 intervals; use 12 frames)
- Loop: no
- Root mode: inplace (the list sets root motion **n** for every clip; code moves the hero, including the forward step)
- Author and date: Jam 3D Character Modeler, Jan 1, 2027

**Conventions:** 30 fps. Frame 1 = 0 s; seconds = (frame − 1) / 30. The GDD deathblow text and the mock-up timing count 60 fps frames; those are converted here. Left and right are the hero's own sides. GDD values are from docs/GDD.md (repo2, claude-mode) §2.1, §4.1, §4.2, §4.3 and §4.7. Frame numbers below are proposed.

## Approval workflow

| Gate | Evidence | Approved by | Date and time (ET) | Notes |
| --- | --- | --- | --- | --- |
| Research reference complete | this document | | | Written Jan 1, 2027 |
| Key-pose images approved | not yet created | | | Needs cloud-generated images of the hero, then coordinator sign-off |
| Final animation review | | | | Not built |

## Purpose and transition

Second hit of the light string. Starts from the Light 1 follow-through (blade on the hero's right, drawn) and makes a backhand return cut that swings **right to left** from the hero's point of view, ending with the blade on the hero's **left**. Coordinator decision, Jan 1, 2027. GDD §4.7: **0.08 / 0.08 / 0.22 s**, damage 10, posture 8, dodge cancel **0.16–0.38 s**, forward step **0.3 m** (proposed). Already armed, so no draw.

Mock-up reference: "Return cut, right to left, out of Light 1"; contact at 60 fps frame 5 (0.083 s), active 5–9.

## Reference links

| Type | Link | Timestamp or frame | What to observe |
| --- | --- | --- | --- |
| Technique | [Wikipedia — Kendo](https://en.wikipedia.org/wiki/Kendo) | fumikomi-ashi | Hip drive and front-foot stamp on each strike; continuous attacks keep the feet moving |
| Draw/return context | [Wikipedia — Iaido](https://en.wikipedia.org/wiki/Iaido) | cutting | Controlled cutting line, edge leading |
| Animation principles | [Wikipedia — Twelve basic principles of animation](https://en.wikipedia.org/wiki/Twelve_basic_principles_of_animation) | arcs, follow through, slow in/out | Reverse the arc without a stop; overlap in the torso |
| Motion source | mock-up Attack_Light2 | 60 fps frames 0–40 | Starts at AFTER_LIGHT1 pose |

## Key poses and timing at 30 fps

| # | Pose | Frame range | Key frame | Time (s) | Spacing, easing, or hold | Silhouette and action | Key-pose image |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Light 1 follow-through | 1 | 1 | 0.000 | match Light 1 frame 6–8 | Blade on the hero's right, hips turned toward his right | pending |
| 2 | Small reload | 1–2 | 2 | 0.033 | slight pull back | Blade draws a little further right and back (backhand reload), hips coil right | pending |
| 3 | Contact | 3–4 | 3 | 0.067 | fastest | Backhand return cut swinging right to left across the front, arm extended | pending |
| 4 | Active end | 4–6 | 6 | 0.167 | decelerating | Blade finishes on the hero's **left**, hips rotated left | pending |
| 5 | Hold for chain | 6–8 | 7 | 0.200 | hold | Light 3 starts from here if chained | pending |
| 6 | Recovery | 8–12 | 12 | 0.367 | ease in | Back toward ready if not chained | pending |

Direction (decided by the coordinator, Jan 1, 2027): Light 2 is a backhand return from Light 1, swinging right to left from the hero's point of view. The blade ends on the hero's **left**. Light 3 starts from that left-side finish.

Startup ends about frame 3 (0.08 s). Active about frames 3–6 (0.08–0.16 s). Recovery frames 6–12.

## Contact frames and events

| Frame or range | Body part / object | Contact type | Gameplay event | Notes |
| --- | --- | --- | --- | --- |
| 3 | Blade / target | hit | hit (damage 10, posture 8) | 0.08 s startup |
| 3 | Front foot | plant | footstep (optional) | small step, 0.3 m by code |
| 6 | Blade | active end | none | cancel window opens 0.16 s |
| 12 | — | end | none | |

## Weight shift and anatomy

Weight stays forward from Light 1. The hips unwind from right-rotated to left-rotated through the cut, shoulders lag slightly. Keep the front knee tracking over the toes. Left hand stays at the scabbard unless the coordinator prefers a two-handed grip; the mock-up keeps it one-handed.

## Foot-saddle and hand-crescent arcs

| Limb | Frame range | Planned path | Turning points | Views |
| --- | --- | --- | --- | --- |
| Blade tip / right hand | 1–6 | Crescent from the hero's right, across the front, to the hero's left, slightly rising then falling | contact frame 3 | top, front |
| Feet | 1–12 | Front foot small forward step | — | side |

## Changes

| Date (ET) | Change | Approval |
| --- | --- | --- |
| Jan 1, 2027 | Reference document written. No key-pose images and no animation built yet. | |
| Jan 1, 2027 | Coordinator: backhand return from Light 1, right to left from the hero's view; end pose fixed so the blade ends on the hero's left. | coordinator |
