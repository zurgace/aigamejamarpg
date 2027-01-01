# Jam compliance checklist

> Written Jan 1, 2027, and updated the same day against the official joinaigamejam.com FAQ and rules. Use this throughout development and again on the final submission.

- Tester:
- Review date (actual):
- Branch and commit:
- Result / open issues:

**Deadline:** submit by **Jan 28, 2027, 11:59 PM Central**, which is **Jan 29, 2027, 12:59 AM Eastern**.

**Suggested internal schedule** (team target, not a jam rule):

- **Jan 25, 2027:** feature freeze; only fixes after this.
- **Jan 26, 2027:** content freeze and final release candidate.
- **Jan 27, 2027:** complete the timed run, compliance review, and submission draft.
- **Jan 28, 2027:** submit early in the day, keeping the rest of the day for unexpected problems.

Before submitting, read the current rules on joinaigamejam.com and record any requirement that this checklist does not cover. This checklist does not add jam rules of its own.

## AI tools and licensed assets

- [ ] `AI_DISCLOSURE.md` is filled in and contains no placeholder text for tools or assets that were actually used.
- [ ] Every AI coding or writing tool used for the entry is listed. Check for Cursor, Grok Build, Grok Bot, Claude Code, Gemini, local LLMs, and any other agent or model used by either team member.
- [ ] Every image generation tool is listed, including Anima and FLUX Klein run through stable-diffusion.cpp, if used.
- [ ] Every 3D generation, rigging, or animation AI tool is listed, if used.
- [ ] Every AI audio, music, or voice tool is listed, if used. If no voice tools were used, there is no need to list unused ones.
- [ ] Each AI entry states the tool and model name, what it was used for, its source, and its license or applicable terms.
- [ ] Every licensed third-party asset is listed: code, libraries, fonts, models, animations, textures, music, sound effects, and anything used in the trailer or cover. Each entry includes usage, source, and license.
- [ ] Compare `AI_DISCLOSURE.md` against `concept-art/`, the Unity `Assets/` folder, and `Packages/manifest.json`. Every asset and dependency that needs disclosure has a matching entry.
- [ ] Open the source and license for each licensed asset. The license allows inclusion in a free downloadable game, and any required attribution is included where the license requires it.
- [ ] No license field is left blank, "unknown", or "TBD".
- [ ] Do a final disclosure update on the release commit so tools and assets added near the deadline are included.
- [ ] Paste the final `AI_DISCLOSURE.md` content into the private **My entry** form on joinaigamejam.com. Repository, store, and Steam links, and the AI disclosure, go only in that private form.

## Dated work records

- [ ] A work record exists with dated entries starting **Jan 1, 2027**, and each day's work is recorded on the day it happened.
- [ ] Each entry says what changed, who or which tool did it, and the relevant commit, asset, or build.
- [ ] No commit, work record, or asset record is backdated. No pre-jam work has been relabeled, renamed, or moved to appear as if it was made during the jam.
- [ ] Check `git log --format='%h %ad %cd %s' --date=iso` on the release branch. Author and commit dates for jam work are on or after Jan 1, 2027, and any unusual date has an honest explanation in the work record.
- [ ] If an earlier record needs correction, add a new dated entry explaining the correction instead of rewriting the original date.
- [ ] Keep screenshots, build records, and generation notes with their actual dates.

## Pre-jam Dec 31, 2026 style-test art

