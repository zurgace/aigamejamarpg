# Hero — Quick draw — Reversed Tide

- Clip ID / target filename: hero_quickdraw / hero_quickdraw.fbx
- Character: Hero (protagonist). Adult, faceless, eyes hidden by bangs. Katana on his **left hip**, drawn with his **right hand**; the astral left hand (#00F0FF) steadies the scabbard. Never mirror this clip.
- Status: draft reference complete (Jan 1, 2027). Key-pose images **not yet made**; awaiting coordinator approval. **Do not build before sign-off.**
- Source motion and license: Custom. No mock-up clip exists (status: needed). Planned base: none; hand-keyed, optionally starting from mock-up Attack_Light1 draw poses as reference only.
- Total length: 0.65 s = 20 frames at 30 fps (19.5 intervals)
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

Starter quick draw (GDD §4.7). On the ground, one press **sheathes the katana (0–0.20 s)**, then returns it in **one fast horizontal cut** (0.20–0.30 s) across a **3.0 m long, 1.5 m wide** area in front of the hero, and recovers to 0.65 s. Damage 20, posture 22, once per enemy, up to 3. Dodge-cancel window **0.30–0.65 s**. Forward step **1.5 m during the active frames**, driven by code. Cooldown 4.0 s. No i-frames. Starts only from idle, running or attack recovery. "Reversed Tide": the sheathe comes first, then the draw cut.

If the katana is already sheathed when the move starts, the sheathe segment becomes a hand-to-hilt settle; confirm with the coordinator.

## Reference links

| Type | Link | Timestamp or frame | What to observe |
| Technique: sheathing | [Wikipedia — Iaido](https://en.wikipedia.org/wiki/Iaido) | noto | Replacing the sword in the saya: the left hand guides the saya, the blade slides in along its back |
| Draw cut | [UCSD Iaido Club — Basics: The Five Movements](https://ucsdiaidoclub.weebly.com/basics-the-five-movements.html) | Nukitsuke | Push, turn, step, draw; horizontal cut at shoulder height; saya-biki |
| Draw intent | [Iaido-Nord — Nukitsuke with concept](https://en.iaido-nord.de/nukitsuke-concept/) | whole page | Immediate first action |
| Footwork | [Wikipedia — Kendo](https://en.wikipedia.org/wiki/Kendo) | fumikomi-ashi | Step and stamp with the cut, supporting the 1.5 m step |
| Animation principles | [Wikipedia — Twelve basic principles of animation](https://en.wikipedia.org/wiki/Twelve_basic_principles_of_animation) | anticipation, timing | Sheathing is the anticipation; the cut is the fastest part |

## Key poses and timing at 30 fps

| # | Pose | Frame range | Key frame | Time (s) | Spacing, easing, or hold | Silhouette and action | Key-pose image |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Start, blade drawn in ready | 1 | 1 | 0.000 | | Right hand holds the drawn katana | pending |
| 2 | Blade to scabbard mouth | 1–4 | 3 | 0.067 | | Left hand turns the saya mouth up, blade tip finds it | pending |
| 3 | Sheathed | 4–7 | 7 | 0.200 | settle | Blade fully sheathed, right hand stays on the hilt, body lowered slightly | pending |
| 4 | Draw begins | 7–8 | 8 | 0.233 | accelerating | Right hand pushes the hilt forward, left pulls the saya back, right foot steps | pending |
| 5 | Horizontal cut | 8–10 | 9 | 0.267 | fastest | Blade sweeps horizontally across the front at chest/shoulder height | pending |
| 6 | Cut end / follow-through | 10 | 10 | 0.300 | | Blade finishes across the body, hips rotated | pending |
| 7 | Recovery | 10–20 | 20 | 0.633 | ease in | Return to ready with the blade drawn | pending |

Sheathe 0–0.20 s = frames 1–7. Draw cut 0.20–0.30 s = frames 7–10. Recovery 0.30–0.65 s = frames 10–20.

## Contact frames and events

| Frame or range | Body part / object | Contact type | Gameplay event | Notes |
| --- | --- | --- | --- | --- |
| 7 | Blade / saya | sheathed | sheathe (switch to sheathed katana) | 0.20 s |
| 8 | Right hand | draw | draw (switch to drawn katana) | |
| 9 | Blade / targets | hit | hit (damage 20, posture 22) | inside active 0.20–0.30 s |
| 7–10 | Feet | step | none | 1.5 m forward step by code during active frames |
| 20 | — | end | none | |

## Weight shift and anatomy

During the sheathe the weight lowers slightly and the body turns toward the left hip so the right hand can guide the blade in. During the draw the right foot steps forward, hips rotate through the horizontal cut, and the left hand pulls the saya back. Keep the astral left hand on the scabbard throughout.

## Foot-saddle and hand-crescent arcs

| Limb | Frame range | Planned path | Turning points | Views |
| --- | --- | --- | --- | --- |
| Right hand / blade | 1–7 | Curves down and across to the left hip scabbard mouth | sheathed at 7 | front, top |
| Right hand / blade | 7–10 | Out of the saya, then a wide horizontal crescent across the front | contact 9 | top |
| Right foot | 7–10 | Steps forward with the draw | plant near 9 | side |

## Changes

| Date (ET) | Change | Approval |
| --- | --- | --- |
| Jan 1, 2027 | Reference document written. No key-pose images and no animation built yet. | |
