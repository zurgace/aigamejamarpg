# Boss art answers

> **From:** Elf (The Nose Knows), written up with Claude Code, Jan 1, 2027. Checked against GDD v0.7.6, the boss specs and the placeholder art in `concept-art/placeholders/2027-01-01/`.
>
> **DECIDED** means Elf has settled it. **PROPOSED** means it is a suggestion Elf has not settled, or it needs REX MODE's agreement. This doc does not change the GDD or the boss specs; the edits they need are listed at the end.

## Rules for every girl

- **Cat ears and a tail (PROPOSED, needs REX MODE).** The story needs them on every woman; see [`lore.md`](lore.md). Do not start final models until this is settled.
  - Build them as separate parts: ears attached to the head, and a tail attached at the hips with its own small bone chain. This should avoid redoing the body animations.
  - Ears follow her hair colour. Each girl's ear and tail shape should suit her silhouette.
  - Keep ears and tail on in the gear-stripped state. They are part of her, not gear.
  - Check tails against long coats, skirts, back-mounted gear and Kaede's sheath.
- **Reserved colours.** White `#FFFFFF` means parry and red `#E0402F` means dodge, so keep both off outfits. Magenta `#E83BD0` belongs to the chosen girl.
- All characters are clearly adult, with no nudity or sheer clothing.

## Girls

### Noa (DECIDED)

- **Use the current cowboy look:** short dark bob, cowboy hat and forest-green western outfit, from `turnarounds/noa/noa_outfit_v1.png`. It replaces "tied-back hair, armored athletic gear" in GDD §6.1.
- **Change the red bandana to matte brown**, so it cannot be mistaken for a red attack warning.
- If cat ears are approved, cut ear holes in the hat.

### Rhea (DECIDED)

- **Keep the long twin tails** from `turnarounds/rhea/rhea_outfit_v1.png`. They replace the "cropped copper hair" in GDD §6.1 and her spec.
- **Add heavy furnace armor** over the crop top, at least on the shoulders and torso. She should look like the heaviest fighter in the cast.
- The armor plates and both gauntlets must come off cleanly, because the hero tears them away after the fight. Keep the furnace core visible on her chest.

### Kaede (DECIDED)

- **Keep the kimono top and wide hakama** from `turnarounds/kaede_turnaround.png`. They replace the "split-tail coat" in GDD §6.1 and her spec.
- **Change the white cloth to matte ivory `#D8D6CC`**, with indigo `#343A78`. Nothing on the outfit glows.
- **Add the gear the hero tears off:** a rigid mechanical sheath on her left hip, joined to a waist sash made of segmented indigo metal plates. They come off as one piece.
- Recolour the white sword and sheath areas too. Keep the left sleeve and hakama clear of the sheath, so the draw is easy to see.

### Miyako (look DECIDED; bodyguard role needs REX MODE)

- **She is now the hero's bodyguard and healer, not a boss**; see [`lore.md`](lore.md). Keep her healer outfit and staff, and reuse the placeholder models.
- She no longer needs a gear-stripped look, a staff that breaks apart, curse effects or a possessive portrait.
- **Cut the pink** from the cape, skirt hem, bows and staff gem in `turnarounds/miyako/miyako_s4_turnaround.png`. Use pale jade and matte ivory instead. The pink sits too close to the chosen girl's magenta.
- The placeholder 3D model and its textures need the same recolour wherever they have pink.
- If cat ears are approved, leave room for them in the beret.

### Lian, Iris, Astra, Vela and Mireille

No change to their current look, apart from ears and tails if approved. Lian and Iris already have placeholder 3D models, and their joints were reworked on Jan 1, so they are good first tests for the attached ears and tail.

## Heptarch Engine

- **Four arms (DECIDED).** Keep the black and gold design in `heptarch/heptarch_engine_placeholder_concept.jpg`.
- **The giant fist is the upper-right arm (PROPOSED).** The concept shows it on the engine's own left, but the spec says upper right. Follow the spec and mirror the concept, so the fist matches the Titan's right gauntlet and both giant punches can be staged the same way.
- **A motif from each rival House (DECIDED).** The seven rivals change with the player's pick, so the engine needs a way to handle that:
  - **PROPOSED:** model eight House crests, one for each main girl, and turn off the chosen girl's crest.
  - **PROPOSED:** in the ending, the chosen girl's dark crest lights up just before `TASK COMPLETE`. It shows that the bride was part of the plan from the start.
- **Hologram colour (PROPOSED):** use neutral steel with each operator's own colours. The concept shows blue-purple, but purple marks things the player can interact with, and these are not.

## Still open

These do not block the looks above. The full questions are in each spec.

| Topic | Where |
|---|---|
| Titan size (8 m to 15 m), Titan Core look and giant-punch camera angle | GDD §15 |
| How the engine's chest lowers for the deathblow, and how the ending is staged | `design/boss-final-heptarch.md` §13 |
| Which piece of each girl's gear shows on the hero | Iris §12, Kaede §12, Noa §14, Vela §13 |
| Mireille's kilt or trousers, and whether plum and rose stay clear of red and magenta | `design/boss-slot1-mireille.md` §12 |
| Miyako's final staff design and heal colour | `design/sector4-miyako-stretch-spec.md` §10; its boss and Lantern Ward questions no longer apply if REX MODE agrees |
| Dimmer eye and trim colours for the animal robots and Knight | `design/fodder-roster-spec.md` §8 and §12.9 |
| Robot weapon shapes | `design/robot-arsenal-spec.md` §12 |
| Synthwave glow limits and camera anchors | `design/camera-spec.md` §7 |

## Edits this needs in other docs

1. **GDD §6.1:** Noa's look, Rhea's hair, Kaede's outfit.
2. **GDD §15:** close the Noa art mismatch and the four-arm question.
3. **`design/boss-slot2-noa.md`, `design/boss-sector2-rhea.md` and `design/boss-slot1-kaede.md`:** match the looks above. Kaede's coat-length question no longer applies.
4. **GDD §6.5, §8.5 and the Sector 4 docs:** Miyako's new role, if REX MODE agrees.
5. **`design/boss-final-heptarch.md`:** House crests, and the fist and hologram answers once settled.
