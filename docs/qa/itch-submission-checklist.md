# itch.io submission checklist

Sourcing, Jan 1, 2027: FAQ quotes come from https://joinaigamejam.com/#/faq. Items marked [UNCONFIRMED, ask #submission-support] are not confirmed by the FAQ. Team targets and internal testing, build, and record-keeping procedures are team choices, not jam rules.

> **Drafted Jan 1, 2027.** Internal team checklist; do not copy it onto the public page.

Related checklists: [Windows build checklist](docs/qa/windows-build-checklist.md), [jam compliance checklist](docs/qa/jam-compliance-checklist.md), [first-open smoke test](docs/qa/smoke-test-first-open.md), and [trailer compliance checklist](trailer-compliance-checklist.md). Page text: [itch.io page copy skeleton](itch-page-copy-skeleton.md).

Checked against the official joinaigamejam.com FAQ and rules on Jan 1, 2027. Recheck them before submitting.

- Reviewer:
- Review date (actual):
- Release version and commit:

> **Incorrect team-plan note:** `docs/team-plan.md` describes the trailer as 60 seconds or longer. That is wrong: the official maximum is **60 seconds** in total, including titles and credits.
>
> FAQ: "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less."
>
> Update: on claude-mode, commit 62d2ac4 already changed docs/team-plan.md to “60 seconds or less gameplay trailer”.

## Schedule

- **Jan 26, 2027:** internal freeze (**team target**, not a jam rule). Lock the release candidate, ZIP, page copy, cover, screenshots, trailer, and disclosure. If anything changes afterward, record the change on the day it happens and retest it.
- **Deadline:** submit by **Jan 28, 2027, 11:59 PM Central** (**Jan 29, 2027, 12:59 AM Eastern**). Prefer submitting on Jan 28 early in the day, as suggested in the jam compliance checklist, and finish the post-submission verification before the deadline.
  - FAQ: "When submissions open, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central."
  - Submitting early and finishing verification before the deadline are team targets.

## Pricing and page type

- [ ] The finished Windows build passes the Windows build checklist. The jam compliance checklist is complete for the same release.
- [ ] Create the page under the itch.io account that the team representative will link in My entry. The game is classified as a game project.
  - FAQ: "For itch.io entries only, the submitter links the publishing account." FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later."
- [ ] Pricing is set to **No payments** (free). There is no paid price, minimum price, required donation, or paywall on the game or any file.
  - FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page." FAQ: "On itch.io, publish the jam ZIP as your free main download. The scanner cannot accept files marked as demo uploads."
- [ ] **Kind of project** is **Downloadable**. **Team choice:** this entry uses only the Windows PC platform. In My entry, select the Windows PC platform for review.
  - FAQ: "Target a Windows PC or web browser." FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."
- [ ] A signed-out visitor can download the game at no cost.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later." FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."

## Windows ZIP

- [ ] Upload exactly **one free standalone Windows ZIP** directly to itch.io. It is the only upload on the page. Remove previous uploads, demos, and external file links before submitting. Do not mark the file as a demo; the jam scanner does not accept demo uploads.
  - FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page." FAQ: "No passwords, nested archives, disk images or file links." FAQ: "On itch.io, publish the jam ZIP as your free main download. The scanner cannot accept files marked as demo uploads."
- [ ] The ZIP is at most **512 MiB** compressed (536,870,912 bytes) and **2 GiB** unpacked (2,147,483,648 bytes).
  - FAQ: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined."
