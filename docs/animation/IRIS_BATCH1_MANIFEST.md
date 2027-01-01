# Iris animation batch 1

Date: Jan 1, 2027 (America/New_York)
Status: staged for review. Not committed.
Rig: Iris Glaive_Salute `Iris_Outfit.fbx`, 68 bones. No bones added. Ring meshes stay skinned to the hands.
Conventions: 30 fps, event sidecars, repo paths `Assets/_Game/Characters/Iris/Animations/`.

Coordinator approved revision 1, so `iris_dive_kick` and `iris_cartwheel_rising_heel` are included. All 10 clips ship together.

| Clip | Frames | Loop | Events |
|---|---:|---|---|
| `iris_intro_ring_toss` | 91 | no | ring_release f25 Right; ring_catch f55 Right |
| `iris_ring_throw` | 31 | no | telegraph f1 white; direction_lock f16; ring_release f25 Right |
| `iris_ring_throw_left` | 31 | no | telegraph f1 white; direction_lock f16; ring_release f25 Left |
| `iris_cartwheel_low_sweep` | 22 | no | telegraph f1 white; hit_start f19; hit_end f22 |
| `iris_cartwheel_palm_spin` | 20 | no | telegraph f1 white; hit_start f16; hit_end f20 |
| `iris_wall_plant` | 19 | no | wall_contact f10 Left; wall_launch f19 |
| `iris_hover` | 46 | yes | hover_apex f16 |
| `conductor_overhead_cast` | 97 | no | telegraph f1 red; cast f37; hit_end f40; recovered f73 |
| `iris_dive_kick` | 76 | no | telegraph f1 red; hit_start f31; hit_end f37; land f37; recovered f76 |
| `iris_cartwheel_rising_heel` | 61 | no | telegraph f1 white; hit_start f22; hit_end f25; recovered f61 |

## Audit before and after

Before is the batch staged at 4:48 PM ET. After is the current staging, 5:02 PM ET, Jan 1, 2027. All 10 clips and 494 frames were audited again with the same pass-1 checks.

| Clip | Before errors / warnings | After errors / warnings | Balance flags before → after |
|---|---|---|---|
| `iris_intro_ring_toss` | 0 / 78 | 0 / 1 | 77 → 0 |
| `iris_ring_throw` | 0 / 18 | 0 / 1 | 17 → 0 |
| `iris_ring_throw_left` | 0 / 13 | 0 / 7 | 6 → 0 |
| `iris_cartwheel_low_sweep` | 3 / 16 | 3 / 16 | 2 → 2 |
| `iris_cartwheel_palm_spin` | 0 / 23 | 0 / 21 | 2 → 0 |
| `iris_wall_plant` | 0 / 0 | 0 / 0 | 0 → 0 |
| `iris_hover` | 0 / 2 | 0 / 2 | 0 → 0 |
| `conductor_overhead_cast` | 0 / 92 | 0 / 3 | 89 → 0 |
| `iris_dive_kick` | 25 / 59 | 25 / 15 | 44 → 0 |
| `iris_cartwheel_rising_heel` | 15 / 67 | 13 / 39 | 28 → 0 |
| **Total** | 43 / 368 | 41 / 105 | 265 → 2 |

## Last-pass changes

- `iris_cartwheel_rising_heel` f22 is a meia lua de compasso. She folds at the hips with the torso down and sideways over the deeply bent planted left leg, and the torso turns away. Hips remain at 0.785 m rather than dropping into a low crouch. Left-hand IK uses a fixed floor target with full weight on f19–f24, blending in before f19 and out from f25–f31. The left hand mesh is 0.8 cm above the floor on f19–f24. At f22 the kicking right ankle is 1.45 m high and the toes are 1.56 m high; the standing head joint is 1.55 m. The planted left foot is locked from f19 through f40. Hit frames remain f22–f25.
- The previous f2 balance error (40.6 cm) is fixed. On f1–f3 both feet are planted and the hips are positioned over them. She lifts off into the cartwheel on f4.
- In the ginga ready poses, both feet are now flat on the floor. Previously the raised left foot left only the right foot supporting her. The hips were moved over the base while keeping the asymmetric guard, cocked pose, head tilt and small weight rock. The stance is slightly narrower so both legs can reach the floor. Where a leg still could not reach, the hips lower by up to about 5 cm.
- Frame counts, 30 fps, event sidecars, ring skinning and the 68-bone rig are unchanged.
- Earlier cleanup is retained: anatomical two-bone hinge IK for knees and elbows, locked planted contacts, and the cross-body follow-through of `iris_ring_throw_left` at f25. Front review cameras look from +X. Hair lag is implied only by head motion.

