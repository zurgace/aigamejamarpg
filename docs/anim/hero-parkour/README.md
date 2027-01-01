# Hero parkour staging

Not committed. Layout follows the repo on claude-mode at 9490059.

- Assets/_Game/Characters/Protagonist/Animations/: Unity animation FBXs and event sidecars.
- Assets/Editor/: ApplyAnimationEvents.cs and ValidateHeroHumanoid.cs.
- docs/anim-refs/: hero reference docs and CREDITS.md.
- AI_DISCLOSURE_entry.md: disclosure text to append to the repo AI_DISCLOSURE.md.

FBX, blend, PNG, JPG, GIF and MP4 files are Git LFS types in the repo .gitattributes. Commit only through the coordinator, and only finished picks.

Unity Humanoid import was not run here because Unity is not installed on the box. Run ValidateHeroHumanoid.Run in batch mode after copying these files into the project.
