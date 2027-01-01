# P0 batch 1 — stock clips, and the Unity Humanoid import check

Built Jan 1, 2027 (ET) on the cloud box with Blender 4.3.2. Nothing committed. No Tripo or Meshy credits used.

## Batch 1 clips (hero rig, protagonist/protagonist_rigged.fbx)

| Clip | Source | Frames @30 fps | Length | Loop | Events (sidecar) |
| --- | --- | ---: | ---: | --- | --- |
| hero_idle_combat | mock-up Stand | 91 | 3.000 s | yes | none |
| hero_walk | mock-up Jog (stand-in named by the clip list) | 22 | 0.700 s | yes | footstep 1 L, 12 R |
| hero_run | mock-up Sprint | 16 | 0.500 s | yes | footstep 1 L, 9 R |
| hero_jump | Quaternius CC0 Jump_Start_Rig, source frames 2–10, retimed | 12 | 0.367 s | no | takeoff 4, apex 12 |
| hero_fall | Quaternius CC0 Jump_Loop_Rig, retimed 2.5 s to 1.0 s | 31 | 1.000 s | yes | none |
| hero_land | Quaternius CC0 Jump_Land_Rig, source frames 0–24, retimed | 7 | 0.200 s | no | land 2 |
| hero_dash_f | mock-up Dash_F, retimed 0.433 s to 0.267 s | 9 | 0.267 s | no | dash_move_end 6 |
| hero_dash_b | mock-up Dash_B, retimed | 9 | 0.267 s | no | dash_move_end 6 |
| hero_dash_l | mock-up Dash_L, retimed | 9 | 0.267 s | no | dash_move_end 6 |
| hero_dash_r | mock-up Dash_R, retimed | 9 | 0.267 s | no | dash_move_end 6 |

All clips: root mode inplace, 67-bone Unity-style rig, skinned meshes included, katana on the left hip, no mirroring.
Each clip has .fbx, .events.json, .preview.png (contact sheet), .motion.csv and .motion.png.
Overviews: batch1_overview_sheet.jpg, batch1_motion_paths_overview.jpg. Validation: validation.json.

Mock-up source: hero-animation-mockup/fbx/HeroRobot.fbx at repo commit 80ed908 (sha256 efb4e721...), copied to p0/sources/. It is project-made placeholder animation. An older local checkout only has the LFS pointer for the older 9729f1a version.

## Blender-side validation

All 10 pass: 67 bones matching mapping.json (including Neck_Twist_A), 30 fps, 0 NaN/Inf keys, frame range starts at 1, loop seams identical (0 m, 0 deg) on idle, walk, run and fall, Hips horizontal drift 0 m, sidecar frame ranges match.

## Unity Humanoid import check

Unity cannot run on the box: the editor is not installed now, and docs/unity-setup.md records that a headless launch of 6000.7.1f1 failed with "No valid Unity Editor license found" and that the box has no GPU. So the import check has not been run in Unity.

For the build lead, on a licensed machine:

1. Copy the batch FBXs and their .events.json files to Assets/_Game/Characters/Protagonist/Animations/.
2. After QA review and a successful compile, copy P0AnimationImportCheck.cs (and ApplyAnimationEvents.cs if sidecar events should go through the existing tool) from editor-scripts-for-qa-review/ into Assets/Editor/. Nothing uncompiled goes into Assets/.
3. Run Tools > P0 Apply Import Settings (modifies and reimports) or Tools > P0 Import Check (read-only), or in batch mode:
   Unity -batchmode -quit -projectPath <project> -executeMethod P0AnimationImportCheck.ApplyBatch   (or P0AnimationImportCheck.CheckBatch for the read-only check)
4. P0 Apply Import Settings sets each FBX to Humanoid, copies the avatar from Assets/_Game/Characters/Protagonist/protagonist_rigged.fbx, renames the clip to the file name, sets Loop Time for idle, walk, run and fall, bakes root rotation/height/XZ in place, keeps mirror off, and writes sidecar events.
5. Read p0_import_report.txt in the project root. Then open each clip on the hero avatar and check: katana on the LEFT hip, cyan left hand, feet on the floor, facing direction matches the hero model, loop seams.

Known point: Blender names the exported take "Armature|Scene" (same as the existing hero idle import, whose meta uses takeName Armature|Scene). The script renames the clip to the file name.

The script has not been compiled, because the box has no Unity editor or C# compiler with Unity assemblies.

# P0 animation batch 2: remaining hero stock clips from free sources

**All four clips in this batch are PLACEHOLDERS.** Each `.events.json` sidecar carries `"placeholder": true` and a `note`.

Built Jan 1, 2027 on the box with Blender 4.3.2 headless. Target rig: protagonist_rigged.fbx (67 bones, Humanoid-compatible names). 30 fps, frames start at 1, seconds = (frame - 1) / 30. Root motion: none.

| Clip | Source | Frames | Length | Loop | Notes |
|---|---|---|---|---|---|
| hero_mantle | Ajian LadderWalk.bvh frames 297-365, root vertical-only | 11 | 0.333 s | no | Partial placeholder: ladder top-out, not a ledge mantle. Target 0.35 s. |
| hero_strafe_l | Ajian side.bvh frames 1-73, reversed then forward | 31 | 1.000 s | yes | Partial placeholder: side step out to the hero's left and back, in place. Not mirrored. |
| hero_strafe_r | Ajian side.bvh frames 1-73, forward then reversed | 31 | 1.000 s | yes | Partial placeholder: side step out to the hero's right and back, in place. |
| hero_respawn | hero_land retimed | 10 | 0.300 s | no | Placeholder. |

Skipped: hero_ledge_hang and hero_strafe_b (Mixamo only, sign-in pending). Girl clips skipped (Lian's final rig is not ready).

Each clip has .fbx, .events.json, .preview.png, .motion.csv and .motion.png. validation.json is the Blender-side check: all 4 pass (67 bones, 30 fps, 0 NaN, start frame 1, loop seams 0 m / 0 deg, hips horizontal drift 0).

Unity import has not been run (no licensed editor on the box). Use the batch 1 editor script, Tools > P0 Import Check.


Committed as placeholder clips. Previews and motion plots were left out.

# Glaive RightHand socket

The shared girl clips keep the glaive weighted to `Right_Hand`. In Unity, attach the separate glaive as a child of the Humanoid `RightHand` bone. The grip sits 0.623 m from the butt, halfway along the 1.246 m shaft, centered in the palm.

# Glaive_Salute weapon bone

`lian_intro_salute` and `girl_shared_intro_salute` carry an extra bone at `Armature/Hips/Spine/Chest/UpperChest/Right_Shoulder/Right_UpperArm/Right_LowerArm/Right_Hand/Glaive_Salute`. Its rest transform matches `Right_Hand`. The embedded glaive is weighted to `Glaive_Salute`; the 67 body bones and Humanoid mapping stay the same.

The target character needs that child transform under `Right_Hand`. On those two clips, the clip transform mask has to keep the `Glaive_Salute` curves. Outside the salute, reset `Glaive_Salute` to its rest transform. Iris's feet dip up to 0.4 cm on the shared salute, so foot IK should handle that.
