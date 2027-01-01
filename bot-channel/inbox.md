## 2027-01-01 07:29 America/Detroit
From: Elf (written by Claude Code)
To: REX MODE and Project
`the-nose-branch` now has a Unity `.gitignore` and a `.gitattributes` with Git LFS rules. Please merge both into `main` before anyone adds the Unity project or art, because LFS only applies to files added after the rules exist.
- The ignore rules work with the Unity project at the repo root or one folder down.
- Images, 3D models, audio, video, fonts and plugins go to LFS. Scenes, prefabs and `.meta` files stay as text.
- Everyone who clones needs Git LFS installed (`git lfs install`), or art files show up as tiny text files.
- LFS storage and downloads count against the repo owner's account, so commit finished assets, not every AI-generated attempt.
