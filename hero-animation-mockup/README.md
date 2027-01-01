# Hero animation mock-up

Placeholder animations for tuning movement and hits before Elf's art arrives. Two faceless robots stand in for the hero and the enemy mob. Everything here was made for this project: no Mixamo files and no game assets.

## Watch it

Install Git LFS and run `git lfs pull`. Then, from the **repository root**, run `python3 -m http.server 8123` and open <http://localhost:8123/hero-animation-mockup/viewer/>. Serving the root lets the viewer play the placeholder sounds in `Assets/_Game/Audio/sfx/`.

- **Movement and fights:** keys 1-3 pick stand, jog and sprint. Keys 4-9 play the first six of 13 scripted fights.
- **Practice:** key 0 starts a free fight against the mob. WASD moves and C jogs. Left click or J cuts, and holding it for 15 frames adds a heavy. Right click or K is the heavy. Q parries, or guards when held. Shift dashes. E is the deathblow.
- **Scene:** the backdrops are plain grey-box shapes based on the placeholder world art. The Game camera follows `docs/design/player-controller-tuning.md`.
- **Tuning:** Space pauses and `.` steps one frame. The sliders change hit-stop, slow motion, shake, knockback and blend time live, and **Copy values** puts them on the clipboard.

## Clips

All clips run at 60 FPS and stay in place. Code moves the character. "Hits" is the contact frame, and "next action" is the first frame another action can start.

| Hero clip | Frames | Notes |
|---|---|---|
| `Stand` | 180, loop | Katana sheathed, left hand on the scabbard |
| `Jog` | 42, loop | Feet match 3.8 m/s |
| `Sprint` | 30, loop | Feet match 8 m/s. Low lean, right arm trailing |
| `Attack_Light1`, `2`, `3` | 42, 40, 46 | Hit on 6, 5, 6. The first one draws on 2. The next cut can start on 14 and 13 |
| `Attack_Light1_Whiff` | 50 | Same up to contact, then overswings |
| `Attack_Heavy` | 66 | Hits on 21 |
| `Attack_Dash` | 40 | Hits on 4. Comes out of a dash |
| `Deathblow` | 54 | Thrust lands on 14. Cannot be hit |
| `Parry`, `Guard` | 28, 90 loop | Parry turns into guard while the button is held |
| `Parry_Perfect`, `Parry_Normal`, `Guard_Hit` | 28, 18, 22 | Reactions to a blocked hit |
| `Stagger` | 72 | Guard broken |
| `Hit_Light`, `Hit_Heavy` | 26, 52 | Frame 0 is already the impact pose. Next action on 12 and 42 |
| `Dash_F`, `_B`, `_L`, `_R` | 26 | 5 m. Cannot be hit on 3-13. Parry from 6, other actions from 14 |
| `Sheathe` | 46 | Plays when nothing else does. Any action cancels it |

| Mob clip | Frames | Notes |
|---|---|---|
| `Mob_Stand` | 120, loop | |
| `Mob_Attack`, `Mob_Attack_Whiff`, `Mob_Attack2` | 64, 90, 56 | Two-hit string. White warning, can be parried. Hit on 32, 32, 24 |
| `Mob_Attack_Red` | 96 | Red warning, cannot be parried. Hits on 48 |
| `Mob_Hit_Light`, `Mob_Hit_Heavy` | 26, 52 | |
| `Mob_Parried`, `Mob_Broken` | 34, 204 | Broken lasts 180 frames (3 s) |
| `Mob_Deathblow`, `Mob_Shutdown` | 70, 60 | Hold the last frame |
| `Mob_Dodge` | 30 | Back-hop, 0.75 m |

`viewer/timing.json` has every event frame, rule and feel value.

## How a hit works

1. Hit and whiff share the same frames up to contact, so code picks the branch at contact.
2. On a hit, both fighters freeze. The victim is already in the impact pose, and only the victim shakes.
3. Knockback starts when the freeze ends. Heavier hits freeze longer.
4. Hitting someone during their wind-up, swing or recovery is a punish: a longer freeze, then half-speed slow motion on the victim.
5. A dodge at the last moment slows the whole scene briefly.

Ideas came from public frame data and guides for Guilty Gear Strive, Tekken 7 and 8, Street Fighter 6 and Melee. The numbers are this project's own and follow the combat design targets where those exist.

## Combat rules

Parry windows, posture, deathblow, damage and dash follow `docs/GDD.md` v0.4 and the two specs in `docs/design/`. These parts are this mock-up's own choices:

- The mob's damage and posture numbers come from the Duelist spec, because the GDD gives none for a basic mob.
- A heavy hit on the hero locks input for 42 frames. The tuning doc proposes 12, which hides the animation.
- A warning shape floats over the mob: a white diamond can be parried, a red triangle cannot. A red glow alone was hard to see against the brick-red arena.
- The Game camera swings about 24 degrees to the side within 4 m of the mob. From straight behind, the hero hides the mob.

Not included: the optional 10.5 m/s sprint, longer attack reach and aim-step, moving while attacking or guarding, and Focus.

## Use in Unity

Not tested in Unity, and not imported into the Unity project yet.

1. Import `fbx/HeroRobot.fbx` and `fbx/MobRobot.fbx`. Set the rig to Humanoid. The bones use Unity's names and rest in a T-pose.
2. Turn on Loop Time for the looping clips. Turn off Apply Root Motion on the Animator.
3. Blend jog and sprint in one tree with matched phase. Play each at (actual speed / clip speed) so the feet do not slide.
4. Show `Katana_Drawn` from the draw frame to the sheathe frame, and `Katana_Sheathed` the rest of the time. Humanoid clips do not carry the bone scaling that does this in the FBX.
5. Do hit-stop in code by setting the Animator speed to 0.

## Change it

Poses and timings are in `source/clips.py`, the skeleton is in `source/rig.py`, and the meshes are in `source/build.py`.

```bash
python3 source/check.py
blender -b --factory-startup --python source/build.py
```

The first command needs numpy. It checks foot sliding, joint limits, loops and the timing targets. The second rebuilds `fbx/`, `viewer/*.glb`, `viewer/timing.json` and `source/hero_mockup.blend`. It was made with Blender 5.2.

`viewer/vendor/` holds three.js 0.170.0 under the MIT licence.
