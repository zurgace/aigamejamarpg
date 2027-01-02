# Hero — Heavy — Rising Cut

- Clip ID / target filename: hero_heavy_rising / hero_heavy_rising.fbx
- Character: Hero (protagonist). Adult, faceless, eyes hidden by bangs. Katana on his **left hip**, drawn with his **right hand**; the astral left hand (#00F0FF) steadies the scabbard. Never mirror this clip.
- Status: draft reference complete (Jan 1, 2027). Key-pose images **not yet made**; awaiting coordinator approval. **Do not build before sign-off.**
- Source motion and license: Adapted from mock-up HeroRobot.fbx action Attack_Heavy (commit 80ed908, project-made). The mock-up clip is 1.10 s and must be retimed to 0.92 s.
- Total length: 0.92 s = 28 frames at 30 fps (27.6 intervals)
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

Single heavy attack, no charge. The hero draws, drops low with the blade behind and down, holds briefly so the wind-up reads, then drives upward through the target, launching light robots slightly and breaking Bulwark frontal shields. GDD §4.1/§4.7: **0.35 / 0.12 / 0.45 s**, damage 25, posture 30, dodge cancel **0.47–0.92 s**, forward step **0.5 m** (proposed), range 2.5 m. Heavy hitstop 0.07 s.

Mock-up reference: "Rising Cut: drop low with the blade behind, hold, then drive up through the target"; draw at 60 fps frame 6, contact at 21 (0.35 s), active 21–27.

## Reference links

| Type | Link | Timestamp or frame | What to observe |
| --- | --- | --- | --- |
| Draw | [UCSD Iaido Club — Basics: The Five Movements](https://ucsdiaidoclub.weebly.com/basics-the-five-movements.html) | Nukitsuke | Draw mechanics from the left hip with saya-biki |
| Footwork | [Wikipedia — Kendo](https://en.wikipedia.org/wiki/Kendo) | fumikomi-ashi | Legs drive the strike; front foot stamps |
| Animation principles | [Wikipedia — Twelve basic principles of animation](https://en.wikipedia.org/wiki/Twelve_basic_principles_of_animation) | anticipation, staging, slow in/out | Long readable anticipation (0.35 s), fast release, follow-through upward |
| Motion source | mock-up Attack_Heavy | 60 fps frames 0–66 | Low loaded pose at 15–19, rising contact at 21, high finish at 26 |

## Key poses and timing at 30 fps

| # | Pose | Frame range | Key frame | Time (s) | Spacing, easing, or hold | Silhouette and action | Key-pose image |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Combat idle, sheathed | 1 | 1 | 0.000 | | | pending |
| 2 | Draw | 2–5 | 4 | 0.100 | | Right hand draws from the left hip, blade comes out low | pending |
| 3 | Drop low, blade behind | 5–9 | 8 | 0.233 | ease in | Knees bend, hips drop and coil right, blade trails low behind the right hip | pending |
| 4 | Loaded hold | 9–11 | 10 | 0.300 | short hold | Lowest pose, readable wind-up | pending |
| 5 | Contact, rising | 12 | 12 | 0.367 | fastest; legs extend | Blade sweeps upward in front of the body, front foot stamps | pending |
| 6 | Active end, high finish | 12–15 | 15 | 0.467 | decelerating | Blade finishes high and forward, torso leaning back slightly | pending |
| 7 | Recovery | 15–28 | 28 | 0.900 | ease in | Blade lowers to ready | pending |

Startup ends about frame 12 (0.35 s = frame 11.5). Active about frames 12–15 (0.35–0.47 s). Recovery frames 15–28 (to 0.92 s).

## Contact frames and events

| Frame or range | Body part / object | Contact type | Gameplay event | Notes |
| --- | --- | --- | --- | --- |
| 4 | Right hand / hilt | draw | draw | mock-up draw at 0.10 s |
| 12 | Blade / target | hit | hit (damage 25, posture 30) | 0.35 s |
| 12 | Front foot | plant | footstep (optional) | |
| 15 | Blade | active end | none | cancel from 0.47 s |
| 28 | — | end | none | |

## Weight shift and anatomy

Frames 1–8: weight drops and shifts onto the back leg as the body coils. Frames 9–11: held compression, knees bent, heels grounded. Frames 11–15: legs extend, hips drive forward and up, the torso rises; the blade travels from low behind to high in front. Watch knee direction over the toes in the deep crouch; this is a joint where extra edge loops help (REX MODE's deformation tip).

## Foot-saddle and hand-crescent arcs

| Limb | Frame range | Planned path | Turning points | Views |
| --- | --- | --- | --- | --- |
| Blade tip / right hand | 4–15 | Out of the saya, down and back behind the hip, then a rising crescent up and forward | lowest at frame 9–10, contact 12, top 15 | side |
| Hips | 1–15 | Down, then up and forward | low at 9 | side |
| Front foot | 10–12 | Steps and stamps | plant 12 | side |

## Changes

| Date (ET) | Change | Approval |
| --- | --- | --- |
| Jan 1, 2027 | Reference document written. No key-pose images and no animation built yet. | |