The Dec 31, 2026 style-test art was under `concept-art/style-tests/2026-12-31/` and was removed in commit `4787640` (PR #3). It remains in git history, and older branches or older copies may still contain it.

- [ ] `git ls-tree -r --name-only HEAD` on the release branch and on `main` shows nothing under `concept-art/style-tests/2026-12-31/`.
- [ ] Before merging or cherry-picking from `claude-mode`, `google-mode`, `grunt-mode`, or `the-nose-branch`, inspect the diff for added or restored copies of the Dec 31 art.
- [ ] Compare every image and other binary asset in the release branch, using file hashes, against the files removed in `4787640`. No identical copy exists under another name or folder.
- [ ] Visually check shipped art, the trailer, and the cover for edited or derived versions of the Dec 31 images, such as cropped, recolored, or upscaled copies.
- [ ] Review the Unity build's included assets and the final ZIP or Unity asset report to confirm none of the Dec 31 art was packed into the game.
- [ ] New art is supported by records dated Jan 1, 2027 or later.

To list the removed files and their git blob hashes:

```sh
git ls-tree -r 4787640^ -- concept-art/style-tests/2026-12-31
```

## Likeness and original content

- [ ] Review every character, portrait, texture, and animation in the game. None uses the likeness of a real person.
- [ ] Review generation prompts and reference images for characters. None asks for a real person's face, name, or likeness, and reference photos of real people were not used to create shipped characters.
- [ ] Listen to every voice line, vocal sample, and sound that resembles speech. None uses or imitates a real person's voice.
- [ ] Review the game, concept art used in promotion, trailer, cover, and description. None contains copyrighted characters from other works, or characters modeled closely enough on them to be recognizable.
- [ ] Check that character names, logos, and UI text do not copy those of copyrighted characters or franchises.

## Trailer, cover, and description

Check the trailer (including spoken and on-screen text), the cover image, and the itch.io and jam description text, including screenshots used as promotional material.

- [ ] The trailer contains no QR code.
- [ ] The trailer contains no download link or spoken or written instruction directing viewers to a download URL.
- [ ] The trailer contains no request to playtest.
- [ ] The cover contains no QR code, download link, or playtest request.
- [ ] The description contains no QR code, download link, or playtest request.
> **Incorrect team-plan note:** `docs/team-plan.md` describes the trailer as 60 seconds or longer. That is wrong: the official maximum is **60 seconds** in total, including titles and credits.

- [ ] The full trailer, hosted on YouTube or Vimeo, is **60 seconds or less**, including titles and credits.
- [ ] The trailer contains **at least 30 seconds of unedited gameplay**, in one clip or several unedited clips, for example two 15-second clips. Logos and credits are separate from those clips.
- [ ] The public description, trailer, cover, thumbnails, and end cards contain no URLs, download directions, or playtest asks.
- [ ] Watch and listen to the final exported trailer from beginning to end, including the end card, to catch anything added during editing.

## Full playthrough

The jam minimum is **15 minutes** of gameplay with a clear beginning and ending. The team's internal target is a **30+ minute** run with a clear beginning and ending, above the 15-minute jam minimum.


- [ ] Play the final release candidate from its beginning to its ending and record the entire run.
- [ ] The recording shows a clear beginning, where a new player starts the game and learns what to do.
- [ ] The recording shows a clear ending, where the game presents a recognizable conclusion.
- [ ] The recording shows at least the jam minimum of **15 minutes** of gameplay.
- [ ] The recording meets the team's internal target of **30+ minutes** of gameplay. Record the start and end timestamps and the total duration below. Do not count time spent idle, paused, or away from the game.
- [ ] The run reaches the ending without using debug commands, skipping required content, or encountering a blocking bug.
- [ ] Save the recording with the date, build commit, and ZIP SHA-256. If later changes alter levels, combat, or pacing, repeat the timed run on the new build.

- Recording file:
- Commit:
- Start time:
- End time:
- Total gameplay time:

## itch.io page

- [ ] The itch.io page is **Public**.
- [ ] The game is on itch.io as a free download. No price or minimum payment is required.
- [ ] The Windows x86_64 ZIP uploaded to itch.io is the exact tested ZIP. Compare its identity or download it again and compare its SHA-256.
- [ ] The upload is marked as a Windows download, and it can be downloaded from the public page.
- [ ] The Windows ZIP is the only upload on the itch.io page, and Windows PC is the only platform selected for this entry.
- [ ] Publish the page and open it while signed out or in a private window. The page is accessible and the game downloads at no cost.
- [ ] Required credits and license attributions appear on the page or in the game, as those licenses require.

## Submission

- [ ] The suggested internal freeze has been observed, or any change after the freeze is recorded and retested.
- [ ] The final Windows build checklist and this compliance checklist are complete for the submitted build.
- [ ] Submit the entry through **My entry** on **joinaigamejam.com** by **Jan 28, 2027, 11:59 PM Central** (**Jan 29, 2027, 12:59 AM Eastern**).
- [ ] After submitting, add the jam verification code to the **public** itch.io description and check it in My entry.
- [ ] After submitting, reopen My entry and confirm the submission is saved, with the correct itch.io page, trailer, cover, and description.
- [ ] Optional: Twitch is not required unless the team enters the gifted-sub award. Only if entering that award, register an eligible channel in My entry when submitting. Otherwise mark N/A.
- [ ] Save a dated screenshot or other confirmation of the successful submission in the work record.

- Submitted at (actual time and zone):
- Confirmation saved at:
