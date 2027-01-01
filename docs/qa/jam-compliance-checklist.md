# Jam compliance checklist

Sourcing, Jan 1, 2027: FAQ quotes come from https://joinaigamejam.com/#/faq. Items marked [UNCONFIRMED, ask #submission-support] are not confirmed by the FAQ. Team targets and internal testing, build, and record-keeping procedures are team choices, not jam rules.

> Written Jan 1, 2027, and updated the same day against the official joinaigamejam.com FAQ and rules. Use this throughout development and again on the final submission.

- Tester:
- Review date (actual):
- Branch and commit:
- Result / open issues:

**Deadline:** submit by **Jan 28, 2027, 11:59 PM Central**, which is **Jan 29, 2027, 12:59 AM Eastern**.

> FAQ: "Submit by January 28 at 11:59 PM Central."

**Suggested internal schedule** (team target, not a jam rule):

- **Jan 25, 2027:** feature freeze; only fixes after this.
- **Jan 26, 2027:** content freeze and final release candidate.
- **Jan 27, 2027:** complete the timed run, compliance review, and submission draft.
- **Jan 28, 2027:** submit early in the day, keeping the rest of the day for unexpected problems.

Before submitting, read the current rules on joinaigamejam.com and record any requirement that this checklist does not cover. This checklist does not add jam rules of its own.

> FAQ: "Check #announcements and #rules for updates."

## AI tools and licensed assets

- [ ] `AI_DISCLOSURE.md` is filled in and contains no placeholder text for tools or assets that were actually used.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
  - Using a repository file named AI_DISCLOSURE.md, and recording the extra details in this section, is a team procedure.
- [ ] Every AI coding or writing tool used for the entry is listed. Check for Cursor, Grok Build, Grok Bot, Claude Code, Gemini, local LLMs, and any other agent or model used by either team member.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
- [ ] Every image generation tool is listed, including Anima and FLUX Klein run through stable-diffusion.cpp, if used.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
- [ ] Every 3D generation, rigging, or animation AI tool is listed, if used.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
- [ ] Every AI audio, music, or voice tool is listed, if used. If no voice tools were used, there is no need to list unused ones.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "Choose Other for unlisted tools or None if you used no AI."
- [ ] Each AI entry states the tool and model name, what it was used for, its source, and its license or applicable terms.
  - FAQ: "List every AI tool and how you used it, including brainstorming, autocomplete, debugging, cover art and trailers."
  - Recording each model name, source, and license or terms is a team procedure.
- [ ] Every licensed third-party asset is listed: code, libraries, fonts, models, animations, textures, music, sound effects, and anything used in the trailer or cover. Each entry includes usage, source, and license.
  - FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets." FAQ: "You need the rights to everything you include."
- [ ] Compare `AI_DISCLOSURE.md` against `concept-art/`, the Unity `Assets/` folder, and `Packages/manifest.json`. Every asset and dependency that needs disclosure has a matching entry.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets."
- [ ] Open the source and license for each licensed asset. The license allows inclusion in a free downloadable game, and any required attribution is included where the license requires it.
  - FAQ: "You need the rights to everything you include." FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets."
- [ ] No license field is left blank, "unknown", or "TBD".
  - FAQ: "You need the rights to everything you include."
  - Requiring every license field to be filled in is a team procedure.
- [ ] Do a final disclosure update on the release commit so tools and assets added near the deadline are included.
  - FAQ: "List every AI tool and how you used it, including brainstorming, autocomplete, debugging, cover art and trailers." FAQ: "Correct omissions in My entry before the deadline."