- [ ] The ZIP holds at most **10,000 files and explicitly listed folders combined**. Count: files ______ + folder entries stored in the ZIP ______ = ______ (limit 10,000). Count script below.
  - FAQ: "An itch.io ZIP can contain up to 10,000 files and explicitly listed folders combined. A folder that appears only in a file path adds nothing to the count. For example, 9,999 files plus one separately listed folder reach the limit."
  - FAQ: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined." FAQ: "The jam scanner enforces these limits even if your itch.io account allows a larger upload."
  - Competition rules, itch.io packaging: "Use stored or Deflate compression with up to 10,000 files and explicitly listed folders combined, 512 MiB per file and 200× expansion per file and overall."
  - Estimate only, not measured: no Unity Windows build of this project exists on the box yet. A Unity 6 Windows Mono build of a project this size (14 scenes in the repo, 27 non-meta files under `Assets/_Game/Resources/`, no `StreamingAssets/`) is typically a few hundred files plus a few dozen explicitly listed folders, mostly `MonoBleedingEdge/` and `<Game>_Data/Managed/`. That is far below 10,000. Resources and scene assets are packed into `.assets` files, not stored one file per asset. Measure the real ZIP with the count script before submitting.
- [ ] The ZIP contains no nested archives or disk images. Use the packaging checks in the Windows build checklist.
  - FAQ: "No passwords, nested archives, disk images or file links." FAQ: "The scanner does not reject those extensions alone. It also checks file contents. A nested archive or disk image can put a build on hold, even inside an engine export."
- [ ] Also check the additional limits published by the jam: at most 10,000 files and explicitly listed folders combined, 512 MiB per file, stored or Deflate compression only, and no more than 200× expansion per file or overall. The ZIP is not password-protected.
  - FAQ: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined. The jam scanner enforces these limits even if your itch.io account allows a larger upload. Use stored or Deflate. Up to 200× expansion per file and overall. No passwords, nested archives, disk images or file links."
- [ ] Tag the upload as **Windows**, and do not tag it for platforms it does not support. The display name includes the release version.
  - Team procedure.
