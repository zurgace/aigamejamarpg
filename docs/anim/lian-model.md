# Lian dragon redesign (Jan 2, 2027)

`Lian_Dragon` is Elf's new design for Lian. It replaces the look of the models described further down. Blender source, previews and design notes: [lian-dragon](../../concept-art/characters/2027-01-02/lian-dragon/README.md).

- **Files:** `Models/Lian_Dragon.fbx`, `Textures/Lian_Dragon_*.png` and six `Lian_Dragon_*.mat` materials, all in `Assets/_Game/Characters/Lian/`.
- **Size:** 78,591 triangles, two skinned meshes plus the guan dao, six URP Lit materials. 1.75 m, or 1.85 m with horns.
- **Rig:** the same bone names as the old Lian, plus `Tail_01` to `Tail_12` under `Hips`. The guan dao is a child of `Glaive_Salute`, so the salute can plant it.
- **Checked** in an otherwise empty Unity 6000.7.1f1 URP project: valid Humanoid avatar, correct materials, and all 15 `lian_*` clips play on her facing the same way as the old model. Not yet tested inside the game.

Before she can appear in the fight:

1. `LianVisual.UseModel` is off, and the script loads `Lian/Lian_Outfit` from a Resources folder that doesn't exist yet.
2. `LianVisual` moves the weapon to `Right_Hand`. Leave it on `Glaive_Salute` instead. The salute clip moves that bone, so turn on Write Defaults or reset it afterwards, or the weapon stays away from her hand.
3. No boss has an Animator Controller yet, so nothing plays her clips.

Known limits:

- The tail has no animation. It stays stiff and sinks into the floor in deep crouches.
- In the low sweep and the leap landing, her arm and the guan dao pass through the front of the coat. Fixing that needs cloth physics or adjusted poses.
- There is no plug-suit version yet for the gear-tear finisher.

# Lian model handoff (Jan 1, 2027)
Placeholder-quality but game-ready outfit + plug-suit pair on one shared 67-bone Unity-style humanoid rig.
- Assets/_Game/Characters/Lian/Models/: Lian_Outfit.fbx, Lian_PlugSuit.fbx, Lian_Both.fbx (both bodies on shared rig for tear-frame toggle), Lian_Outfit_idle.fbx
- Assets/_Game/Characters/Lian/Textures/: 2K basecolor/normal/roughness-metallic per mesh, Hair_Tint bases, original hair colour references
- Tris: Outfit 25,389 / PlugSuit 24,184 / Glaive 968 (separate mesh, 100% Hips). 1.75 m.
- Hair_Tint slot on both (Hair_Tint_PlugSuit in Lian_Both). Tint base is light/neutral, so hair previews read silver by design.
- previews/ and GLB/.blend sources stay on the box (local only), not for repo.
Known issue: mild inner-elbow crease on the plug suit in deep bends.
Target folder is a suggestion matching the protagonist animations path; adjust if the repo uses another.
