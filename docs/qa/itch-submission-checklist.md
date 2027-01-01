# itch.io submission checklist

> **Drafted Jan 1, 2027.** Internal team checklist; do not copy it onto the public page.

Related checklists: [Windows build checklist](docs/qa/windows-build-checklist.md), [jam compliance checklist](docs/qa/jam-compliance-checklist.md), [first-open smoke test](docs/qa/smoke-test-first-open.md), and [trailer compliance checklist](trailer-compliance-checklist.md). Page text: [itch.io page copy skeleton](itch-page-copy-skeleton.md).

Checked against the official joinaigamejam.com FAQ and rules on Jan 1, 2027. Recheck them before submitting.

- Reviewer:
- Review date (actual):
- Release version and commit:

> **Incorrect team-plan note:** `docs/team-plan.md` describes the trailer as 60 seconds or longer. That is wrong: the official maximum is **60 seconds** in total, including titles and credits.

## Schedule

- **Jan 26, 2027:** internal freeze. Lock the release candidate, ZIP, page copy, cover, screenshots, trailer, and disclosure. If anything changes afterward, record the change on the day it happens and retest it.
- **Deadline:** submit by **Jan 28, 2027, 11:59 PM Central** (**Jan 29, 2027, 12:59 AM Eastern**). Prefer submitting on Jan 28 early in the day, as suggested in the jam compliance checklist, and finish the post-submission verification before the deadline.

## Pricing and page type

- [ ] The finished Windows build passes the Windows build checklist. The jam compliance checklist is complete for the same release.
- [ ] Create the page under the itch.io account that the team representative will link in My entry. The game is classified as a game project.
- [ ] Pricing is set to **No payments** (free). There is no paid price, minimum price, required donation, or paywall on the game or any file.
- [ ] **Kind of project** is **Downloadable**. This entry uses only one platform: the Windows PC ZIP. In My entry, select the Windows PC platform for review.
- [ ] A signed-out visitor can download the game at no cost.

## Windows ZIP

- [ ] Upload exactly **one free standalone Windows ZIP** directly to itch.io. It is the only upload on the page. Remove previous uploads, demos, and external file links before submitting. Do not mark the file as a demo; the jam scanner does not accept demo uploads.
- [ ] The ZIP is at most **512 MiB** compressed (536,870,912 bytes) and **2 GiB** unpacked (2,147,483,648 bytes).
- [ ] The ZIP contains no nested archives or disk images. Use the packaging checks in the Windows build checklist.
- [ ] Also check the additional limits published by the jam: at most 10,000 entries, 512 MiB per file, stored or Deflate compression only, and no more than 200× expansion per file or overall. The ZIP is not password-protected.
- [ ] Tag the upload as **Windows**, and do not tag it for platforms it does not support. The display name includes the release version.
- [ ] The extracted game starts without extra software, separate runtimes, or a separate login, as required by the jam.

### Live download test

- [ ] Open the live page while signed out or in a private window and download the Windows ZIP from that page.
- [ ] Compare the SHA-256 of the downloaded ZIP with the tested local ZIP.
- [ ] Extract the downloaded ZIP into a new, empty folder on Windows. Disconnect networking, launch the game, start a new game, play through a scene transition, save or reach a checkpoint, quit, and relaunch offline.
- [ ] Repeat this test if the uploaded ZIP changes.

| Field | Record |
|---|---|
| Uploaded filename | |
| Compressed / unpacked size | |
| Local SHA-256 | |
| Downloaded SHA-256 | |
| Live test date, tester, and Windows version | |

## Cover image and screenshots

- [ ] The cover image is **630 × 500** pixels, itch.io's recommended size. The title remains readable as a small thumbnail.
- [ ] Upload screenshots from the actual game. itch.io recommends 3 to 5 screenshots; they can be any size. Label any concept art as concept art, or leave it off.
- [ ] The cover, screenshots, banner, embedded images, and their captions and alt text contain **no QR codes, URLs, download links or download directions, or playtest requests**. Check the image itself at full resolution, including small text and in-game signs.
- [ ] A separate cover or thumbnail used for the jam entry or trailer passes the same check. The jam may use the YouTube thumbnail if no separate cover is supplied.
- [ ] Every image passes the pre-jam art, likeness, original-content, and disclosure checks in the jam compliance checklist.

## Description