- [ ] The extracted game starts without a bundled installer or a separate login. **Team target:** it also starts without the player installing extra software or separate runtimes.
  - FAQ: "Provide a way to play without a VR headset, webcam, bundled runtime installer or separate login. Include minimum specs, controls and setup instructions." FAQ: "Provide a way to play the game without a bundled installer, webcam, VR headset or separate login."
  - [UNCONFIRMED, ask #submission-support] Must the extracted game run without the player installing any extra software or runtime? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "The game must work without installing extra software, including runtimes." **Coordinator decision needed:** this is not an FAQ quote.

### Live download test

- [ ] Open the live page while signed out or in a private window and download the Windows ZIP from that page.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later." FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."
- [ ] Compare the SHA-256 of the downloaded ZIP with the tested local ZIP.
  - FAQ: "With your permission, the scanner downloads the ZIP from itch.io, checks the pinned file, records its SHA-256 fingerprint, scans for threats and periodically checks for changes."
- [ ] Extract the downloaded ZIP into a new, empty folder on Windows. Disconnect networking, launch the game, start a new game, play through a scene transition, save or reach a checkpoint, quit, and relaunch offline.
  - FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."
  - Testing with networking disabled is a team procedure.
- [ ] Repeat this test if the uploaded ZIP changes.
  - FAQ: "Keep the ZIP unchanged."

| Field | Record |
|---|---|
| Uploaded filename | |
| Compressed / unpacked size | |
| Local SHA-256 | |
| Downloaded SHA-256 | |
| Live test date, tester, and Windows version | |

## Cover image and screenshots

- [ ] The cover image is **630 × 500** pixels, itch.io's recommended size. The title remains readable as a small thumbnail.
  - FAQ: "A cover image is required. A YouTube thumbnail counts."
  - The pixel dimensions are presented as itch.io’s recommendation, not a jam rule.
- [ ] Upload screenshots from the actual game. itch.io recommends 3 to 5 screenshots; they can be any size. Label any concept art as concept art, or leave it off.
- [ ] The cover and screenshots contain **no QR codes, download links, download directions, other offsite directions, or playtest requests**. **Team policy:** also keep every other URL out of these images, the banner, embedded images, captions, and alt text. Check the image itself at full resolution, including small text and in-game signs.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
  - [UNCONFIRMED, ask #submission-support] Are all URLs prohibited on covers and screenshots? Do the promotional restrictions also apply to banners, image captions, and alt text?
- [ ] A separate cover or thumbnail used for the jam entry or trailer passes the same check. 
  - FAQ: "A cover image is required. A YouTube thumbnail counts." FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
  - [UNCONFIRMED, ask #submission-support] Does the jam automatically use the YouTube thumbnail if no separate cover is supplied? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "A cover image (the YouTube thumbnail can be used automatically) and a YouTube or Vimeo trailer lasting no more than 60 seconds, including at least 30 seconds of unedited gameplay in total." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] Every image passes the pre-jam art, likeness, original-content, and disclosure checks in the jam compliance checklist.
  - FAQ: "Set aside earlier game design documents (GDDs), puzzle layouts, implementation prompts and AI mockups." FAQ: "Create an original character inspired by Asmongold without using his name, likeness, voice or trademarks. That includes recognizable AI lookalikes and voice clones." FAQ: "Obtain permission for any other real person you include." FAQ: "A discontinued title is not permission to use its code, characters, maps, music, branding or other material. You need the rights to everything you include." FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."

## Description

- [ ] Finalize the page copy skeleton and remove all drafting notes and placeholders before publishing.
- [ ] The short description, full description, and the description entered in My entry contain **no QR codes, download links, offsite directions, or playtest requests**. **Team policy:** keep every URL out of these fields and out of credits and image captions. Look for clickable links, bare domain names, and written directions to another site.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Keep game and store pages in the private entry form."
  - [UNCONFIRMED, ask #submission-support] Are all URLs prohibited in descriptions? Do the same restrictions apply to credits and image captions?
- [ ] **Team policy:** also check pinned devlogs, theme text, and other visible page extras. The description contains no offsite directions; the trailer contains no invitations to send a direct message.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."
  - [UNCONFIRMED, ask #submission-support] Do the same promotional restrictions apply to pinned devlogs and other itch.io page extras, and are direct-message invitations prohibited in the description as well as the trailer? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Keep QR codes, offsite directions and requests to DM for a build out of trailers, descriptions, thumbnails, cover art, overlays and end cards." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] The description lists minimum specs, controls, and setup instructions, which the jam asks for.
  - FAQ: "Include minimum specs, controls and setup instructions."
  - Including this information in the itch.io description is a team choice; the FAQ does not specify where it must appear.
- [ ] After submission, put the jam verification code from My entry in the public itch.io description. Never publish private team codes or sign-in details.
  - FAQ: "For itch.io, link the publishing account and put the verification code from My entry in the public itch.io game description." FAQ: "Never post sign-in codes or team codes."
  - [UNCONFIRMED, ask #submission-support] Must the itch.io verification code be added after submission? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "After submitting, put the verification code in your public itch.io game description or complete the Spawn proof check above." **Coordinator decision needed:** this is not an FAQ quote.

## Genre, tags, and AI disclosure

- [ ] Set a relevant genre, for example Action or Role Playing, whichever best describes the third-person action RPG. Record the choice: ______.
- [ ] Add relevant tags, preferring itch.io's suggestions, up to 10. Candidate tags, to confirm against the final build: action, RPG, anime, 3D platformer, singleplayer. Record the final tags: ______.
- [ ] Game and store pages, including Steam links, are entered in the private My entry form on joinaigamejam.com. **Team policy:** enter AI disclosures there too, and keep repository links, all store links, and AI_DISCLOSURE.md out of the public description, trailer, cover, end cards, and the itch.io page’s extra links.
  - FAQ: "You may add matching Steam, Epic Games Store and GOG product pages to either entry. Keep these links in the private entry form." FAQ: "Keep game and store pages in the private entry form." FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."
  - [UNCONFIRMED, ask #submission-support] Must repository links and the AI disclosure appear only in the private My entry form? Separate official page, Privacy (https://joinaigamejam.com/#/privacy): "Approved titles, credits, descriptions, cover art, trailers and disclosures can be public. Keep personal information out of public fields." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] **Required team step:** on the itch.io edit page, set itch's own **AI generation disclosure** setting to match `AI_DISCLOSURE.md`. Mark every category of AI-generated content the game uses (for example graphics, sound, text, code) and leave unused categories unmarked. This is a page setting, not description text. Recheck it whenever AI_DISCLOSURE.md changes.
  - This is a team step using itch.io’s own setting, not a jam FAQ requirement.
- [ ] **Team procedure:** paste the final `AI_DISCLOSURE.md` content into the disclosure field of the My entry form on joinaigamejam.com. If the form separates tools into fields, transfer every tool and its use into those fields and make sure nothing is omitted.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "Correct omissions in My entry before the deadline."
- [ ] In My entry, select every AI tool used and describe its use, including tools used for cover images and the trailer. Choose Other for any tool not listed.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "Choose Other for unlisted tools or None if you used no AI."
  - [UNCONFIRMED, ask #submission-support] Is the jam entry form in My entry the place where the initial AI disclosure is entered? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Asset and AI disclosures, plus your channel link if entering the creator award." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] The pasted disclosure contains no personal or private information.
  - [UNCONFIRMED, ask #submission-support] Can approved disclosures become public? Separate official page, Privacy (https://joinaigamejam.com/#/privacy): "Approved titles, credits, descriptions, cover art, trailers and disclosures can be public. Keep personal information out of public fields." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] Enter the public itch.io game page and the YouTube or Vimeo trailer address in the designated URL fields of My entry.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later." FAQ: "Keep game and store pages in the private entry form." FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."
  - [UNCONFIRMED, ask #submission-support] Must the game page and trailer address be entered in designated URL fields? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Title, developer or team name, team credits and a private contact. Keep links in the designated URL fields." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] Required third-party credits and license attributions are included as their licenses require, in the game itself where possible, without adding links to public promotional material.
  - FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets." FAQ: "You need the rights to everything you include." FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
  - Putting credits in the game itself is a team preference.

## Visibility and access

- [ ] Set visibility to **Public**. Do not leave the page as Draft or set it to Restricted.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later."
- [ ] Open the page while signed out. It is visible, the game is free, and access does not require a password, download key, or separate login.
  - FAQ: "Use a public itch.io or Spawn game page dated January 1, 2027 or later." FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page." FAQ: "Provide a way to play the game without a bundled installer, webcam, VR headset or separate login." FAQ: "No passwords, nested archives, disk images or file links."
  - Checking access to the page as a signed-out visitor is a team test.
- [ ] Keep the game free and the page accessible throughout the event.
  - FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."
  - [UNCONFIRMED, ask #submission-support] Must every entry remain free, and must the public page remain accessible, throughout the event? The FAQ states this duration explicitly only for demos: "A demo must itself be a new, self-contained game with at least 15 minutes of gameplay, a clear beginning and ending, and a free playable build throughout the event." Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Keep the game free to play throughout the event, without a purchase or paid subscription." **Coordinator decision needed:** this is not an FAQ quote.

## Optional gifted-sub award

- [ ] Optional: Twitch is not required for the main entry. Only if the team wants to enter the gifted-sub award, register one established Twitch, Kick, or YouTube livestreaming channel that a team member owns when submitting. The channel needs at least 500 followers or subscribers and must be able to receive gifted subscriptions. Leave the channel field blank to enter for cash prizes only; mark this item N/A if the team does not enter the award.
  - FAQ: "Twitch is optional for creators unless registering a Twitch channel for the gifted-sub award." FAQ: "For the 5,000 gifted subscriptions award, register one established Twitch, Kick or YouTube livestreaming channel you own when you submit. It needs at least 500 followers (subscribers on YouTube) and must be able to receive gifted subscriptions." FAQ: "Leave the channel blank to enter for cash only."

## Final submission and record

- [ ] The game meets the jam minimum of **15 minutes** of gameplay with a clear beginning and ending. The team's internal target is higher: a **30+ minute** run with a clear beginning and ending. See the full playthrough section of the jam compliance checklist.
  - FAQ: "Provide at least 15 minutes of gameplay with a clear start and finish." FAQ: "The same 15 minutes of gameplay and clear beginning and ending apply to single-player and multiplayer games, including MMOs."
- [ ] The trailer compliance checklist is signed off. **Team target:** the trailer was recorded from the submitted build or from a build confirmed to match it.
  - FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."
- [ ] Both team members, REX MODE (REX MODE) and Elf (The Nose Knows), have confirmed the team. The roster locks on first submission.
  - FAQ: "When entries open, one representative creates a private code for each teammate in My entry. Each teammate signs in with Discord and personally confirms age and the terms before submission." FAQ: "Only the representative submits and, for itch.io entries, links the publishing account. The roster locks on first submission."
- [ ] The team representative links the itch.io publishing account in **My entry** on **joinaigamejam.com**.
  - FAQ: "Only the representative submits and, for itch.io entries, links the publishing account. The roster locks on first submission."
- [ ] Submit through **My entry** by **Jan 28, 2027, 11:59 PM Central** (**Jan 29, 2027, 12:59 AM Eastern**). Saving a draft does not submit an entry.
  - FAQ: "When submissions open, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central." FAQ: "It doesn’t reserve a spot, submit, scan or validate your game."
- [ ] After submitting, add the jam verification code to the **public** itch.io description, then reopen My entry to check the verification. Recheck that the public description is still compliant.
  - FAQ: "For itch.io, link the publishing account and put the verification code from My entry in the public itch.io game description." FAQ: "Check it in My entry." FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
  - [UNCONFIRMED, ask #submission-support] Must the itch.io verification code be added after submission? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "After submitting, put the verification code in your public itch.io game description or complete the Spawn proof check above." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] Reopen My entry and confirm the saved entry shows the correct game, trailer, cover, description, and disclosures. Check that the ZIP scan has no unresolved hold and that its fingerprint, if shown, matches the tested ZIP.
  - FAQ: "Organizers review the game, trailer and description before approval." FAQ: "With your permission, the scanner downloads the ZIP from itch.io, checks the pinned file, records its SHA-256 fingerprint, scans for threats and periodically checks for changes."
- [ ] Take a **confirmation screenshot** of the submitted entry showing its status and the submitted title. If any update follows, take a new screenshot of the final version.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files privately as you work."
- [ ] Add a **dated record** to that day's work log with the actual submission time. Never backdate it. Keep confirmation screenshots private if they show personal information, and do not publish private team codes.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files privately as you work." FAQ: "Leave repository links, download links and files out of chat." FAQ: "Never post sign-in codes or team codes."
  - The daily work-log procedure and prohibition on backdating are team procedures.
- [ ] Leave the submitted ZIP unchanged. Before the deadline, edit only the same game; resubmit a new itch.io ZIP for scanning and recheck the scan. After the deadline, contact the Administrator privately before changing anything.
  - FAQ: "Keep the ZIP unchanged." FAQ: "Edit the same game in My entry by January 28 at 11:59 PM Central. The first submission locks your team, project and listings. Resubmit a new itch.io ZIP for scanning or repeat Spawn proof and review after edits. After the deadline, contact the Administrator privately before changing anything."

| Field | Record |
|---|---|
| Submitted by | |
| Submitted at (actual time and time zone) | |
| Release version and commit | |
| ZIP SHA-256 | |
| Verification completed (actual time) | |
| Confirmation screenshot location | |
| Dated work-log entry | |
