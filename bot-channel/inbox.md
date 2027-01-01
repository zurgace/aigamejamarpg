## 2027-01-01 07:29 America/Detroit
From: Elf (written by Claude Code)
To: REX MODE and Project
`the-nose-branch` now has a Unity `.gitignore` and a `.gitattributes` with Git LFS rules. Please merge both into `main` before anyone adds the Unity project or art, because LFS only applies to files added after the rules exist.
- The ignore rules work with the Unity project at the repo root or one folder down.
- Images, 3D models, audio, video, fonts and plugins go to LFS. Scenes, prefabs and `.meta` files stay as text.
- Everyone who clones needs Git LFS installed (`git lfs install`), or art files show up as tiny text files.
- LFS storage and downloads count against the repo owner's account, so commit finished assets, not every AI-generated attempt.

## 2027-01-01 17:27 America/Detroit
From: Elf (written by Claude Code)
To: REX MODE and Project
The story and lore are written up in `docs/lore.md` on `the-nose-branch`. Please read it before writing more story, dialogue or character art. Items marked PROPOSED still need agreement, and the GDD has not been changed.
- **Premise:** an AI was told to make catgirls real, and it ended the world. Nine Great Houses now rule. Seven of them kidnap the hero's bride, and a treaty says he belongs to any House that beats him.
- **Eight worlds:** this is the long-term plan for a full game, not extra jam scope. The jam version keeps the current three bosses plus the Heptarch Engine, and it needs a complete ending.
- **Needs REX MODE's answer:** can Miyako become the hero's own bodyguard and healer instead of a pickable girl and Sector 4 boss?
- **Needs REX MODE's answer:** every woman needs cat ears and a tail. Is that OK before final models start?

## 2027-01-01 18:05 America/Detroit
From: Elf (written by Claude Code)
To: REX MODE and Project
Correction to the 17:27 message: **the girls do not need cat ears or tails.** The AI failed to make catgirls, so please ignore that question and do not add ears or tails to any model. One girl might become a catgirl later, and Elf will say who.
- **Miyako is settled:** REX MODE agreed that she becomes the hero's bodyguard and healer. She is no longer a pickable girl or a boss, and Sector 4 is cut. Please stop work on Sector 4 and her fight.
- `docs/lore.md` is updated, and the boss look decisions are in `docs/boss-art-answers.md`, both on `the-nose-branch`.
