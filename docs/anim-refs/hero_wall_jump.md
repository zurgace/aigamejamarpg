# Hero — Wall jump

**Status:** Research reference complete (Jan 1, 2027). Coordinator approved the hero key poses; the clip was built from this document on Jan 1, 2027. Written left/right assignments override the generated key-pose images where those images disagreed.

**Conventions:** 30 fps. Frame 1 = 0 s; seconds = (frame − 1) / 30. Left and right are the character's own. GDD values come from docs/GDD.md §2.1, §5 and §5.1 at claude-mode commit 9490059; all animation frame numbers below are proposed. BVH source frames are counted from 1.

**Hero continuity:** Adult, faceless, eyes hidden by bangs; taupe-grey zip jacket with dark shoulder panels, dark grey-brown trousers and boots. The translucent cyan astral hand (#00F0FF) is his **left** hand and ends at the wrist cuff. The katana stays sheathed diagonally on his **left hip**. If a reverse-side version is needed, adapt the corresponding poses without mirroring the sword or astral hand. Export alongside the motion-path plots and check sword and hand clearance.

**Target:** Hero_WallJump.fbx. One shot, frames 1–25 (0.80 s). Default wall is on the hero's right.

## Design and source

Unlocked with wall run. Launch **6 m/s away from the wall**, with **2.2 m** jump height and **0.38 s** to apex. Without along-wall input the launch angle is **62.6° above horizontal**; with along-wall input add **8.0 m/s** tangent speed. Up to three wall runs per airtime. Wall jump does not consume or require double jump and does not itself restore air dash.

**Source:** Ajian `BVH/jump/Spring.bvh` (60 fps). Source hips are lowest around frame 55, both toes leave the ground around 68, hips peak at 78, and feet land around 88. This is a short running/spring jump; use its push-off and airborne section and reshape it for a wall.

**Planned edits:** Use source frames about 55–87. Change the two-foot floor push into a single right-foot wall plant. Rotate the pelvis and chest away from the wall during flight, leaving the launch to the controller. Remove the source landing. Keep the pose readable from behind and avoid a full flip, which would obscure the direction of travel.

## Key poses

| Frame | Pose |
| --- | --- |
| 1 | Enter from wall run; right foot reaches toward the wall. |
| 3 | Right forefoot planted; right hip, knee and ankle compressed; chest turned slightly toward the wall. |
| 4 | Right leg extends through hip, knee and ankle; left knee drives away; right hand pushes through the air. |
| 8 | Airborne rise; right leg withdraws and left knee lifts; arms spread for balance. |
| 15 | Apex; compact asymmetric pose, torso facing the new travel direction. |
| 20 | Descent; legs begin to separate and arms lower. |
| 25 | Falling exit; knees soft, ready for landing or another wall. |

## Contacts

- Right forefoot touches wall: **2–4**; last contact and push-off at **4**.
- Left foot: airborne throughout. Hands: optional light brush by the right hand at frames 2–3; not required.
- No ground contact in this clip. Landing is a separate controller transition.

## Weight, anatomy, anticipation and recovery

The center of mass briefly closes toward the wall into the bent supporting leg. On push-off it redirects along a parabolic arc away from the wall and upward, reaching the apex 0.38 s later, then falls. Like a parkour tic-tac, the planted forefoot transfers force through a knee aligned over the foot. Extend hip, knee and ankle in sequence. Keep the pelvis leading the turn, with shoulders and head following by a frame or two.

**Anticipation:** frames 1–3, a very short compression so the jump remains responsive.
**Recovery:** frames 16–25 open gradually into falling; hold the last pose or blend to falling until the controller lands. Allow interruption into another wall run at any airborne frame when the controller accepts it.

## Limb arcs

- **Feet:** the right foot lifts off the wall, bends backward, then swings outward and forward beneath the body. The left knee drives forward while its foot hangs back, then the lower leg unfolds. Each recovery foot follows a saddle-shaped path, curving in both the side and front views rather than travelling straight between poses.
- **Hands:** at compression the hands gather near the ribs. On release, the left cyan hand sweeps forward and upward across the front, while the right hand sweeps out away from the wall. Both return downward in broad crescents after the apex.

## Gameplay

Use **inplace** or, preferably, **vertical-only**, and disable Unity root motion; the controller applies the 6 m/s launch and jump physics. If the 3-frame anticipation would delay input, launch immediately on input and start the visual clip at frame 4, or let the controller launch while the clip blends.

Proposed events: `wall_step=2` (right), `release=4` (wall leave / footstep and small dust effect; the standard controller should still launch on player input). No hit event. Jump priority: during a wall run, Jump always performs wall jump.

## References

- Footage: [American Parkour — Tic Tac to Cat](https://www.youtube.com/watch?v=RxHIqJbEXw0).
- Tutorials: [TIC TAC — Parkour Tutorial](https://www.youtube.com/watch?v=3S9LFHETtL0); [Tic Tac 270 to Cat](https://www.youtube.com/watch?v=H-IZ3kR6u5Y), including kicking off a wall at 01:06.
- Landing and jump technique: [Learn Parkour — Precision jump](https://www.youtube.com/watch?v=V_h3M_PMu1I).
- Animation: [CG Cookie parkour animation](https://cgcookie.com/courses/parkour-character-animation-in-blender).
- Arc rule: [Natural_cret motion reference](https://x.com/Natural_cret/status/2138929472229228598). The saddle and crescent descriptions here are the planned interpretation of that rule.

## Key poses for approval images

1. Frame 3 — compressed right foot on the wall.
2. Frame 4 — explosive push-off away from the wall.
3. Frame 8 — rising, leading knee tucked.
4. Frame 15 — apex with arms spread.
5. Frame 25 — descending exit pose.

Images: `key-pose images (kept locally, not in the repo) hero_wall_jump/` and contact sheet `key-pose images (kept locally, not in the repo) hero_wall_jump_contact_sheet.jpg`. Generated with the cloud image tool using the protagonist's preview renders.

Image review: In frame 4, the generated image has the right hand forward and cyan left hand back, opposite the arm description above. Follow the written arm plan for the final animation. Frame 8's trailing foot is still close to the wall.

Approval: coordinator approved the hero key poses before this build.
