# shared girl rig — girl_shared_deathblow_victim

- Clip ID / target filename: girl_shared_deathblow_victim.fbx
- Character: shared girl rig. Lian is the reference body; shared clips must also play on Iris.
- Status: key poses awaiting approval. Not built.
- Source motion and license: custom, keyed on the Lian rig. Key-pose images posed on the real Lian rig in Blender.
- Total length: 0.90 s, 28 frames at 30 fps (first frame = 1)
- Loop: no
- Root mode: inplace
- Author and date: Jam 3D Character Modeler, Jan 1, 2027 (ET)

## Approval workflow

1. Research reference: this document.
2. Key-pose images: `review/girls_p0_keyposes_approval_sheet.jpg` in this handoff (combined sheet for all custom girl clips in this P0 slice).
3. Coordinator approval is required before building.
4. After approval, build and compare against the approved poses.

| Gate | Evidence | Approved by | Date and time (ET) | Notes |
| --- | --- | --- | --- | --- |
| Research reference complete | this file | | | |
| Key-pose images approved | combined sheet | | | awaiting |
| Final animation review | | | | not built |

## Purpose and transition

Paired with hero_deathblow. She is struck on the hero impact frame, recoils, and sinks to a kneel.

Weapon: Lian's glaive is held in her right hand, with the left hand supporting on the shaft for two-handed poses. The glaive mesh in Lian_Outfit.fbx is weighted to Hips and sits on her back; in Unity it is a RightHand socket attachment, so the clip animates the hands and the socket carries the glaive. Colours stay as the concept. Clearly adult and streamable.

## Key poses and timing at 30 fps

seconds = (frame - 1) / 30.

| # | Pose | Key frame | Time (s) | Key-pose image |
| --- | --- | --- | --- | --- |
| 1 | guard | 1 | 0.000 | keyposes/girls_p0/ |
| 2 | impact | 13 | 0.400 | keyposes/girls_p0/ |
| 3 | sink | 20 | 0.633 | keyposes/girls_p0/ |
| 4 | kneel | 28 | 0.900 | keyposes/girls_p0/ |

## Contact frames and events

| Item | Value |
| --- | --- |
| Events | OnDeathblowImpact at frame 13 |
| Feet | Planted feet stay planted; steps follow the weight shift. Inplace root. |

## Weight shift and arcs

Weight shifts toward the lead foot on attacks and back on recoils. Feet should trace saddle-shaped arcs on steps and the hands crescent arcs through swings; check with motion_paths.py after the clip is built.

## Reference links

| Type | Link | What to observe |
| --- | --- | --- |
| Design | docs/design/boss1-duelist-spec.md attack table | telegraph colour, startup, active and recovery |
| Clip list | docs/design/animation-clip-list.md | length, loop, sharing |
