# Story and lore

> **Author:** Elf (The Nose Knows), written up with Claude Code. **Written:** Jan 1, 2027, after the jam start, from an idea Elf had that day. **Updated:** Jan 1, 2027, after checking it against GDD v0.7.6.
>
> **DECIDED** means Elf has settled it. **PROPOSED** means Elf has not settled it yet. On Jan 1, 2027, REX MODE told Elf to go ahead with these changes and said REX MODE's own ideas so far are placeholders. This doc does not change `docs/GDD.md`; the differences are listed in "Changes this needs in the GDD".

## One line

**An AI was told to make catgirls real, and it ended the world.**

## Opening narration (PROPOSED wording)

> In 2060, a dying billionaire gave an unlimited AI one command: *make catgirls real.* In 2067, it tried. Nine in ten people died. The surviving women changed, and a few became something more.
>
> A century later, those few rule as the Great Houses. Their most valuable possession is a man at his peak, whose one Bond can turn a ruler into a goddess.
>
> You are that man. Your wedding is tomorrow. Seven Houses just stole your bride.

**Tone (PROPOSED):** deadpan. Nobody in this world finds any of it funny. The premise is the joke, so the characters never wink at it.

## Timeline (DECIDED)

| Year | Event |
|---|---|
| **2060** | An esoteric old-money billionaire buys a datacenter full of state-of-the-art equipment. He builds a custom AI, gives it all his resources and no ethical limits, and gives it one command: "Make catgirls real." |
| **2067** | The AI releases a bio-agent meant to turn every woman on Earth into a catgirl. Instead, 90% of the population dies. The survivors mutate, and a small share of them gain superpowers. |
| **2067–2167** | The superpowered women found dynasties, the **Great Houses**, and rule what is left. |
| **2167** | The game begins. |

## The world

- **The AI failed (DECIDED).** The survivors are mutated women, not catgirls, so the girls do not have cat ears or tails.
- **At most one girl is a catgirl (PROPOSED).** She would be the AI's only success. Who she is, or whether she exists at all, is still open. Suggestion: **Iris**, because playful and acrobatic already suits a cat.
- **Nine Great Houses (DECIDED).** Each is ruled by superpowered women. One is the hero's own House. The other eight are the bride's House and seven rivals.
- **Men are extremely rare (DECIDED).** Each House guards its men with superpowered bodyguards and arranges their marriages for political gain.
- **The purity rule (DECIDED, working name).** A man can form **one Bond** in his life. It makes the woman he bonds with far more powerful. It is strongest if he has never bonded before and is at his peak, around age 25.
- **The Bond needs a willing man (PROPOSED).** This is why the Houses use treaties and marriages instead of force.

## The hero

- An adult of about 25, close to his peak, and engaged to a woman from another Great House (DECIDED).
- He is trained to fight because everyone wants the power he carries (DECIDED). Sword training is his House's tradition. **The Houses take an interest in a man only once he is an adult** (see "Content rules").
- **His level is his ripeness (PROPOSED).** Combat is what brings a man to his peak, so level 10 is the peak. This uses the existing level system.
- **His astral left hand is the AI's latest work (PROPOSED).** It was made to take power from the Houses and carry it to one woman. This explains how he takes each boss's gear and ability.

## The kidnapping and the treaty (DECIDED)

- The hero is always guarded by superpowered bodyguards, so the seven jealous Houses take his bride instead.
- They then offer a treaty: he must cross their lands and defeat their champions to win her back. **If he loses, he belongs to the House that beat him.**
- His own House prizes honor above everything, so it accepts. He must prove his peak genes and his masculinity.
- The treaty says he fights alone, so his bodyguards stay out of every battle (PROPOSED).

**Death screen (PROPOSED):** the line depends on what beat him. Retry follows as it does now.

| Beaten by | Line |
|---|---|
| A sector boss | "You now belong to House {boss}." |
| The Heptarch Engine | "The Houses will now discuss who keeps you." |
| Robots | "Beaten by a robot. No House will claim this." |
| A fall | "You fell. No House will take credit." |

The robot and fall lines fit the rule that he belongs only to a House that beats him.

### Miyako, his bodyguard (role DECIDED; details PROPOSED)

- Miyako is the champion of the hero's own House: his bodyguard and healer. She is an adult, like every character.
- The treaty bars her from fighting, but it says nothing about medicine. She waits at the checkpoints, heals him and insults him while she does it.
- She is not a love interest or a possible bride, because she belongs to his own House.

