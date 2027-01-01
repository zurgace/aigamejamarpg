# Hero — Parry (raise guard)

- Clip ID / target filename: hero_parry / hero_parry.fbx
- Character: Hero (protagonist). Adult, faceless, eyes hidden by bangs. Katana on his **left hip**, drawn with his **right hand**; the astral left hand (#00F0FF) steadies the scabbard. Never mirror this clip.
- Status: v2 key-pose sheet made Jan 1, 2027 by posing the real hero rig in Blender (cloud image tool not used). Awaiting coordinator approval. **Do not build before sign-off.** The v1 sheet (draw / lift, blade up and forward) is superseded by v2.
- Source motion and license: Adapted from mock-up HeroRobot.fbx action Parry (commit 80ed908, project-made). The mock-up clip is 0.467 s: blade up by its frame 3, guard held to 12, then lowered to ready by 28. Only the raise belongs in this 0.20 s clip; the held guard is hero_guard.
- Total length: 0.20 s = 7 frames at 30 fps (6 intervals)
- Loop: no
- Root mode: inplace (the list sets root motion **n** for every clip; code moves the hero, including the forward step)
- Author and date: Jam 3D Character Modeler, Jan 1, 2027

**Conventions:** 30 fps. Frame 1 = 0 s; seconds = (frame − 1) / 30. The GDD deathblow text and the mock-up timing count 60 fps frames; those are converted here. Left and right are the hero's own sides. GDD values are from docs/GDD.md (repo2, claude-mode) §2.1, §4.1, §4.2, §4.3 and §4.7. Frame numbers below are proposed.

## Approval workflow

| Gate | Evidence | Approved by | Date and time (ET) | Notes |
| --- | --- | --- | --- | --- |
| Research reference complete | this document | | | Written Jan 1, 2027 |
| Key-pose images approved | keyposes/hero_parry_v2_contact_sheet.jpg (v2) | | | v2 posed on the real rig; needs coordinator sign-off |
| Final animation review | | | | Not built |

## Purpose and transition

Pressing Parry opens a parry window; the blade must be up in a guard within **0.20 s**. GDD §4.2: perfect parry **0 ≤ t ≤ 0.10 s**, normal parry **0.10 < t ≤ 0.20 s**, then holding becomes Guard. Clip list length 0.20 s. The list says "Raise guard within the 0.20 s parry window". The raise should reach the guard pose early enough that the blade is up during the perfect window, so the guard pose is reached by about **0.10 s (frame 4)** and held to the end of the clip, which blends into hero_guard if held. Parry covers a 140° frontal arc. The astral left hand rests on the scabbard in guard and parry poses (GDD §2.1).

## Reference links

| Type | Link | Timestamp or frame | What to observe |
| --- | --- | --- | --- |
| Parry mechanics | [Wikipedia — Parry (fencing)](https://en.wikipedia.org/wiki/Parry_(fencing)) | Execution | A parry deflects the incoming blade with the strong part of the blade near the guard, rather than meeting it flat |
| Draw | [UCSD Iaido Club — Basics: The Five Movements](https://ucsdiaidoclub.weebly.com/basics-the-five-movements.html) | Nukitsuke | If starting sheathed, the draw must be part of the raise |
| Animation principles | [Wikipedia — Twelve basic principles of animation](https://en.wikipedia.org/wiki/Twelve_basic_principles_of_animation) | timing, slow out | Fast out of the start, settle into guard without overshoot that drops the blade |
| Motion source | mock-up Parry | 60 fps frames 0–28 | "Blade up by frame 3"; GUARD pose: blade angled up and forward |

## Key poses and timing at 30 fps (v2 re-sheet)

v2 brief: combat idle; a clear angled block with the blade across the body at about 45 degrees, edge out, right hand on the grip; the left astral hand braced near the spine of the blade or held back, **not** gripping the blade; knees bent, weight forward; a short recoil after contact; optional recovery.

| # | Pose | Frame range | Key frame | Time (s) | Spacing, easing, or hold | Silhouette and action | Key-pose image |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Combat idle | 1 | 1 | 0.000 | | Sheathed, right hand near the hilt, cyan left hand at the left hip | v2 sheet, panel 1 |
| 2 | Angled block | 2–4 | 4 | 0.100 | fast out, settle | Knees bent, weight forward, torso leaning in. Right hand on the grip in front of the chest. Blade crosses the body at about 45 degrees, rising toward the hero's left, edge facing the attacker. Cyan left hand held back beside the left hip, open, not touching the blade | v2 sheet, panel 2 |
| 3 | Recoil after contact | 5 | 5 | 0.133 | short | Same block, pushed back: torso straightens slightly, weight shifts back, blade stays across the body. Left hand stays back | v2 sheet, panel 3 |
| 4 | Recovery (optional) | 6–7 | 7 | 0.200 | settle | Returns toward a ready guard, blade lowered but still drawn and angled up to the hero's left, knees still slightly bent; blends to hero_guard if held | v2 sheet, panel 4 |

The sheet shows each pose from the front and from a 3/4 view on the hero's right. Blade direction in the block pose measured on the rig: (0.17 forward, 0.71 toward the hero's left, 0.69 up), about 45 degrees.

## Contact frames and events

| Frame or range | Body part / object | Contact type | Gameplay event | Notes |
| --- | --- | --- | --- | --- |
| 1–2 | Right hand / hilt | draw | draw (if sheathed) | |
| 4 | Blade | guard pose reached | none | end of perfect window (0.10 s) |
| 1–7 | Blade | parry window | OnParryResolved is fired by code on contact | no animation event required |
| 7 | — | end | none | |

## Weight shift and anatomy

Slight drop of the hips and a small backward weight shift as the guard comes up, feet stay planted. Shoulders stay relaxed, elbows in front of the ribs, blade angled so the strong part faces the incoming attack. Head stays facing the attacker.

## Foot-saddle and hand-crescent arcs

| Limb | Frame range | Planned path | Turning points | Views |
| --- | --- | --- | --- | --- |
| Right hand / blade | 1–4 | From the hip, up and forward in a short crescent to the guard | guard at 4 | side, front |
| Left hand | 1–7 | Stays held back beside the left hip; never grips the blade (v2) | — | front |
| Feet | 1–7 | Planted | — | — |

## Changes

| Date (ET) | Change | Approval |
| --- | --- | --- |
| Jan 1, 2027 | Reference document written. No key-pose images and no animation built yet. | |
| Jan 1, 2027 | v2 re-sheet: angled 45 degree block across the body, left astral hand held back, knees bent and weight forward, recoil frame, optional recovery. Posed on the real rig in Blender. Parry not built. | pending coordinator approval |
