# Lian — lian_glaive_combo_3

- Clip ID / target filename: lian_glaive_combo_3.fbx
- Character: Lian. Lian is the reference body; shared clips must also play on Iris.
- Status: key poses awaiting approval. Not built.
- Source motion and license: custom, keyed on the Lian rig. Key-pose images posed on the real Lian rig in Blender.
- Total length: 1.73 s, 53 frames at 30 fps (first frame = 1)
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

White delayed cut. Lowers into a hold with the blade cocked back, holds, then a sharp cut, then recovery.

Weapon: Lian's glaive is held in her right hand, with the left hand supporting on the shaft for two-handed poses. The glaive mesh in Lian_Outfit.fbx is weighted to Hips and sits on her back; in Unity it is a RightHand socket attachment, so the clip animates the hands and the socket carries the glaive. Colours stay as the concept. Clearly adult and streamable.

## Key poses and timing at 30 fps

seconds = (frame - 1) / 30.

| # | Pose | Key frame | Time (s) | Key-pose image |
| --- | --- | --- | --- | --- |
| 1 | from combo 2 | 1 | 0.000 | keyposes/girls_p0/ |
| 2 | cocked hold | 10 | 0.300 | keyposes/girls_p0/ |
| 3 | still held | 24 | 0.767 | keyposes/girls_p0/ |
| 4 | cut | 28 | 0.900 | keyposes/girls_p0/ |
| 5 | guard | 53 | 1.733 | keyposes/girls_p0/ |

## Contact frames and events

| Item | Value |
| --- | --- |
| Events | none |
| Feet | Planted feet stay planted; steps follow the weight shift. Inplace root. |

## Weight shift and arcs

Weight shifts toward the lead foot on attacks and back on recoils. Feet should trace saddle-shaped arcs on steps and the hands crescent arcs through swings; check with motion_paths.py after the clip is built.

## Reference links

| Type | Link | What to observe |
| --- | --- | --- |
| Design | docs/design/boss1-duelist-spec.md attack table | telegraph colour, startup, active and recovery |
| Clip list | docs/design/animation-clip-list.md | length, loop, sharing |
