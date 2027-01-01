# Unity TODO: Glaive_Salute attachment

The eight Lian and Iris model FBXs now include `Glaive_Salute` under `Right_Hand`. The model metas expose that path. The separate glaive prefab is still attached the old way.

Unity TODO:
- Move Lian's separate glaive prefab from `Right_Hand` to `Glaive_Salute`, keeping the existing local socket offset. At rest the weapon stays in the same place as the right-hand socket.
- Do not attach a glaive to Iris, and do not reparent her boomerangs to `Glaive_Salute`.
- `girl_shared_intro_salute` and `lian_intro_salute` currently have empty clip lists and no transform masks in their metas. After Unity creates those clip masks, enable the `Glaive_Salute` path so the salute weapon curves are kept.
- After a salute, return `Glaive_Salute` to its identity local transform.
