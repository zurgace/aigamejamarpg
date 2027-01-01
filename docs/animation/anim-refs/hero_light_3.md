# Hero — Light 3 (combo ender, downward cut)

- Clip ID / target filename: hero_light_3 / hero_light_3.fbx
- Character: Hero (protagonist). Adult, faceless, eyes hidden by bangs. Katana on his **left hip**, drawn with his **right hand**; the astral left hand (#00F0FF) steadies the scabbard. Never mirror this clip.
- Status: draft reference complete (Jan 1, 2027). Key-pose images **not yet made**; awaiting coordinator approval. **Do not build before sign-off.**
- Source motion and license: Adapted from mock-up HeroRobot.fbx action Attack_Light3 (commit 80ed908, project-made). The mock-up clip is 0.767 s and must be retimed to 0.55 s.
- Total length: 0.55 s = 17 frames at 30 fps (16.5 intervals)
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

Combo ender. From the Light 2 follow-through the hero brings the blade overhead, takes the left hand onto the hilt, and cuts straight down with a full step through, with small knockback on the target. GDD §4.1/§4.7: **0.10 / 0.10 / 0.35 s**, damage 14, posture 12, dodge cancel **0.20–0.55 s**, forward step **0.5 m** (proposed).

Mock-up reference: "Two-handed downward ender with a full step through"; contact at 60 fps frame 6 (0.10 s), active 6–11.

## Reference links

| Type | Link | Timestamp or frame | What to observe |
| --- | --- | --- | --- |
| Technique | [Wikipedia — Kendo](https://en.wikipedia.org/wiki/Kendo) | fumikomi-ashi | Overhead strike lands together with the front-foot stamp; both hands on the hilt |
| Sequence | [Wikipedia — Iaido](https://en.wikipedia.org/wiki/Iaido) | striking or cutting | Downward cut follows a controlled raise |
| Animation principles | [Wikipedia — Twelve basic principles of animation](https://en.wikipedia.org/wiki/Twelve_basic_principles_of_animation) | anticipation, follow through | Raise overhead as anticipation, blade continues down past the target line |
| Motion source | mock-up Attack_Light3 | 60 fps frames 0–46 | Overhead raise at frames 2–4, contact at 6, low finish at 8–11 |

## Key poses and timing at 30 fps

| # | Pose | Frame range | Key frame | Time (s) | Spacing, easing, or hold | Silhouette and action | Key-pose image |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Light 2 follow-through | 1 | 1 | 0.000 | match Light 2 end | Blade on the hero's left (Light 2 ends there, coordinator decision) | pending |
| 2 | Overhead raise | 1–3 | 3 | 0.067 | anticipation | Blade rises overhead, left hand joins the hilt, left foot lifts to step | pending |
| 3 | Contact | 4 | 4 | 0.100 | fastest | Downward cut, arms extended forward, left foot stamps ahead | pending |
| 4 | Active end / low finish | 4–7 | 7 | 0.200 | decelerating | Blade ends low in front, torso pitched forward, back heel up | pending |
| 5 | Hold | 7–10 | 9 | 0.267 | hold | Low finish held briefly | pending |
| 6 | Recovery | 10–17 | 17 | 0.533 | ease in | Left hand returns to the scabbard, stance resets to ready | pending |

Startup ends at frame 4 (0.10 s). Active frames 4–7 (0.10–0.20 s). Recovery frames 7–17 (0.20–0.55 s).

## Contact frames and events

| Frame or range | Body part / object | Contact type | Gameplay event | Notes |
| --- | --- | --- | --- | --- |
| 3 | Left hand / hilt | grip | none | two-handed grip begins |
| 4 | Blade / target | hit | hit (damage 14, posture 12) | 0.10 s |
| 4 | Left foot | plant (stamp) | footstep (optional) | full step through |
| 7 | Blade | active end | none | cancel from 0.20 s |
| 17 | — | end | none | |

## Weight shift and anatomy

Weight rises slightly as the blade goes overhead, then drops forward onto the stepping left foot at contact. Hips and spine pitch forward in the low finish. Keep both elbows soft, wrists aligned with the blade, and the astral left hand clearly on the hilt during the cut, then back on the scabbard.

## Foot-saddle and hand-crescent arcs

| Limb | Frame range | Planned path | Turning points | Views |
| --- | --- | --- | --- | --- |
| Blade tip / hands | 1–7 | Up and back over the head, then a vertical crescent down and forward | top at frame 3, contact frame 4 | side |
| Left foot | 2–4 | Lifts, swings forward, stamps | plant frame 4 | side |
| Right foot | 4–7 | Heel rises as weight moves forward | — | side |

## Changes

| Date (ET) | Change | Approval |
| --- | --- | --- |
| Jan 1, 2027 | Reference document written. No key-pose images and no animation built yet. | |
