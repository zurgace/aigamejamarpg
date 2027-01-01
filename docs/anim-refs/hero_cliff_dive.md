# Hero — Cliff dive

**Status:** Research reference complete (Jan 1, 2027). Coordinator approved the hero key poses; the clip was built from this document on Jan 1, 2027. Written left/right assignments override the generated key-pose images where those images disagreed.

**Conventions:** 30 fps. Frame 1 = 0 s; seconds = (frame − 1) / 30. Left and right are the character's own. GDD values come from docs/GDD.md §2.1, §5 and §5.1 at claude-mode commit 9490059; all animation frame numbers below are proposed. BVH source frames are counted from 1.

**Hero continuity:** Adult, faceless, eyes hidden by bangs; taupe-grey zip jacket with dark shoulder panels, dark grey-brown trousers and boots. The translucent cyan astral hand (#00F0FF) is his **left** hand and ends at the wrist cuff. The katana stays sheathed diagonally on his **left hip**. If a reverse-side version is needed, adapt the corresponding poses without mirroring the sword or astral hand. Export alongside the motion-path plots and check sword and hand clearance.

**Target:** Hero_CliffDive.fbx, entry frames 1–13, followed by a separate loop Hero_CliffDive_Loop.fbx, frames 1–17 (frame 17 repeats frame 1). If timing refers to the combined sequence below, the loop is labelled separately.

## Design and source

Unlocked after sector 2. **Left Ctrl / L3** starts a dive while airborne, or walking off a marked dive cliff starts it after **0.12 s** coyote time. The edge prompt requires solid ground at least **6 m** below; a marked dive cliff must be at least **8 m** high. After a **0.10 s tuck**, the hero descends at **10 m/s** and moves forward at up to **4 m/s**. Jump during the dive always performs self-catch, available from **0.10 s after the dive starts until 0.2 m above the ground**.

Without self-catch, marked hard-landing floors deal **25 HP** from 6–12 m and are fatal above 12 m (proposed values). An 8 m marked dive gives about 0.7 s to catch. These values are from GDD §5.1.

**Source:** Ajian `BVH/jump/DownHigh.bvh` (60 fps), the high drop. The character leaves the upper level around source frames 85–95 and reaches the lowest hip position around frame 120. Use roughly 76–116.

**Planned edits:** Remove the approach and landing. Compress the preparation into the 0.10 s tuck, pitch the torso forward into a stylized head-and-chest-leading descent, and author a small looping flutter for the descent. Real beginner cliff diving uses a straight, feet-first entry for safety; a head-first stylized dive reads better in this game. Tilt about 55–65° from upright rather than fully vertical so the silhouette and face direction remain readable to the rear camera.

## Key poses

| Frame | Pose |
| --- | --- |
| Entry 1 | Airborne or leaving the edge; forward momentum, arms slightly out. |
| Entry 4 | Tight tuck at 0.10 s; knees toward chest, arms drawn in. |
| Entry 7 | Pelvis and shoulders pitch forward; legs begin to trail. |
| Entry 10 | Body lengthens; left astral hand reaches forward and down, right arm trails back and out. |
| Entry 13 | Stable dive silhouette; transition to loop. |
| Loop 1 | Left arm extended ahead, right arm back; legs slightly separated. |
| Loop 5 | Subtle chest lift; right knee bends slightly. |
| Loop 9 | Mid-loop; hands shift a few centimetres against airflow. |
| Loop 13 | Legs settle; left arm relaxes slightly. |
| Loop 17 | Repeat of loop 1. |

## Contacts

- Entry 1–4: last support foot may leave the edge if walking off; when triggered in midair there is no contact.
- No hand, foot or weapon contact during the dive itself. Self-catch or a missed landing ends the loop through the controller.
- Keep the scabbard aligned behind the left thigh so it does not cut through either leg.

## Weight, anatomy, anticipation and recovery

The center of mass follows a steep downward path: 10 m/s down and up to 4 m/s forward. The body rotates around that center rather than pivoting on the feet. The tuck draws limbs inward, briefly raising rotational responsiveness; opening the body slows the rotation. Keep the neck in line with the spine while lifting the head slightly to look ahead. Engage the core, soften the knees, and avoid hyperextending the lower back. The skydive reference is useful only for spreading the limbs to stabilize a fall; this dive should begin narrower than a skydiver.

**Anticipation:** frames 1–4, the fixed 0.10 s tuck.
**Recovery:** enter a stable loop by entry 13. Interrupt at any time after 0.10 s into self-catch with a 2–3 frame blend. If the controller lands without self-catch, blend to the normal hard-landing animation.

## Limb arcs

- **Feet:** during the tuck, both feet curve backward and upward toward the hips. On opening, the left foot trails first and the right follows, each sweeping downward and back along a saddle-shaped curve before extending. In the loop, alternate subtle outward and inward curves.
- **Hands:** hands gather toward the chest in the tuck. The left cyan hand sweeps outward and forward into a forward reach, making a crescent. The right hand sweeps backward beside the hip in the opposite crescent. Keep both paths clear of the face and scabbard.

## Gameplay

Use **vertical-only**; controller owns all translation. Proposed events: `tuck=4` on the entry clip, `release=10` as a timing/audio marker for opening the dive (optional; no projectile), and controller-side start/end handling. Do not delay self-catch input during animation transitions. No hit event. Don't bake the source clip's vertical drop into the hero.

## References

- Footage: [Red Bull — Slow Motion Cliff Diving, Inis Mór](https://www.youtube.com/watch?v=WDilzmazkEE); [Huge Super Slow Motion Cliff Jumps](https://www.youtube.com/watch?v=tajJhTIRkw4).
- Technique: [Red Bull cliff diving for beginners](https://www.redbull.com/us-en/cliff-diving-for-beginners-tips-guide); [USPA neutral body position](https://www.uspa.org/uspa-news/foundations-of-flight-neutral-body-position).
- Parkour: [precision jump technique](https://www.exploreparkour.com/precision-jump/).
- Animation: [CG Cookie parkour animation](https://cgcookie.com/courses/parkour-character-animation-in-blender).
- Arc rule: [Natural_cret motion reference](https://x.com/Natural_cret/status/2138929472229228598). The saddle and crescent descriptions here are the planned interpretation of that rule.

## Key poses for approval images

1. Entry frame 1 — leaving the cliff edge.
2. Entry frame 4 — tight tuck.
3. Entry frame 7 — pitching forward.
4. Entry frame 13 — extended dive with the cyan left hand leading.

Images: `key-pose images (kept locally, not in the repo) hero_cliff_dive/` and contact sheet `key-pose images (kept locally, not in the repo) hero_cliff_dive_contact_sheet.jpg`. Generated with the cloud image tool using the protagonist's preview renders.

Image review: Frame 13 shows the black-gloved right hand leading instead of the cyan left hand. Keep the cyan left hand leading as written, unless the coordinator prefers the depicted pose.

Approval: coordinator approved the hero key poses before this build.
