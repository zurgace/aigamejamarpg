# Hero parkour Blender validation (2027-01-01)

Unity is not installed on the box, so the Humanoid import was not executed. Use Assets/Editor/ValidateHeroHumanoid.cs in the staging folder.

Reimported FBX action ranges, 30 fps:

| Clip | Frames | Root | Events |
| --- | --- | --- | --- |
| Hero_WallRun | 21, loop seam 0 deg | inplace | wall_step 1 left, wall_step 11 right |
| Hero_WallJump | 25 | vertical-only, with an authored sideways lean of up to 0.12 m | wall_step 2 right, release 4 |
| Hero_CliffDive | 13 | vertical-only | tuck 4, release 10 |
| Hero_CliffDive_Loop | 17, loop | vertical-only | none |
| Hero_SelfCatch | 31 | vertical-only | catch 3, land 17 |

All five: 67 bones, none missing or extra versus protagonist_rigged.fbx; no NaNs; cyan left hand stays on the left (minimum left offset 0.10 m); katana mesh is weighted only to Hips and its mean stays on the left hip. Minimum katana-to-leg clearance: wall run 0.062 m, wall jump 0.013 m, dive 0.019 m, dive loop 0.077 m, self-catch 0.037 m.

Wall run planted soles sit 0.014 to 0.027 m off the wall plane, with no penetration. Wall jump right sole is within 0.003 to 0.020 m of the wall on frames 1 to 4.

Self-catch feet after frame 17: maximum horizontal step 0.0007 m.