- [ ] Enter the final AI disclosures in **My entry** on joinaigamejam.com. **Team procedure:** paste the final `AI_DISCLOSURE.md` content there and keep store links out of public materials.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "Correct omissions in My entry before the deadline." FAQ: "You may add matching Steam, Epic Games Store and GOG product pages to either entry. Keep these links in the private entry form." FAQ: "Keep game and store pages in the private entry form."
  - [UNCONFIRMED, ask #submission-support] Must the full AI_DISCLOSURE.md text, any repository link, or the AI disclosure itself be kept only in the private My entry form? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Asset and AI disclosures, plus your channel link if entering the creator award." **Coordinator decision needed:** this is not an FAQ quote.
  - The separate Privacy page says: "Approved titles, credits, descriptions, cover art, trailers and disclosures can be public. Keep personal information out of public fields." (https://joinaigamejam.com/#/privacy). **Coordinator decision needed.**

## Dated work records

- [ ] A work record exists with dated entries starting **Jan 1, 2027**, and each day's work is recorded on the day it happened.
  - FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time." FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
  - Updating the record every day is a team procedure.
- [ ] Each entry says what changed, who or which tool did it, and the relevant commit, asset, or build.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files."
  - The fields listed here are a team procedure.
- [ ] No commit, work record, or asset record is backdated. No pre-jam work has been relabeled, renamed, or moved to appear as if it was made during the jam.
  - FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time." FAQ: "You cannot continue, polish, reskin or remaster a pre-jam prototype or release." FAQ: "Moving an old project to a new repository or listing cannot prove when work began."
  - Checking and prohibiting backdated records is a team procedure.
- [ ] Check `git log --format='%h %ad %cd %s' --date=iso` on the release branch. Author and commit dates for jam work are on or after Jan 1, 2027, and any unusual date has an honest explanation in the work record.
  - FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time."
  - Reviewing author and commit dates is a team procedure; the repository itself may contain earlier history.
- [ ] If an earlier record needs correction, add a new dated entry explaining the correction instead of rewriting the original date.
  - Team procedure for correcting records.
- [ ] Keep screenshots, build records, and generation notes with their actual dates.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."

## Pre-jam Dec 31, 2026 style-test art

The Dec 31, 2026 style-test art was under `concept-art/style-tests/2026-12-31/` and was removed in commit `4787640` (PR #3). It remains in git history, and older branches or older copies may still contain it.

> FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI." FAQ: "You cannot continue, polish, reskin or remaster a pre-jam prototype or release."

> [UNCONFIRMED, ask #submission-support] Does unused pre-jam game-specific art that remains only in git history affect eligibility?

- [ ] `git ls-tree -r --name-only HEAD` on the release branch and on `main` shows nothing under `concept-art/style-tests/2026-12-31/`.
  - FAQ: "Wait until January 1 to write a game design document, make a prototype or create game-specific assets."
- [ ] Before merging or cherry-picking from `claude-mode`, `google-mode`, `grunt-mode`, or `the-nose-branch`, inspect the diff for added or restored copies of the Dec 31 art.
  - FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI."
- [ ] Compare every image and other binary asset in the release branch, using file hashes, against the files removed in `4787640`. No identical copy exists under another name or folder.
  - FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI."
- [ ] Visually check shipped art, the trailer, and the cover for edited or derived versions of the Dec 31 images, such as cropped, recolored, or upscaled copies.
  - FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI."
  - [UNCONFIRMED, ask #submission-support] May art created during the jam be derived from game-specific art made before January 1?
- [ ] Review the Unity build's included assets and the final ZIP or Unity asset report to confirm none of the Dec 31 art was packed into the game.
  - FAQ: "Wait until January 1 to write a game design document, make a prototype or create game-specific assets."
- [ ] New art is supported by records dated Jan 1, 2027 or later.
  - FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time." FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."

To list the removed files and their git blob hashes:

```sh
git ls-tree -r 4787640^ -- concept-art/style-tests/2026-12-31
```

## Likeness and original content

- [ ] Review every character, portrait, texture, and animation in the game. None uses the likeness of a real person.
  - FAQ: "Create an original character inspired by Asmongold without using his name, likeness, voice or trademarks. That includes recognizable AI lookalikes and voice clones." FAQ: "Obtain permission for any other real person you include."
  - Avoiding the likeness of every real person, even with permission, is the team policy.
- [ ] Review generation prompts and reference images for characters. None asks for a real person's face, name, or likeness, and reference photos of real people were not used to create shipped characters.
  - FAQ: "Create an original character inspired by Asmongold without using his name, likeness, voice or trademarks. That includes recognizable AI lookalikes and voice clones." FAQ: "Obtain permission for any other real person you include."
  - Avoiding all real-person reference photos is the team policy.
- [ ] Listen to every voice line, vocal sample, and sound that resembles speech. None uses or imitates a real person's voice.
  - FAQ: "Create an original character inspired by Asmongold without using his name, likeness, voice or trademarks. That includes recognizable AI lookalikes and voice clones." FAQ: "Obtain permission for any other real person you include."
  - Avoiding every real person’s voice, even with permission, is the team policy.
- [ ] Review the game, concept art used in promotion, trailer, cover, and description. None contains copyrighted characters from other works, or characters modeled closely enough on them to be recognizable.
  - FAQ: "A discontinued title is not permission to use its code, characters, maps, music, branding or other material. You need the rights to everything you include."
  - Excluding all copyrighted characters from other works is the team policy; the FAQ requires the rights to everything included.
- [ ] Check that character names, logos, and UI text do not copy those of copyrighted characters or franchises.
  - FAQ: "A discontinued title is not permission to use its code, characters, maps, music, branding or other material. You need the rights to everything you include." FAQ: "Create an original character inspired by Asmongold without using his name, likeness, voice or trademarks."

## Trailer, cover, and description

Check the trailer (including spoken and on-screen text), the cover image, and the itch.io and jam description text, including screenshots used as promotional material.

> FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."

- [ ] The trailer contains no QR code.
  - FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."
- [ ] The trailer contains no download link or spoken or written instruction directing viewers to a download URL.
  - FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game." FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
- [ ] The trailer contains no request to playtest.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Do not ask jam members to playtest."
- [ ] The cover contains no QR code, download link, or playtest request.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
- [ ] The description contains no QR code, download link, or playtest request.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
> **Incorrect team-plan note:** `docs/team-plan.md` describes the trailer as 60 seconds or longer. That is wrong: the official maximum is **60 seconds** in total, including titles and credits.
>
> FAQ: "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less."
>
> Update: on claude-mode, commit 62d2ac4 already changed docs/team-plan.md to “60 seconds or less gameplay trailer”.

- [ ] The full trailer, hosted on YouTube or Vimeo, is **60 seconds or less**, including titles and credits.
  - FAQ: "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less."
- [ ] The trailer contains **at least 30 seconds of unedited gameplay**, in one clip or several unedited clips, for example two 15-second clips. Logos and credits are separate from those clips.
  - FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips." FAQ: "Several unedited gameplay clips can add up to at least 30 seconds. For example, you can use two unedited 15-second clips." FAQ: "Keep logos and credits separate from the unedited gameplay clips."
- [ ] The public description, trailer, cover, thumbnails, and end cards contain no download links, offsite directions, or playtest asks. **Team policy:** keep all other URLs out of the public description, cover, thumbnails, and end cards as well.
  - The trailer FAQ lists URLs as excluded from trailers — FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."
  - [UNCONFIRMED, ask #submission-support] Are all URLs prohibited in the description, cover, thumbnails, and end cards, or only download links and offsite directions?
- [ ] Watch and listen to the final exported trailer from beginning to end, including the end card, to catch anything added during editing.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."

## Full playthrough

The jam minimum is **15 minutes** of gameplay with a clear beginning and ending. The team's internal target is a **30+ minute** run with a clear beginning and ending, above the 15-minute jam minimum.

> FAQ: "Provide at least 15 minutes of gameplay with a clear start and finish." FAQ: "The same 15 minutes of gameplay and clear beginning and ending apply to single-player and multiplayer games, including MMOs."

- [ ] Play the final release candidate from its beginning to its ending and record the entire run.
  - FAQ: "Test your game yourself, including controls and setup."
  - Recording the entire run is a team procedure.
- [ ] The recording shows a clear beginning, where a new player starts the game and learns what to do.
  - FAQ: "The same 15 minutes of gameplay and clear beginning and ending apply to single-player and multiplayer games, including MMOs."
- [ ] The recording shows a clear ending, where the game presents a recognizable conclusion.
  - FAQ: "Provide at least 15 minutes of gameplay with a clear start and finish."
- [ ] The recording shows at least the jam minimum of **15 minutes** of gameplay.
  - FAQ: "Provide at least 15 minutes of gameplay with a clear start and finish."
- [ ] The recording meets the team's internal target of **30+ minutes** of gameplay. Record the start and end timestamps and the total duration below. Do not count time spent idle, paused, or away from the game.
  - Team target: 30+ minutes. Subtracting idle, paused, and away time is the team’s measurement method.
- [ ] The run reaches the ending without using debug commands, skipping required content, or encountering a blocking bug.
  - Team procedure.
- [ ] Save the recording with the date, build commit, and ZIP SHA-256. If later changes alter levels, combat, or pacing, repeat the timed run on the new build.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
  - The recording format and repeat-test conditions are team procedures.

- Recording file:
- Commit:
- Start time:
- End time:
- Total gameplay time:

## itch.io page

- [ ] The itch.io page is **Public**.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later."
- [ ] The game is on itch.io as a free download. No price or minimum payment is required.
  - FAQ: "For itch.io, make one free standalone ZIP the only upload hosted directly on your itch.io game page." FAQ: "On itch.io, publish the jam ZIP as your free main download. The scanner cannot accept files marked as demo uploads."
- [ ] The Windows x86_64 ZIP uploaded to itch.io is the exact tested ZIP. Compare its identity or download it again and compare its SHA-256.
  - FAQ: "With your permission, the scanner downloads the ZIP from itch.io, checks the pinned file, records its SHA-256 fingerprint, scans for threats and periodically checks for changes." FAQ: "Leave the reviewed ZIP unchanged."
- [ ] The upload is marked as a Windows download, and it can be downloaded from the public page.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later." FAQ: "On itch.io, publish the jam ZIP as your free main download. The scanner cannot accept files marked as demo uploads."
  - The Windows upload tag is a team procedure.
- [ ] The Windows ZIP is the only upload on the itch.io page. **Team choice:** release only a Windows PC build for this entry.
  - FAQ: "For itch.io, make one free standalone ZIP the only upload hosted directly on your itch.io game page." FAQ: "Target a Windows PC or web browser."
- [ ] Publish the page and open it while signed out or in a private window. The page is accessible and the game downloads at no cost.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later." FAQ: "For itch.io, make one free standalone ZIP the only upload hosted directly on your itch.io game page."
- [ ] Required credits and license attributions appear on the page or in the game, as those licenses require.
  - FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets."

## Submission

- [ ] The suggested internal freeze has been observed, or any change after the freeze is recorded and retested.
- [ ] The final Windows build checklist and this compliance checklist are complete for the submitted build.
- [ ] Submit the entry through **My entry** on **joinaigamejam.com** by **Jan 28, 2027, 11:59 PM Central** (**Jan 29, 2027, 12:59 AM Eastern**).
  - FAQ: "Once submissions open, link your accounts, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central."
- [ ] After submitting, add the jam verification code to the **public** itch.io description and check it in My entry.
  - FAQ: "For itch.io, link the publishing account and put the verification code from My entry in the public itch.io game description." FAQ: "Check it in My entry."
  - [UNCONFIRMED, ask #submission-support] Must the itch.io verification code be added after submission? Separate official page, Competition rules (https://joinaigamejam.com/#/rules) says: "After submitting, put the verification code in your public itch.io game description or complete the Spawn proof check above." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] After submitting, reopen My entry and confirm the submission is saved, with the correct itch.io page, trailer, cover, and description.
  - FAQ: "Once submissions open, link your accounts, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central." FAQ: "A cover image is required. A YouTube thumbnail counts." FAQ: "Organizers review the game, trailer and description before approval."
- [ ] Optional: Twitch is not required unless the team enters the gifted-sub award. Only if entering that award, register an eligible channel in My entry when submitting. Otherwise mark N/A.
  - FAQ: "Twitch is optional for creators unless registering a Twitch channel for the gifted-sub award." FAQ: "Register separately when submitting if you want to compete for gifted subscriptions."
- [ ] Save a dated screenshot or other confirmation of the successful submission in the work record.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."

- Submitted at (actual time and zone):
- Confirmation saved at:
