# Trailer compliance checklist

Sourcing, Jan 1, 2027: FAQ quotes come from https://joinaigamejam.com/#/faq. Items marked [UNCONFIRMED, ask #submission-support] are not confirmed by the FAQ. Team targets and internal testing, build, and record-keeping procedures are team choices, not jam rules.

> **Drafted Jan 1, 2027.** Use this for the final gameplay trailer and each unedited gameplay clip in it.

Related checklists: [jam compliance checklist](docs/qa/jam-compliance-checklist.md), [Windows build checklist](docs/qa/windows-build-checklist.md), and [itch.io submission checklist](itch-submission-checklist.md).

Checked against the official joinaigamejam.com FAQ and rules on Jan 1, 2027. The trailer must be hosted on **YouTube or Vimeo** and run **60 seconds or less** in total, including titles and credits. It must contain **at least 30 seconds of unedited gameplay**, which may be split across several unedited clips, for example two 15-second clips.

> FAQ: "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less." FAQ: "Several unedited gameplay clips can add up to at least 30 seconds. For example, you can use two unedited 15-second clips." FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."

> **Incorrect team-plan note:** `docs/team-plan.md` describes the trailer as 60 seconds or longer. That is wrong: the official maximum is **60 seconds** in total, including titles and credits.
>
> FAQ: "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less."
>
> Update: on claude-mode, commit 62d2ac4 already changed docs/team-plan.md to “60 seconds or less gameplay trailer”.

## Build and preparation