- [ ] Finalize the page copy skeleton and remove all drafting notes and placeholders before publishing.
- [ ] The short description, full description, credits, image captions, and the description entered in My entry contain **no QR codes, URLs, download links, or playtest requests**. Look for clickable links, bare domain names, and written directions to another site.
- [ ] Also check pinned devlogs, theme text, and other visible page extras. The jam rules also bar offsite directions and invitations to send a direct message to get the game.
- [ ] The description lists minimum specs, controls, and setup instructions, which the jam asks for.
- [ ] After submission, put the jam verification code from My entry in the public itch.io description. Never publish private team codes or sign-in details.

## Genre, tags, and AI disclosure

- [ ] Set a relevant genre, for example Action or Role Playing, whichever best describes the third-person action RPG. Record the choice: ______.
- [ ] Add relevant tags, preferring itch.io's suggestions, up to 10. Candidate tags, to confirm against the final build: action, RPG, anime, 3D platformer, singleplayer. Record the final tags: ______.
- [ ] Repository, store, and Steam links, and the AI_DISCLOSURE.md text or link, are entered **only in the private My entry form** on joinaigamejam.com. None appear in the public description, trailer, cover, or end cards, or in the itch.io page's extra links.
- [ ] **Required:** on the itch.io edit page, set itch's own **AI generation disclosure** setting to match `AI_DISCLOSURE.md`. Mark every category of AI-generated content the game uses (for example graphics, sound, text, code) and leave unused categories unmarked. This is a page setting, not description text. Recheck it whenever AI_DISCLOSURE.md changes.
- [ ] **Paste the final `AI_DISCLOSURE.md` content into the disclosure field of the My entry form** on joinaigamejam.com. If the form separates tools into fields, transfer every tool and its use into those fields and make sure nothing is omitted.
- [ ] In My entry, select every AI tool used and describe its use, including tools used for cover images and the trailer. Choose Other for any tool not listed.
- [ ] The jam's privacy notice says approved disclosures can become public, so the pasted disclosure contains no personal or private information.
- [ ] Enter the public itch.io game page and the YouTube or Vimeo trailer address in the designated URL fields of My entry.
- [ ] Required third-party credits and license attributions are included as their licenses require, in the game itself where possible, without adding links to public promotional material.

## Visibility and access

- [ ] Set visibility to **Public**. Do not leave the page as Draft or set it to Restricted.
- [ ] Open the page while signed out. It is visible, the game is free, and access does not require a password, download key, or separate login.
- [ ] Keep the game free and the page accessible throughout the event.

## Optional gifted-sub award

- [ ] Optional: Twitch is not required for the main entry. Only if the team wants to enter the gifted-sub award, register one established Twitch, Kick, or YouTube livestreaming channel that a team member owns when submitting. The channel needs at least 500 followers or subscribers and must be able to receive gifted subscriptions. Leave the channel field blank to enter for cash prizes only; mark this item N/A if the team does not enter the award.

## Final submission and record

- [ ] The game meets the jam minimum of **15 minutes** of gameplay with a clear beginning and ending. The team's internal target is higher: a **30+ minute** run with a clear beginning and ending. See the full playthrough section of the jam compliance checklist.
- [ ] The trailer compliance checklist is signed off, and the trailer was recorded from the submitted build or from a build confirmed to match it.
- [ ] Both team members, REX MODE (Peter) and Elf (The Nose Knows), have confirmed the team. The roster locks on first submission.
- [ ] The team representative links the itch.io publishing account in **My entry** on **joinaigamejam.com**.
- [ ] Submit through **My entry** by **Jan 28, 2027, 11:59 PM Central** (**Jan 29, 2027, 12:59 AM Eastern**). Saving a draft does not submit an entry.
- [ ] After submitting, add the jam verification code to the **public** itch.io description, then reopen My entry to check the verification. Recheck that the public description is still compliant.
- [ ] Reopen My entry and confirm the saved entry shows the correct game, trailer, cover, description, and disclosures. Check that the ZIP scan has no unresolved hold and that its fingerprint, if shown, matches the tested ZIP.
- [ ] Take a **confirmation screenshot** of the submitted entry showing its status and the submitted title. If any update follows, take a new screenshot of the final version.
- [ ] Add a **dated record** to that day's work log with the actual submission time. Never backdate it. Keep confirmation screenshots private if they show personal information, and do not publish private team codes.
- [ ] Leave the submitted ZIP unchanged. For any change before the deadline, save the same entry again and recheck the scan. After the deadline, contact the administrator before changing anything.

| Field | Record |
|---|---|
| Submitted by | |
| Submitted at (actual time and time zone) | |
| Release version and commit | |
| ZIP SHA-256 | |
| Verification completed (actual time) | |
| Confirmation screenshot location | |
| Dated work-log entry | |
