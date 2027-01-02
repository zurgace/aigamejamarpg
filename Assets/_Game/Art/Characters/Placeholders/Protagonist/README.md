# Male protagonist placeholder

Scale and silhouette placeholder for the adult male hero. This is not a finished hero, and it does not treat unapproved character sheets as final. REX MODE owns the hero look.

- Adult male blockout, about 1.78 m, T-pose
- Hair mass covers the eyes; lower face stays visible
- Sheathed katana on the left hip (`Katana_Hip`)
- Unity Humanoid bone names, plus a looping `Idle` clip
- Limb pieces overlap at the shoulders, elbows, wrists, hips, knees, and ankles
- Livestream-safe, fully clothed, no facial identity

`build_protagonist_placeholder.py` rebuilds the FBX in Blender. The live hero files under `Assets/_Game/Characters/Protagonist/` are unchanged.

Existing robot placeholders (striker, gunner, infiltrator, knight, dog, bear, spider, boar, hawk) already ship with skinned rigs. Those meshes were not redesigned.

Import `protagonist_placeholder_rigged.fbx` as Humanoid. Unity 6000.7.1f1 was not available on the machine that exported this file, so Play Mode was not run.
