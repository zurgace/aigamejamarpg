# Weapon swing VFX

When a weapon swings, the blade glows with laser rails and a beam past the tip, leaves a crescent swoosh trail with laser filaments, and bends the air around it.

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

Enemies are not hooked up. Their trails follow the telegraph colours in `docs/design/robot-arsenal-spec.md`.

## Rendering

- Materials live in `Assets/_Game/Resources/VFX/` and both shaders are in Always Included Shaders.
- The glow is built from geometry, so it shows on the Floor look, which has no bloom.
- Air distortion samples the URP opaque texture. The effect turns that texture on for the main camera only while a swing is visible. Untick `distortBackground` to skip it. Wind strands still show.
- Colours are cyan and gold, following `docs/design/levelup-unlocks-lv3-6.md`. They avoid telegraph white and red.
