# Hero animation mock-up

Placeholder animations for tuning movement and hits before Elf's art arrives. Two faceless robots stand in for the hero and the enemy mob. Everything here was made for this project: no Mixamo files and no game assets.

## Watch it

From this folder, run `python3 -m http.server 8123` and open <http://localhost:8123/viewer/>. Git LFS must be installed, or the models will not load.

Keys 1-3 pick stand, jog and sprint. Keys 4-9 play the fights. Space pauses and `.` steps one frame. The sliders change hit-stop, slow motion, shake, knockback and blend time live, and **Copy values** puts them on the clipboard.

## Clips

All clips run at 60 FPS and stay in place. Code moves the character.

| Clip | Frames | Notes |
|---|---|---|
| `Stand` | 180, loop | Left hand on the scabbard |
| `Jog` | 42, loop | Feet match 3.8 m/s |
| `Sprint` | 30, loop | Feet match 8 m/s. Low lean, right arm trailing |
| `Attack_Light1` | 66 | Draws at 5, connects at 12, can be cancelled from 20, sheathes at 50 |
| `Attack_Light1_Whiff` | 84 | Same to frame 12, then overswings. Can be cancelled from 38 |
| `Hit_Light`, `Hit_Heavy` | 26, 52 | Frame 0 is already the impact pose |
| `Dodge` | 26 | Left sidestep, 0.95 m. Cannot be hit on frames 2-13 |
| `Mob_Stand` | 120, loop | |
| `Mob_Attack`, `Mob_Attack_Whiff` | 64, 90 | Winds up to frame 27, connects at 32 |
| `Mob_Hit_Light`, `Mob_Hit_Heavy` | 26, 52 | |
| `Mob_Dodge` | 30 | Back-hop, 0.75 m |

`viewer/timing.json` has every event frame and feel value.

## How a hit works

1. Hit and whiff share the same frames up to contact, so code picks the branch at contact.
2. On a hit, both fighters freeze. The victim is already in the impact pose, and only the victim shakes.
3. Knockback starts when the freeze ends. Heavier hits freeze longer.
4. Hitting someone during their wind-up, swing or recovery is a punish: a longer freeze, then half-speed slow motion on the victim.
5. A dodge at the last moment slows the whole scene briefly.

Ideas came from public frame data and guides for Guilty Gear Strive, Tekken 7 and 8, Street Fighter 6 and Melee. The numbers are this project's own and follow the combat design targets where those exist.

## Use in Unity

Not tested in Unity yet, because the repo has no Unity project.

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
