# Hero — Light 1 (combo starter, draw cut)

- Clip ID / target filename: hero_light_1 / hero_light_1.fbx
- Character: Hero (protagonist). Adult, faceless, eyes hidden by bangs. Katana on his **left hip**, drawn with his **right hand**; the astral left hand (#00F0FF) steadies the scabbard. Never mirror this clip.
- Status: draft reference complete (Jan 1, 2027). Key-pose images **not yet made**; awaiting coordinator approval. **Do not build before sign-off.**
- Source motion and license: Adapted from the project mock-up hero-animation-mockup/fbx/HeroRobot.fbx action Attack_Light1 (commit 80ed908, made for this project, no third-party motion). The mock-up clip is 0.70 s and must be retimed to 0.40 s.
- Total length: 0.40 s = 13 frames at 30 fps (12 intervals)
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

First hit of the three-hit light string. From combat idle (katana sheathed, left hand on the scabbard) the hero draws from the left-hip scabbard and cuts across the front, then holds the follow-through so Light 2 can chain from it. GDD §4.7: startup / active / recovery **0.10 / 0.08 / 0.22 s**, damage 10, posture 8, dodge-cancel window **0.18–0.40 s**, forward step **0.3 m** (proposed), range 2.2 m. The next light starts 0.05 s into recovery. Must read from the third-person camera 4.5 m behind: the draw and the blade arc have to be visible in silhouette.

Mock-up reference (60 fps frames, from 0): draw at 2 (0.033 s), contact at 6 (0.10 s), active 6–10, cancel from 11. Its cut is "quick-draw cut, left to right".

## Reference links

| Type | Link | Timestamp or frame | What to observe |
| --- | --- | --- | --- |
| Technique: drawing cut | [UCSD Iaido Club — Basics: The Five Movements](https://ucsdiaidoclub.weebly.com/basics-the-five-movements.html) | Nukitsuke section | Push the blade out, turn the edge outward, step with the right foot, draw by pushing the right hand forward while the left pulls the saya back (saya-biki), then cut horizontally |
| Technique overview | [Wikipedia — Iaido](https://en.wikipedia.org/wiki/Iaido) | nukitsuke | Draw and saya-biki happen together; iaido sequence is draw, cut, shake off, sheathe |
| Draw intent | [Iaido-Nord — Nukitsuke with concept](https://en.iaido-nord.de/nukitsuke-concept/) | whole page | The first action is immediate; no long wind-up |
| Footwork | [Wikipedia — Kendo](https://en.wikipedia.org/wiki/Kendo) | fumikomi-ashi | Front foot stamps as the strike lands, driving the hips forward |
| Animation principles | [Wikipedia — Twelve basic principles of animation](https://en.wikipedia.org/wiki/Twelve_basic_principles_of_animation) | anticipation, arcs, follow through | Small anticipation, curved blade path, follow-through past contact |
| Motion source | mock-up Attack_Light1 | 60 fps frames 0–42 | Pose order and hand placement on this rig |

## Key poses and timing at 30 fps

| # | Pose | Frame range | Key frame | Time (s) | Spacing, easing, or hold | Silhouette and action | Key-pose image |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Combat idle, sheathed | 1 | 1 | 0.000 | match hero_idle_combat frame 1 | Right hand moves to the hilt, left hand on the scabbard | pending |
| 2 | Draw start | 1–2 | 2 | 0.033 | fast | Right hand pushes the hilt forward, left hand pulls the scabbard back; hips turn slightly right | pending |
| 3 | Blade clear, wind | 2–4 | 3 | 0.067 | accelerating | Blade leaves the saya and swings up to the hero's right; right foot begins to step | pending |
| 4 | Contact | 4 | 4 | 0.100 | fastest frame; hit event | Horizontal cut across the front, left to right, arm extended, front foot stamps | pending |
| 5 | Active end / follow-through | 4–6 | 6 | 0.167 | decelerating | Blade finishes on the hero's right, hips rotated right (Light 2 starts here and returns right to left) | pending |
| 6 | Hold for chain | 6–9 | 8 | 0.233 | hold | Follow-through held; Light 2 starts from here if chained (cancel window opens at 0.18 s) | pending |
| 7 | Recovery to ready | 9–13 | 13 | 0.400 | ease in | If not chained: blade returns toward ready, or stays drawn in the ready stance | pending |

Startup ends at frame 4 (0.10 s). Active runs frames 4–6 (0.10–0.18 s). Recovery runs frames 6–13 (0.18–0.40 s).

## Contact frames and events

| Frame or range | Body part / object | Contact type | Gameplay event | Notes |
| --- | --- | --- | --- | --- |
| 2 | Right hand / hilt | draw | draw (switch to drawn katana) | Mock-up shows the drawn blade from the draw frame |
| 4 | Blade / target | hit | hit (damage 10, posture 8) | Start of active frames, 0.10 s |
| 4 | Right foot | plant (stamp) | footstep (optional) | Fumikomi with the cut |
| 6 | Blade | active end | none | Cancel into dash or parry allowed from 0.18 s |
| 13 | — | end | none | Clip end; sheathe is a separate clip (hero_sheathe) |

## Weight shift and anatomy

Frames 1–3: weight settles slightly back and right as the draw loads the right hip. Frames 3–4: the right foot steps forward and the hips drive forward and rotate left through the cut; the 0.3 m forward step is code-driven. Frames 4–6: hips finish rotated toward the hero's left, front knee bent, back heel may lift. Keep the right elbow from locking, shoulders counter to the hips, head level and facing the target. Left hand stays on the scabbard and does not cross the blade.

## Foot-saddle and hand-crescent arcs

| Limb | Frame range | Planned path and direction | Turning points / contact | Views |
| --- | --- | --- | --- | --- |
| Blade tip / right hand | 2–6 | Rises out of the saya, arcs up and over the right shoulder, then sweeps horizontally left to right across the front in a crescent | Contact at frame 4 mid-arc | side, top |
| Left hand | 1–4 | Short pull back along the scabbard (saya-biki), then stays | — | side |
| Right foot | 2–4 | Lifts slightly, steps forward, stamps | plant at 4 | side |
| Left foot | 1–13 | Planted | — | — |

- Motion plot after building: not built
- Preview: not built

## Changes

| Date (ET) | Change | Approval |
| --- | --- | --- |
| Jan 1, 2027 | Reference document written. No key-pose images and no animation built yet. | |
