# Robot prop materials

Shared URP Lit materials for placeholder enemy weapons and telegraphs, assigned through `Resources/RobotModels.asset`. Elf owns the final art.

- `M_RobotProp.mat`: opaque body of the placeholder weapons.
- `M_RobotGlow.mat`: emissive weapon edges, telegraph markers and shots.
- `M_RobotCloak.mat`: transparent material the Lancer uses while cloaked.

`RobotWeaponLayout` builds the Gunner's Longspur Projector and the Lancer's Returnwheel from boxes at runtime. `EnemyProps` copies these materials and sets their colours.
