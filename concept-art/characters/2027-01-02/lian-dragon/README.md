# Lian, dragon redesign

Elf's new look for Lian, the Slot 1 boss (Jan 2, 2027). She keeps Lian's name, boss slot and glaive animations. The old model is still in the repo.

![Front, three-quarter, side and back views](previews/lian_dragon_turnaround.png)

## Files

- `source/lian_dragon.blend`: the Blender 5.3 model, with its textures packed inside. Clothes, hair, tail, horns and the other parts are separate objects, so they are easy to edit.
- `previews/`: turnaround, close-ups and attack poses, all rendered from that file.
- The game version is in `Assets/_Game/Characters/Lian/`: `Models/Lian_Dragon.fbx`, `Textures/Lian_Dragon_*.png` and six `Lian_Dragon_*.mat` materials. Setup steps and known limits are in [lian-model.md](../../../../docs/anim/lian-model.md).

## Model facts

| | |
|---|---|
| Triangles | 78,591: body and clothes 70,528, face 6,349, guan dao 1,714 |
| Height | 1.75 m to the top of her hair, 1.85 m to the horn tips |
| Skeleton | Lian's 68 bones plus 12 tail bones, `Tail_01` to `Tail_12` |
| Textures | Five 2048 px sheets (Skin, Face, Hair, Outfit, Armor), each with base colour, normal and mask. In the mask, red is metal, green is occlusion and alpha is smoothness. Unity imports the masks at 1024 px. |
| Face shapes | Blink, Angry, Grin, Defeated, Surprised, and five mouth shapes: A, I, U, E, O |

## Elf's changes to the character sheet

- **Tail:** crimson hair runs down the back of the tail and ends in a flame-shaped tuft.
- **Arms:** bare skin below the sleeve, scattered scales around the elbow, then solid scales down the forearm to the clawed hand.
- **Horns:** the same gold as her scales, with scaled roots that part her hair at the forehead.
- **Weapon:** a basic guan dao as a placeholder.

## Where the references disagreed

The character sheet was AI-generated, so its views don't match each other. The model settles it this way:

- **Tail:** the sheet's back view leaves it out. She has one thick tail that comes out through a trimmed opening in the back of the coat.
- **Face scales:** the amount changes from view to view. She has a matching patch along each cheek and jaw, plus a few scales around the horn roots.
- **Scale armour:** the rows and edges change from view to view. She has one shoulder cape, even rows on the body, a pointed front panel and a short back skirt.
- **Red:** the hair and tassels are a deep crimson, kept away from the dodge warning red `#E0402F`.
