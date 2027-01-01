# Unity TODO: Glaive_Salute attachment

The eight Lian and Iris model FBXs include `Glaive_Salute` under `Right_Hand`. The model metas expose that path. Both salute clips now reference `GlaiveSaluteMask.mask`, which keeps the humanoid body and the `Glaive_Salute` transform enabled. The separate glaive prefab is still attached the old way.

Unity TODO:
- Move Lian's separate glaive prefab from `Right_Hand` to `Glaive_Salute`, keeping the existing local socket offset. At rest the weapon stays in the same place as the right-hand socket.
- Do not attach a glaive to Iris, and do not reparent her boomerangs to `Glaive_Salute`.
- After Unity reimports `girl_shared_intro_salute` and `lian_intro_salute`, confirm the clip mask still enables `Glaive_Salute` and the salute plants the glaive.
- After a salute, return `Glaive_Salute` to its identity local transform.