- [ ] **Team target:** the footage comes from the **actual submitted Windows build**, running as the game itself. It is not a concept image, an animation viewer, an AI-generated video, or a staged scene that players cannot reach.
  - FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."
  - [UNCONFIRMED, ask #submission-support] Must every part of the trailer show the actual submitted build, and which other types of footage may appear outside the unedited gameplay clips?
- [ ] Record the game version, full commit hash, and ZIP SHA-256 in the recording record below. The working tree used to build it was clean, or any local changes are documented.
- [ ] Prefer recording from the frozen release candidate. If the game changes after recording, compare the changes and record a new take if anything visible or audible differs.
- [ ] Decide how the capture is made and keep it to normal gameplay. Do not use debug commands, cheats, or god mode to show behavior that players cannot reproduce.
- [ ] Close desktop notifications and hide any personal information before recording. Disable the microphone unless original, cleared audio is intentionally recorded.
  - FAQ: "Keep passwords, private codes and other people’s private information off screen."
- [ ] **Team target:** record the submitted Windows game. Unity editor footage is not used.

## Unedited gameplay clips and length

- [ ] Each counted gameplay clip is **unedited**. **Team criteria:** within such a clip there are no cuts, skipped time, speed changes, or inserted footage.
  - FAQ: "Several unedited gameplay clips can add up to at least 30 seconds. For example, you can use two unedited 15-second clips."
  - [UNCONFIRMED, ask #submission-support] What edits, if any, are allowed within a clip counted as unedited gameplay, such as speed changes, overlays, or audio edits?
- [ ] The trailer may contain one gameplay clip or several, for example **two 15-second clips**. Cuts between separate clips are allowed.
  - FAQ: "Several unedited gameplay clips can add up to at least 30 seconds. For example, you can use two unedited 15-second clips."
- [ ] Keep every original recording file unchanged. Compare each exported gameplay clip with its original recording, including audio, to confirm that the content is the same.
- [ ] For each clip, record its start and end timestamps in the original file and in the final trailer. The durations should match. Log any trimming of material before or after the clip.
- [ ] Check each recording's frame timestamps for gaps, jumps, or repeated segments, and watch every clip rather than relying only on metadata.
  - Team procedure for checking recordings.
- [ ] The unedited gameplay clips add up to **at least 30 seconds**. Do not count titles, logos, credits, or transitions toward this total. Make sure encoding or rounding does not leave the usable gameplay under 30 seconds.
  - FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips." FAQ: "Keep logos and credits separate from the unedited gameplay clips."
  - Excluding titles and transitions from the count, beyond logos and credits, is a team procedure.
- [ ] Keep **logos and credits separate** from the unedited gameplay clips, with no logo or credit overlay covering those clips.
  - FAQ: "Keep logos and credits separate from the unedited gameplay clips."
- [ ] The **entire trailer is 60 seconds or less**, including titles, logos, credits, and any end card. Measure the exported file and the uploaded video on YouTube or Vimeo.
  - FAQ: "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less."
- [ ] **Team procedure pending confirmation:** play the embedded video in My entry to detect its length, and enter the unedited gameplay time in whole seconds.
  - [UNCONFIRMED, ask #submission-support] Should the team play the embedded video in My entry to detect its length and enter the unedited gameplay time in whole seconds? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Play the embedded video to detect its length. Enter the unedited gameplay time in whole seconds." **Coordinator decision needed:** this is not an FAQ quote.

| Clip | Original recording and SHA-256 | Start–end in original | Start–end in final trailer | Duration |
|---|---|---|---|---|
| 1 | | | | |
| 2 (if used) | | | | |
| 3 (if used) | | | | |
| **Total unedited gameplay** | | | | |

Inspect a file on Linux with:

```sh
ffprobe -v error -show_entries format=filename,format_name,duration,size:format_tags=creation_time:stream=codec_type,codec_name,width,height,r_frame_rate,avg_frame_rate,start_time,duration,nb_frames -of default=noprint_wrappers=1 trailer.mp4
sha256sum trailer.mp4
```

Metadata alone cannot prove that a video is uncut. Retain every original recording as evidence.

## Promotional content

- [ ] There are **no QR codes, URLs, download links, download directions, or playtest asks** anywhere in the video footage, spoken audio, subtitles, added on-screen text, end card, thumbnail, or video description.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."
  - [UNCONFIRMED, ask #submission-support] Do the trailer restrictions also cover spoken audio, subtitles, and the video’s own YouTube or Vimeo description? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Keep both the trailer and its description free of download links, QR codes, external instructions and directions to download elsewhere." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] Check the video title, video description, tags, chapters, pinned comments, YouTube cards and end-screen elements, and any trailer text copied into My entry.
  - [UNCONFIRMED, ask #submission-support] Do the trailer restrictions apply to the video title, tags, chapters, pinned comments, YouTube cards, and trailer text entered in My entry?
- [ ] Check in-game HUD text, environmental signs, debug text, and watermarks, and step through brief frames where small text appears.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
- [ ] The trailer and its description avoid offsite directions, and the trailer avoids invitations to send a direct message. **Team policy:** avoid direct-message invitations in the description too.
  - FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."
  - [UNCONFIRMED, ask #submission-support] Are invitations to send a direct message prohibited in the description as well as in the trailer? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Keep QR codes, offsite directions and requests to DM for a build out of trailers, descriptions, thumbnails, cover art, overlays and end cards." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] Submit the trailer through My entry. Keep game and store pages in the private entry form. The trailer contains no URLs; the public description, trailer, cover, thumbnails, and end cards contain no download links, offsite directions, or playtest asks. **Team policy:** keep repository links and the AI disclosure only in My entry, and keep every URL out of the public description, cover, thumbnails, and end cards.
  - FAQ: "Once submissions open, link your accounts, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central." FAQ: "Keep game and store pages in the private entry form." FAQ: "You may add matching Steam, Epic Games Store and GOG product pages to either entry. Keep these links in the private entry form." FAQ: "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests." FAQ: "Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game."
  - [UNCONFIRMED, ask #submission-support] Must repository links and the AI disclosure appear only in the private My entry form, and are all URLs prohibited in the public description, cover, thumbnails, and end cards? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "Title, developer or team name, team credits and a private contact. Keep links in the designated URL fields." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] Watch and listen to the final uploaded video once more, from the first frame through the end card.

## People, characters, and audio

- [ ] No frame uses a **real person's likeness**, including recognizable AI lookalikes. No facecam, desktop avatar, or webcam image appears.
  - FAQ: "Create an original character inspired by Asmongold without using his name, likeness, voice or trademarks. That includes recognizable AI lookalikes and voice clones." FAQ: "Obtain permission for any other real person you include."
  - Avoiding every real person’s likeness, even with permission, is the team policy.
- [ ] No audio uses or imitates a **real person's voice**, including voice clones. This includes background conversation picked up by a microphone.
  - FAQ: "Create an original character inspired by Asmongold without using his name, likeness, voice or trademarks. That includes recognizable AI lookalikes and voice clones." FAQ: "Obtain permission for any other real person you include."
  - Avoiding every real person’s voice, even with permission, is the team policy.
- [ ] No **copyrighted characters** from other works appear, and no character is recognizable as one. No copyrighted music is used unless the team holds the necessary license.
  - FAQ: "A discontinued title is not permission to use its code, characters, maps, music, branding or other material. You need the rights to everything you include." FAQ: "Use names or artwork you have permission to show."
  - Excluding all copyrighted characters from other works is the team policy.
- [ ] Every **music track, sound effect, voice line, and ambience track** heard in the trailer is logged in `AI_DISCLOSURE.md` if AI was used, or is documented there as original or properly licensed. Each license covers use in both the game and the public trailer.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "You need the rights to everything you include." FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets."
  - The repository file used for these records is a team choice.
- [ ] Any AI tool used to create, edit, upscale, caption, or otherwise produce the trailer or its thumbnail is logged in `AI_DISCLOSURE.md`.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
- [ ] The trailer contains none of the Dec 31, 2026 pre-jam art or derivatives of it. See the jam compliance checklist.
  - FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI." FAQ: "You cannot continue, polish, reskin or remaster a pre-jam prototype or release."
  - [UNCONFIRMED, ask #submission-support] May trailer footage or art be derived from game-specific pre-jam art?
- [ ] The current sound files and any placeholder audio used in the recorded build are identified in the table below.

| Audio track | Source file or name | Origin | Disclosure or license record |
|---|---|---|---|
| Music | | | |
| Sound effects | | | |
| Voice / ambience | | | |
| Audio added after capture, if any | | | |

The existing `Assets/_Game/Audio/sfx/2027-01-01/` set contains 20 procedural placeholder sounds and is recorded in `AI_DISCLOSURE.md`. Music: **[TODO: confirm final music and its source]**.

## UI and HUD

- [ ] The UI and HUD are the ones players see in the submitted build.
  - Team quality checks for this section, not separate jam requirements stated in the FAQ.
- [ ] No debug overlays are visible: no console, profiler, FPS counter, bounding boxes, debug camera, recording-software watermark, or development-build watermark.
- [ ] Any debug-like overlay that remains is intentionally part of the submitted game. Record what it is and why it appears: ______.
- [ ] The gameplay is readable, with no unintended missing textures, error messages, or UI glitches.

## Resolution, frame rate, and export

The official FAQ names only **YouTube or Vimeo** as trailer hosts. The other settings below are suggested team settings, not confirmed jam requirements.

> FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."

- [ ] The trailer is hosted on **YouTube or Vimeo**.
  - FAQ: "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."
- [ ] Resolution and aspect ratio. Suggested team setting: **1920 × 1080 (16:9)**.
  - [UNCONFIRMED, ask #submission-support] What resolution and aspect ratio, if any, must the trailer use?
- [ ] Frame rate. Suggested team setting: **60 FPS**, constant frame rate.
  - [UNCONFIRMED, ask #submission-support] What frame rate, if any, must the trailer use?
- [ ] Export one video file. Suggested team format and codecs: **MP4**, with **H.264** video and **AAC** stereo audio at 48 kHz.
  - [UNCONFIRMED, ask #submission-support] What file format and codecs, if any, must the trailer use?
- [ ] Record the export size in MB.
  - [UNCONFIRMED, ask #submission-support] Is there a maximum file size for the trailer?
- [ ] The exported video is readable, with no visible stretching or severe compression artifacts, and audio and video are synchronized.
- [ ] Wait until YouTube or Vimeo finishes processing. Open the video in the jam entry and confirm that it plays for reviewers.
- [ ] Hosting visibility: confirm whether the video must be public or may be unlisted.
  - [UNCONFIRMED, ask #submission-support] Must the YouTube or Vimeo trailer be public, or may it be unlisted?

| Field | Record |
|---|---|
| Resolution and frame rate | |
| Exported filename and SHA-256 | |
| Export format and codecs | |
| Export size | |
| Full trailer duration | |
| Host (YouTube or Vimeo) and uploaded duration | |

## Dated recording record

Fill this in for each recording on the day of capture, using actual times. Never backdate or relabel a recording. If a correction is needed, add a new dated entry. Also add this capture to that day's work log.

> FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."

> Recording on the day of capture and the correction procedure are team procedures.

| Field | Record |
|---|---|
| Captured by | |
| Capture date and start time (with time zone) | |
| Game version | |
| Full commit hash | |
| ZIP SHA-256 | |
| Platform and quality setting | |
| Capture tool and version | |
| Original recording file location and SHA-256 | |
| Clip number, start, and end in original recording | |
| Clip start and end in final trailer | |
| Edits made, such as trimming before or after the take | |
| Reviewed by and review date (actual) | |
