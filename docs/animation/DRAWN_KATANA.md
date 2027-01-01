# Drawn katana in the hero combat clips (batch 3)

## Problem
On `protagonist_rigged.fbx` the katana is one mesh, `Katana`, weighted 100% to `Hips`. It is the sheathed sword: hilt plus scabbard. There is no separate drawn blade, so a drawn attack cannot be shown with the original mesh.

## Approach (same idea as the project mock-up)
The mock-up rig `HeroRobot` (commit 80ed908, project-made) uses two weapon bones, `Katana_Hand` (child of RightHand) and `Katana_Hip` (child of Hips), and separate meshes `Katana_Drawn`, `Katana_Sheathed` and `Scabbard`. It hides a mesh by scaling its bone to 0.001. The combat clips follow that.

Changes made to the rig inside each combat FBX:

| Item | Parent | What it is |
| --- | --- | --- |
| bone `Katana_Hip` | `Hips` | Holds the sheathed hilt. |
| bone `Katana_Hand` | `Right_Hand` | Holds the drawn sword in the right hand. |
| mesh `Katana_Saya` | skinned to `Hips` | The scabbard, split from the original `Katana` mesh. Always visible, stays on the left hip. |
| mesh `Katana_Hilt` | skinned to `Katana_Hip` | The sheathed hilt, split from the original `Katana` mesh. Visible while sheathed. |
| mesh `Katana_Drawn` | skinned to `Katana_Hand` | Copy of the hilt plus a generated steel blade (blade colour sampled from the hero texture). Visible while drawn. |

The rig goes from 67 to 69 bones. The two new bones are not Humanoid bones. Visibility is animated with bone scale, constant interpolation: hidden = 0.001, visible = 1. The exported FBX files keep the scale curves on `Katana_Hip` and `Katana_Hand` (checked in Blender).

Sheathing and drawing: while the blade slides, `Katana_Drawn` is placed on the scabbard axis and moved out along it, so the tip reaches the scabbard mouth and then seats. Scabbard length is about 0.71 m.

## What Unity needs
1. The hero prefab used in game must have these two bones and the three katana meshes. The current `protagonist_rigged.fbx` has neither. Options: replace the hero model with the rig from one of these combat FBX files (same body, same textures, katana split), or add the bones and split meshes to the hero model in the same way.
2. Import the combat clips as Humanoid with the hero avatar. Humanoid clips can drop curves on bones that are not mapped to the Humanoid skeleton. Check in the Animation window that the `Katana_Hand` and `Katana_Hip` scale curves survived. If they did, nothing else is needed.
3. If Unity drops them, drive visibility from the sidecar events instead: on `draw`, show `Katana_Drawn` and hide `Katana_Hilt`; on `sheathe`, do the reverse. During the slide frames the drawn blade is partly out, so the event fallback is a coarser look. Another option is to keep the extra curves by importing those clips with a mask or as Generic for the weapon bones.
4. The `draw` and `sheathe` events are in the sidecars with normalizedTime, as for the other clips.

Unity import has not been run (no licensed Unity on the box), so points 2 and 3 are unverified.
