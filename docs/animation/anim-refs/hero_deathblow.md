# Hero — Deathblow

- Clip ID / target filename: hero_deathblow / hero_deathblow.fbx
- Character: Hero (protagonist). Adult, faceless, eyes hidden by bangs. Katana on his **left hip**, drawn with his **right hand**; the astral left hand (#00F0FF) steadies the scabbard. Never mirror this clip.
- Status: draft reference complete (Jan 1, 2027). Key-pose images **not yet made**; awaiting coordinator approval. **Do not build before sign-off.**
- Source motion and license: Adapted from mock-up HeroRobot.fbx action Deathblow (commit 80ed908, project-made). The mock-up clip is 0.90 s: draw at its 60 fps frame 3, contact at 14, slash 30–33. The mock-up stages a thrust; the coordinator decided on Jan 1, 2027 that the deathblow is a **cut** per the GDD, so the mock-up thrust is dropped and used only for timing.
- Total length: 0.90 s = 28 frames at 30 fps (27 intervals)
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

Finisher on a broken enemy. GDD §4.3: approach **0–0.12 s** (forced break: the hero dashes to the boss in 0.12 s, code-driven), the cut applies at **0.40 s** through **OnDeathblowImpact**, follow-through and recovery to **0.90 s**, sheathe at the end. Hero is invulnerable during the animation; player and target stay locked until 0.90 s. Boss1 duelist spec §7.2 staging: 0–0.12 s align in front of the boss; 0.12–0.40 s side-angle shot; at 0.40 s the cut through the armor lock with white-gold flash and sparks; 0.40–0.70 s hero passes beside the boss; 0.70–0.90 s hero sheathes. Stylized, no gore.

Decided (coordinator, Jan 1, 2027): hero_deathblow is a **cut** per the GDD, with impact at **frame 13 at 30 fps** (0.40 s), firing OnDeathblowImpact. The mock-up thrust (contact at its 60 fps frame 14) is dropped; only its draw, approach and sheathe timing are reused.

At 30 fps: 0.12 s = frame 4.6, 0.40 s = **frame 13**, 0.70 s = frame 22, 0.90 s = **frame 28**. (The GDD's "frame 24" and "frame 54" are 60 fps counts.)

## Reference links

| Type | Link | Timestamp or frame | What to observe |
| --- | --- | --- | --- |
| Draw | [UCSD Iaido Club — Basics: The Five Movements](https://ucsdiaidoclub.weebly.com/basics-the-five-movements.html) | Nukitsuke | Draw and step together |
| Sheathing | [Wikipedia — Iaido](https://en.wikipedia.org/wiki/Iaido) | noto, shaking blood from the blade | Cut, flick the blade, sheathe |
| Footwork | [Wikipedia — Kendo](https://en.wikipedia.org/wiki/Kendo) | fumikomi-ashi | Drive from the legs through the cut |
| Animation principles | [Wikipedia — Twelve basic principles of animation](https://en.wikipedia.org/wiki/Twelve_basic_principles_of_animation) | anticipation, timing, follow through | Anticipation before 0.40 s, hit stop at impact handled by code (0.12 s) |
| Motion source | mock-up Deathblow | 60 fps frames 0–54 | Timing of draw, drive and sheathe |

## Key poses and timing at 30 fps

| # | Pose | Frame range | Key frame | Time (s) | Spacing, easing, or hold | Silhouette and action | Key-pose image |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Start, aligned | 1 | 1 | 0.000 | | Facing the broken boss about 1.0 m away | pending |
| 2 | Approach / draw | 1–5 | 4 | 0.100 | code moves him during 0–0.12 s | Right hand draws from the left hip | pending |
| 3 | Wind-up | 5–10 | 9 | 0.267 | anticipation | Blade raised to the side/back, hips coiled, knees bent | pending |
| 4 | Impact cut | 13 | 13 | 0.400 | fastest; **OnDeathblowImpact** | Blade cuts through the boss's armor lock, front foot stamps, body lunged | pending |
| 5 | Follow-through, pass beside | 13–22 | 18 | 0.567 | decelerating | Blade finishes low across, hero steps past beside the boss | pending |
| 6 | Sheathe | 22–27 | 25 | 0.800 | | Blade flicked, returned to the left-hip saya | pending |
| 7 | End ready | 28 | 28 | 0.900 | | Sheathed combat stance | pending |

## Contact frames and events

| Frame or range | Body part / object | Contact type | Gameplay event | Notes |
| --- | --- | --- | --- | --- |
| 3–4 | Right hand / hilt | draw | draw | |
| 5 | — | approach end | none | 0.12 s |
| **13** | Blade / boss | hit | **OnDeathblowImpact** | 0.40 s; removes the segment once |
| 22–27 | Blade / saya | sheathe | sheathe | 0.70–0.90 s |
| 28 | — | end | none | lock released by code |

## Weight shift and anatomy

Approach keeps the body low and moving forward (code). Wind-up coils the hips away from the cut side and loads the back leg. At impact the back leg drives, the front foot stamps, hips rotate through the cut. Passing beside the boss shifts weight onto the lead leg. Sheathing turns the body slightly toward the left hip. Pair with girl_shared_deathblow_victim timing.

## Foot-saddle and hand-crescent arcs

| Limb | Frame range | Planned path | Turning points | Views |
| --- | --- | --- | --- | --- |
| Blade / right hand | 4–13 | Draw, up and back into the wind-up, then a diagonal crescent down through the target | impact 13 | side |
| Blade / right hand | 22–27 | Curve back to the left hip saya | sheathed ~27 | front |
| Front foot | 9–13 | Steps and stamps at impact | 13 | side |

## Changes

| Date (ET) | Change | Approval |
| --- | --- | --- |
| Jan 1, 2027 | Reference document written. No key-pose images and no animation built yet. | |
| Jan 1, 2027 | Coordinator: deathblow is a cut per the GDD, impact at frame 13 (30 fps); mock-up thrust dropped. | coordinator |