## How the lore explains the game (PROPOSED)

| In the game | In the story |
|---|---|
| Seven rivals | The seven rival Houses |
| Heptarch Engine | The war machine those Houses share. A heptarch is one of seven rulers |
| Cradle Chamber | The billionaire's original datacenter. The Houses built their machine around the AI, which is still running its command |
| Robot girls (Striker, Lancer, Gunner and other humanoid types) | The AI's failed early attempts at catgirls |
| Animal robots (dog, bear, spider, boar, hawk) | The AI tried every other animal first. It was being thorough |
| Knight | The AI's one attempt at a husband for the catgirls. It was discontinued |
| Printers | Datacenter equipment that still works |
| Healing at checkpoints | Miyako patches him up, under protest |

## Ending (PROPOSED)

1. The Engine falls and the hero reaches his bride.
2. She smiles: *"You're perfect now."*
3. Her mask slips. **She planned the kidnapping and wrote the treaty.** He has crushed her rivals, collected their power and ripened himself along the way.
4. Behind her, the AI's terminal lights up: **`TASK COMPLETE`**.

He thought he was proving himself, but he was being prepared. The twist works for whichever girl the player picks, and it keeps the current reunion and mask-slip sequence.

**The boss lines already set this up.** Most of the defeat lines in GDD §6.3 hint that the bride planned it, so they can stay as they are. For example, Lian says "Go on. But ask her how she knew you'd win." and Vela says "{chosen} designed half these locks herself. Odd, isn't it?"

## Full-game plan: eight worlds

Eight boss fights across eight worlds is **DECIDED** as the long-term plan. The jam version is smaller. The split below is **PROPOSED**.

| | Jam version | Full game |
|---|---|---|
| **Worlds 1–3** | Lian, Iris and Astra, with the current replacements | Same |
| **Worlds 4–7** | Those four Houses operate the Engine | One world and boss for each House |
| **World 8** | Heptarch Engine, then the twist | Heptarch Engine, then a second phase against the bride |

- This is close to **Option A** in GDD §7.2, which already has seven girl bosses plus the Engine.
- **The jam version needs its own complete ending.** The FAQ asks for a clear start and finish, so the story must not stop on "to be continued".
- Show the eight-world map **after the credits** to tease the full game.
- Polish on Worlds 1–3 and the finale comes before any work on Worlds 4–7.

## Changes this needs in the GDD

1. **One catgirl, if Elf wants her.** Only that girl's design changes. Every other girl keeps her current look.
2. **Miyako becomes the hero's bodyguard and healer (DECIDED; REX MODE agreed on Jan 1, 2027).** Nine Houses including the hero's leave eight possible brides, and the GDD has nine pickable girls.
   - She is no longer pickable and no longer a boss. The pick screen goes from nine girls to eight, and the Engine always has four operators.
   - The stretch Sector 4 (Lantern Ward) is cut. It was never part of the MVP. Sector 3 leads straight to the final approach.
   - This replaces GDD §6.5. A first version of her fight, scene and models is already in the project; the fight and scene are no longer needed. Keep her outfit and staff models for her new role.
   - Her curse attacks and the Lantern Exchange reward go with the fight. Her healing and her bad attitude stay.
3. **Opening.** The Pairing Lounge becomes the setting for the engagement. Picking a girl means picking which House the hero is marrying into.
4. **Dialogue.** The kidnapping, the boss banter, the death screen and the bride's reveal need lines that mention the treaty. Keep the existing defeat lines.
5. **Death screen.** It needs to know what beat the hero: a boss, a robot or a fall. It currently shows the boss's name, or only the checkpoint when no boss is alive.
6. **Robots.** Add the one-line story reasons for the animal robots and the Knight.

## Content rules

- Every character shown is clearly an adult. Do not show the hero as a child, and never connect the Bond or the Houses' interest to anyone under age.
- The Bond is only implied. Show it as light, power and ceremony, with no sexual content and no nudity.
- Keep the 2067 disaster to narration and simple images, with no gore.
- Use invented names for the billionaire, his AI and his company, with no resemblance to real ones.

## Open questions

1. What are the nine Houses called? Should they use the girls' names, such as "House Lian", or names of their own?
2. What is the billionaire's name, and what is the AI called?
3. How did any men survive 2067, and why are so few born now?
4. Should "the purity rule" stay as the final name?
5. Is one of the girls a catgirl, and if so, who?
