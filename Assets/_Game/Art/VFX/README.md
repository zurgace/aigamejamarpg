# Weapon swing VFX

When a weapon swings, the blade lights up like a laser, leaves a swoosh trail and bends the air around it. Each layer has one job.

| Layer | What it tells the player | How it looks |
| --- | --- | --- |
| Laser glow | The blade is powered | Thin, crisp lines. Light runs from guard to tip just before the cut. A hot core and halo sit on the blade, one unbroken line traces the tip, broken scan lines run beside it, and a few straight streaks leave along the tangent. |
| Swoosh trail | Where the cut went and how far it reached | One crescent with a hard outer edge on the tip path. The body is translucent and dissolves from the inside out. |
| Wind warp | How much force moved the air | A soft, wide pressure wave that bends the background, with a few nearly colourless wisps drifting outward. It appears last and lasts 1.7 times as long as the swoosh. |

- **Weight.** Heavier swings get a wider swoosh, more laser lines and a longer life. Wind grows fastest. Light cuts are cyan, heavy cuts add gold lasers, and charged cuts and deathblows use a gold swoosh with a blue body.
- **Timing.** A procedural sweep starts fast and settles into the follow-through. Its midpoint lands on the hit. On long wind-ups the glow waits until 0.12 s before the cut.
- **Combos.** Earlier cuts fade 1.5 times faster once a new one starts, so the newest cut reads.
- **Camera.** Arcs are tilted toward the camera behind the hero. A ribbon seen edge-on turns partly toward the camera, and anything close to the camera fades out.
- **Thrusts.** A straight thrust draws a lance with expanding rings, so it still reads from behind. A plunge streams the same way behind the falling hero, and the landing draws a full ring.

## Hero

`KatanaCombatController` adds `HeroSwingVfx` at runtime and raises `SwingStarted` for every katana move: lights, heavies, air attacks, plunge, riposte, Reversed Tide, deathblow, Command Sweep, Foldstep Draw and Second Step.

- The hero animator on `main` only has an idle state, so the effect plays a procedural arc timed to each hit. Arcs and colours are in `HeroSwingMoves.cs`.
- Once a clip draws the blade through `KatanaVisibility`, the effect follows `Katana_Drawn` on the `Katana_Hand` bone.
- No clips, meshes or hero materials are changed.

## Other weapons

Add `WeaponSwingVfx` to the weapon, or call `WeaponSwingVfx.Attach(weapon, style)` to fit it to the mesh. Then use one of:

- `BeginSwing()` and `EndSwing()`, from code or animation events.
- `autoDetect`, with `owner` set to the character root.
- `PlayArc(...)` for a procedural swing.
- `PlayHeld(...)` to hold a blade pose and leave a trail as the owner moves.

Enemies are not hooked up. Their trails follow the telegraph colours in `docs/design/robot-arsenal-spec.md`.

## Rendering

- Materials live in `Assets/_Game/Resources/VFX/` and both shaders are in Always Included Shaders.
- The glow is built from geometry, so it shows on the Floor look, which has no bloom.
- Air distortion samples the URP opaque texture. The effect turns that texture on for the main camera only while a swing is visible. Untick `distortBackground` to skip it. Wind wisps still show.
- Colours are cyan and gold, following `docs/design/levelup-unlocks-lv3-6.md`. They avoid telegraph white and red, and the shader limits brightness so the hue holds.