## Balance in standing and held ready poses

Every frame listed below was checked. Both feet are on the floor, and the projected centre of mass is inside the convex hull of the two feet.

| Clip | Standing frames | Maximum distance from line between foot centres |
|---|---|---:|
| `iris_intro_ring_toss` | f1–f91 | 0.06 cm |
| `iris_ring_throw` | f1–f31 | 0.76 cm |
| `iris_ring_throw_left` | f1–f31 | 0.25 cm |
| `iris_cartwheel_low_sweep` | f1–f11 | 0.03 cm |
| `iris_cartwheel_palm_spin` | f1 | 0.05 cm |
| `conductor_overhead_cast` | f1–f97 | 0.32 cm |
| `iris_dive_kick` | f1–f5 | 0.05 cm |
| `iris_dive_kick` | f39–f76 | 0.05 cm |
| `iris_cartwheel_rising_heel` | f1–f3 | 0.05 cm |
| `iris_cartwheel_rising_heel` | f42–f61 | 0.06 cm |

Two balance warnings remain, both in `iris_cartwheel_low_sweep` f18–f19, during the dynamic cartwheel transition rather than a held ready pose.

## Documented false positives: floating feet

The audit flags frames when both feet are above the floor. It does not treat hands as support. The raw audit files retain these flags; they are classified here as false positives. All 41 remaining audit errors are in this category.

| Clip | `feet_floating` frames | Reason |
|---|---|---|
| `iris_dive_kick` | f9–f10 (2 warnings), f11–f35 (25 errors) | Intentional airborne jump and aerial dive. She is back at the floor by f36 and the `land` event is f37. |
| `iris_cartwheel_rising_heel` | f4 (warning), f5–f8 (errors) | Intentional takeoff and rotation into the aú cartwheel; both feet leave the floor as she goes toward the hands. |
| `iris_cartwheel_rising_heel` | f9–f17 (errors), f18 (warning) | Hand-supported aú and transition into the meia lua; the left hand is within 1.5 cm of the floor while both feet are off it. |
| `iris_cartwheel_rising_heel` | f41 (warning) | Intentional one-frame recovery hop between the kick support and the final ready stance. |
| `iris_cartwheel_low_sweep` | f20–f22 (3 errors) | Hand-supported cartwheel; the left hand is at the floor and both feet are in the air. |
| `iris_hover`, `iris_wall_plant` | Whole clips intentionally off the floor | The audit already excludes these airborne/wall clips; no floating-foot flags are reported. |

## Other notes

- Remaining warnings are mostly hip twist, plus some animation acceleration warnings during fast cartwheel and recovery motion.
- `iris_cartwheel_low_sweep`: the supporting left hand mesh goes about 8.9 cm below the floor on f21. This predates the last pass. A trial correction introduced an arm-speed error, so it was not applied.

## Files

- `Assets/_Game/Characters/Iris/Animations/`: 10 FBX clips and `.events.json` sidecars.
- `review/iris_batch1_review_a.jpg`, `review/iris_batch1_review_b.jpg`
- `review/iris_rising_heel_f22_closeup.jpg`: front and side close-up of rising heel f22.
- `review/audit_pass1.csv`, `review/pass1_summary.json`
- Nothing was committed.

## Accepted known issue

- `iris_cartwheel_low_sweep` f21: the supporting hand dips about 8.9 cm below the floor for one frame. Accepted for this commit. A hand IK fix can come later.
