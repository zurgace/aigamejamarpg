# Hero — Wall run

**Status:** Research reference complete (Jan 1, 2027). Coordinator approved the hero key poses; the clip was built from this document on Jan 1, 2027. Written left/right assignments override the generated key-pose images where those images disagreed.

**Conventions:** 30 fps. Frame 1 = 0 s; seconds = (frame − 1) / 30. Left and right are the character's own. GDD values come from docs/GDD.md §2.1, §5 and §5.1 at claude-mode commit 9490059; all animation frame numbers below are proposed. BVH source frames are counted from 1.

**Hero continuity:** Adult, faceless, eyes hidden by bangs; taupe-grey zip jacket with dark shoulder panels, dark grey-brown trousers and boots. The translucent cyan astral hand (#00F0FF) is his **left** hand and ends at the wrist cuff. The katana stays sheathed diagonally on his **left hip**. If a reverse-side version is needed, adapt the corresponding poses without mirroring the sword or astral hand. Export alongside the motion-path plots and check sword and hand clearance.

**Target:** Hero_WallRun.fbx. Loop: frames 1–21; frame 21 repeats frame 1, giving 20 intervals (0.667 s). Default wall is on the hero's right.

## Design and source

Unlocked by defeating sector 2's boss. Only marked walls work. Speed is **8.5 m/s**, maximum **1.6 s / 13.6 m**, with slight downward drift. Starting a wall run restores the air dash but not the double jump. Jump during the wall run performs a wall jump.

**Source:** Ajian `BVH/move/naturalRun.bvh` (60 fps), approximately source frames 59–101, one left contact to the next (about 0.70 s). The same cycle repeats to frame 143. `BVH/wallWalk/HighWall14.bvh` (90 fps) is a secondary reference for travelling beside a wall; it is a slow walk, so it is less suitable as the primary motion. These are adaptations: Ajian has no exact game-style wall run.

**Planned edits:** Retime this single stride cycle to 0.667 s. Roll the whole body about 30–35° so the feet angle toward the wall. Redirect forefeet onto the wall plane, bend the wall-side knee more on contact, and turn the chest slightly away so the third-person camera can read the torso. Increase arm sweep, keep the right hand near the wall without pinning it, and remove linear travel for an in-place loop. Match poses and velocities at the loop seam.

## Key poses

| Frame | Pose |
| --- | --- |
| 1 | Left foot reaches the wall slightly ahead of the hips; right arm forward, left arm back. |
| 4 | Left knee and ankle compress; hips at their lowest. |
| 7 | Left leg pushes down and back off the wall; right knee drives forward. |
| 10 | Brief flight; right foot curls forward. |
| 11 | Right foot reaches the wall; left arm forward, right arm back. |
| 14 | Right knee compresses; shoulders counter-rotate. |
| 17 | Right leg extends; left knee drives forward. |
| 20 | Brief flight; left foot prepares to plant. |
| 21 | Repeat of frame 1. |

## Contacts

- Left forefoot on wall: **1–8**; contacts again at 21. Right forefoot on wall: **11–18**.
- Airborne: **9–10** and **19–20**. Hands should only brush the wall at most; no required hand contact.
- Lock planted feet to the wall in world space during contact. In the in-place clip they travel backward relative to the body.

## Weight, anatomy, anticipation and recovery

The center of mass travels parallel to the wall and drifts slightly down. Relative to the controller, the pelvis dips 3–5 cm just after each plant and rises during flight, with only a small sideways shift toward and away from the wall. Real horizontal wall runs approach at a shallow angle and use momentum for only a few steps; the long cycle here is a game exaggeration. Keep knees aligned with the toes, absorb through ankle, knee and hip, and counter-rotate shoulders against the pelvis. The head stays relatively level and looks along the route.

**Anticipation:** no separate delay that would reduce responsiveness. Blend from the airborne pose over 3–4 frames as the first foot reaches the wall; the controller handles the initial move toward it.
**Recovery:** on expiry or leaving the wall, blend to falling over 4–5 frames and let the torso return upright. Jump interrupts immediately into wall jump.

## Limb arcs

- **Feet:** during swing, each heel lifts back and up, the knee brings the foot outward away from the wall, and the foot curves forward before dipping and hooking inward onto the wall. The combined side and top views form a saddle-shaped path. Contact itself remains fixed.
- **Hands:** bent elbows swing opposite the legs. Each hand rises forward to about chest height and curves back down past the hip, tracing a crescent. Keep the left cyan hand outside the scabbard.

## Gameplay

Use **inplace** (or vertical-only): the CharacterController owns movement; apply Unity root motion off. No damage events. Proposed events: `wall_step=1` and `wall_step=11` with left/right string parameters for footsteps. The GDD's ability-acquisition notification is an acquisition event, not an animation event. Controller restores air dash on wall-run entry.

## References

- Footage: [Parkour Tutorial: How To Horizontal Wall Run](https://www.youtube.com/watch?v=29DoOFfIXnk); [Wall Run (horizontal) PARKOUR](https://www.youtube.com/watch?v=cj0eebktogs).
- Technique: [TIC TAC / Horizontal Wall Run tutorial](https://www.youtube.com/watch?v=x5-HzZXi470); [Wall run basics](https://learnmoreparkour.com/how-to-parkour-wall-run.html).
- Animation: [CG Cookie parkour animation](https://cgcookie.com/courses/parkour-character-animation-in-blender); [Blender run cycle with Wayne Dixon](https://cgcookie.com/courses/make-your-blender-character-run-how-to-animate-a-run-cycle).
- Arc rule: [Natural_cret motion reference](https://x.com/Natural_cret/status/2138929472229228598). The saddle and crescent descriptions here are the planned interpretation of that rule.

## Key poses for approval images

1. Frame 1 — left foot plants on the right-hand wall, body leaning away from the wall.
2. Frame 7 — left leg pushes off while the right knee drives forward.
3. Frame 11 — opposite stride, right foot planted.
4. Frame 20 — flight, left leg recovering into the next plant.

Images: `key-pose images (kept locally, not in the repo) hero_wall_run/` and contact sheet `key-pose images (kept locally, not in the repo) hero_wall_run_contact_sheet.jpg`. Generated with the cloud image tool using the protagonist's preview renders.

Image review: Frame 7 appears to put the cyan hand on the character's right side. Several frames show ambiguous wall contact, and frame 11 reads like a low run. Use the written left/right assignments when building.

Approval: coordinator approved the hero key poses before this build.
