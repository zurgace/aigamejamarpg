# Hero — Self-catch

**Status:** Research reference complete (Jan 1, 2027). Coordinator approved the hero key poses; the clip was built from this document on Jan 1, 2027. Written left/right assignments override the generated key-pose images where those images disagreed.

**Conventions:** 30 fps. Frame 1 = 0 s; seconds = (frame − 1) / 30. Left and right are the character's own. GDD values come from docs/GDD.md §2.1, §5 and §5.1 at claude-mode commit 9490059; all animation frame numbers below are proposed. BVH source frames are counted from 1.

**Hero continuity:** Adult, faceless, eyes hidden by bangs; taupe-grey zip jacket with dark shoulder panels, dark grey-brown trousers and boots. The translucent cyan astral hand (#00F0FF) is his **left** hand and ends at the wrist cuff. The katana stays sheathed diagonally on his **left hip**. If a reverse-side version is needed, adapt the corresponding poses without mirroring the sword or astral hand. Export alongside the motion-path plots and check sword and hand clearance.

**Target:** Hero_SelfCatch.fbx. Author as two connected parts: airborne catch, frames **1–16**, and landing, frames **17–31**. Split into separate Unity clips or states so a variable-length descent can hold between them. If split, renumber the landing clip from 1.

## Design and source

One self-catch per airtime. During a cliff dive, Jump triggers it from **0.10 s after the dive starts until 0.2 m above the ground**. It stops downward speed, moves the hero **3 m forward over 0.30 s**, then limits descent to **6 m/s** until landing. The next landing causes **no fall damage**. It gives **no combat i-frames**, creates no floor over a void, and does not require double jump.

Normal falls of at least 6 m also allow self-catch once unlocked, if double jump is already used and the hero is descending within **5.0–0.2 m** above solid ground.

**Source:** Ajian `BVH/jump/ShortLeft.bvh` (60 fps). Its jump peaks around source frame 109, reaches a low landing around 120–130, and stands by about 141. Use approximately 109–145.

**Planned edits:** Start from the cliff-dive pose. Replace the source jump's descent with an airborne brake: the left astral hand reaches forward and sweeps downward as if catching an invisible anchor. Rotate the torso upright, spread the arms, then bring the feet under the hips. Use the source landing for a three-point-looking absorption, but keep the left hand optional on the ground or just above it. Avoid a full roll so the player regains movement quickly.

## Key poses

| Frame | Pose |
| --- | --- |
| 1 | Enter from dive; body pitched forward, left hand ahead. |
| 3 | Catch: left astral palm opens and the arm pulls down; chest lifts. |
| 6 | Torso rotates upright; right arm opens outward; knees draw forward. |
| 10 | End of 0.30 s forward glide; body mostly upright, legs extend toward ground. |
| 14 | Feet lower beneath hips; knees and ankles ready to land. |
| 16 | Hold pose for any additional descent. |
| 17 | Feet touch down on the balls of the feet. |
| 20 | Deepest absorption; hips drop, left hand sweeps low beside the left knee. |
| 24 | Hips begin rising; right arm balances. |
| 31 | Return to idle or run. |

## Contacts

- Frames **1–16**: airborne. The astral "catch" is a visual effect, not contact with a physical object.
- Left and right feet: **17–31**, with the left foot arriving at 17 and right foot at 17–18.
- Left hand: optional brush near the floor at **20–22**, kept outside the scabbard. Right hand does not need to touch the floor.
- Very late catches, triggered near 0.2 m, may overlap the controller's remaining motion with landing. Transition to the landing on actual ground contact.

## Weight, anatomy, anticipation and recovery

Start with the center of mass moving steeply downward. At the catch, its path bends sharply into a near-horizontal 3 m forward movement over 0.30 s, then curves down into a controlled descent. The torso pitches backward around the hips as the legs swing forward, conserving a readable sense of momentum. On landing, load transfers through the ball of each foot, ankles, knees and hips. Keep knees tracking over the toes and feet about shoulder-width apart. The pelvis drops and then rises smoothly; arms counterbalance with slight overlap.

**Anticipation:** frames 1–2, only a tiny gathering of the shoulders before the catch, because the player input must respond immediately.
**Recovery:** frames 21–31. Blend to running after frame 24 if the player gives movement input; otherwise finish in idle.

## Limb arcs

- **Feet:** from the trailing dive, feet curl under the hips, swing forward outside the body, and drop beneath it. This creates a saddle-shaped path in side and front views. Keep feet planted after touchdown.
- **Hands:** the left cyan hand starts ahead, sweeps outward and downward in a wide crescent, leaving a short constellation trail, then curves back upward and forward. It sweeps down again toward the floor during landing and returns to the side. The right hand makes a smaller opposing crescent. Keep the left hand clear of the katana on the left hip.

## Gameplay

Use **vertical-only**; disable Unity root motion. The controller performs the 3 m displacement and applies speed limits when the player presses Jump.
- Proposed events: `catch=3` for the astral flash, threads and audio.
- `land=17` is a reference marker only; fire the actual landing sound from ground collision because descent time varies.
- No hit event and no invulnerability event.
- Controller handles the once-per-airtime limit and clears fall damage.

## References

- Footage: [American Parkour — Landing](https://www.youtube.com/watch?v=YemqT4KehWU); [Red Bull — Slow Motion Cliff Diving](https://www.youtube.com/watch?v=WDilzmazkEE).
- Tutorials: [How to Precision Land — Parkour360](https://www.youtube.com/watch?v=CD_W8BYNs2k); [London Parkour — Drop roll](https://londonparkour.com/tutorials/drop-roll/).
- Body control in air: [USPA neutral body position](https://www.uspa.org/uspa-news/foundations-of-flight-neutral-body-position).
- Animation: [CG Cookie parkour animation](https://cgcookie.com/courses/parkour-character-animation-in-blender).
- Arc rule: [Natural_cret motion reference](https://x.com/Natural_cret/status/2138929472229228598). The saddle and crescent descriptions here are the planned interpretation of that rule.

## Key poses for approval images

1. Frame 1 — entering from the forward dive.
2. Frame 3 — left astral hand pulls downward to catch.
3. Frame 10 — upright forward glide.
4. Frame 20 — absorbed landing crouch.
5. Frame 31 — recovered standing pose.

Images: `key-pose images (kept locally, not in the repo) hero_self_catch/` and contact sheet `key-pose images (kept locally, not in the repo) hero_self_catch_contact_sheet.jpg`. Generated with the cloud image tool using the protagonist's preview renders.

Image review: The generated poses convey the sequence; use the written contact plan for exact foot and hand placement.

Approval: coordinator approved the hero key poses before this build.
