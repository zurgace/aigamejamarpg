# Hero Katana Rig v2 — QA Review Handoff

Date: Jan 1, 2027 (America/Detroit, UTC-5)
Replaces: `handoff/hero-katana-rig-for-qa/` (addresses all findings in `QA_REVIEW.md`).

## Changes against `QA_REVIEW.md`

1. **Removed all scale-based hiding (Must-fix #1 — FIXED):**
   - `Katana_Hand` and `Katana_Hip` are now exported at scale `(1, 1, 1)` everywhere: in the rig FBX rest pose and on every frame of all 7 combat clips.
   - Zero non-unit scale F-curves exist in any clip (`non_unit_scale_curves: 0` across all 7 clips; verified in `review/verify_v2.json`).
   - `Katana_Drawn` evaluated bounding-box diagonal at rest is full size (`0.964 m`).
   - Visibility is driven **exclusively** by `KatanaVisibility.cs` toggling `Renderer.enabled` via the `KatanaDraw` and `KatanaSheathe` animation events.

2. **Exact in-place filename and repo-relative path (Must-fix #2 — FIXED):**
   - Staged at `Assets/_Game/Characters/Protagonist/protagonist_rigged_hairslot.fbx` (built from the live `protagonist_rigged_hairslot.fbx`, preserving all 3 `Protagonist_Body` material slots including `Hair_Tint` and identical 67 existing bone transforms).
   - Overwrite `Assets/_Game/Characters/Protagonist/protagonist_rigged_hairslot.fbx` **in place**, leaving `protagonist_rigged_hairslot.fbx.meta` untouched so the existing GUID and both live prefabs stay wired. Commit the FBX via Git LFS.
   - The preview GLB is placed under `review/protagonist_rigged_hairslot.glb` so it does not create an untracked asset under `Assets/`.

3. **Runtime receiver attachment instructions (Must-fix #3 — documented below):**
   - `scripts-for-qa-review/KatanaVisibility.cs` (kept outside `Assets/` for QA review; move to a runtime script folder such as `Assets/_Game/Scripts/Combat/`).
   - Attach `KatanaVisibility` directly to the **Animator GameObject** on `Assets/_Game/Resources/Protagonist.prefab` (and `Assets/_Game/Characters/Protagonist/Protagonist.prefab` if used), or add it at runtime in `ProtagonistVisual.TryAttach()` to `animator.gameObject`. Do **not** attach it only to a parent wrapper object without the `Animator`.

4. **All 7 combat clips re-exported at scale 1 with sidecars (Must-fixes #4 & #5 — FIXED):**
   - Staged under `Assets/_Game/Characters/Protagonist/Animations/`: `hero_light_1`, `hero_light_2`, `hero_light_3`, `hero_heavy_rising`, `hero_quickdraw`, `hero_deathblow`, `hero_parry` (each `.fbx` + `.events.json`).
   - Replace the 6 existing batch-3 combat FBX files and their sidecars in place, and adopt **this** `hero_parry.fbx` + `hero_parry.events.json` (not the older `anim-p0-batch3b-parry` copy).
   - In Unity, run `Tools/Animation/Apply Sidecar Animation Events` (or `Tools/P0 Apply Import Settings`) so `KatanaDraw` and `KatanaSheathe` events are baked into each clip's `.meta` while preserving existing `.meta` GUIDs.

## Humanoid Import & Extra Transform Mask Settings (Parry 45° & Sheathe Slides)

Because `Katana_Hip` and `Katana_Hand` are non-Humanoid extra bones, Unity's Humanoid retargeter drops their animation curves by default unless they are exposed on the model's Avatar and enabled in each clip's transform mask:

### Required Unity Importer Settings

1. **Model FBX (`Assets/_Game/Characters/Protagonist/protagonist_rigged_hairslot.fbx`):**
   - `ModelImporter.animationType = ModelImporterAnimationType.Human`
   - Keep `ModelImporter.optimizeGameObjects = false` (default).
   - If `optimizeGameObjects = true`, add these exact paths to `ModelImporter.extraExposedTransformPaths`:
     - `Armature/Hips/Katana_Hip`
     - `Armature/Hips/Spine/Chest/UpperChest/Right_Shoulder/Right_UpperArm/Right_LowerArm/Right_Hand/Katana_Hand`

2. **Each of the 7 Combat Clips (`ModelImporter.clipAnimations[i]`):**
   - Set `clip.maskType = ClipAnimationMaskType.CreateFromThisModel` (or `ClipAnimationMaskType.CopyFromOther` referencing a shared `AvatarMask` created from `protagonist_rigged_hairslot.fbx`'s Avatar).
   - Enable both extra transform paths on the clip's transform mask (`AvatarMask.SetTransformActive(idx, true)`):
     - `Armature/Hips/Katana_Hip`
     - `Armature/Hips/Spine/Chest/UpperChest/Right_Shoulder/Right_UpperArm/Right_LowerArm/Right_Hand/Katana_Hand`
   - If any Animator Controller combat layer uses an `AvatarMask`, enable those same two transform paths on that mask too.

### What degrades if those transform mask entries are missing

- **Nothing collapses or disappears:** `Katana_Hand` is at scale `1.0` and its rest pose is rebased to the right-hand grip, so `Katana_Drawn` stays full size (`0.964 m`) and follows `Right_Hand` through every swing.
- **Parry (`hero_parry`):** without `Katana_Hand` curves, the blade follows `Right_Hand`'s raw wrist orientation instead of the tuned 45° cross-body block (~15–20° shallower angle, still blocking across the body).
- **Draw / sheathe slide frames (`hero_light_1`, `hero_heavy_rising`, `hero_quickdraw`, `hero_deathblow`, `hero_parry`):** on the 1–2 transition frames, the blade snaps immediately into the right-hand grip on `KatanaDraw` instead of sliding partway out of `Katana_Saya` along the scabbard axis.
- **Other swings (`hero_light_2`, `hero_light_3`):** minor (~5–15°) blade-edge alignment drift; blade remains gripped in the right palm at full size.
