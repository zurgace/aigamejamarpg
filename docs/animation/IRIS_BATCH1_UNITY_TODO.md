# Unity TODO: Iris animation batch 1

The 10 clips are imported under `Assets/_Game/Characters/Iris/Animations/`. Iris has no Animator Controller in the project, and `IrisBossController` does not play clips. Wiring these takes into a controller is not a trivial compile-safe change.

TODO:
- Create an Iris Animator Controller and assign the 10 clips.
- Loop `iris_hover`.
- Drive states from the existing Iris fight timings. Do not let animation events decide hit timing.
- After import, confirm the 68-bone Humanoid avatar and 30 fps.
- Later: hand IK so the supporting hand on `iris_cartwheel_low_sweep` f21 stays on the floor.
