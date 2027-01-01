# Trailer compliance checklist

> **Drafted Jan 1, 2027.** Use this for the final gameplay trailer and each unedited gameplay clip in it.

Related checklists: [jam compliance checklist](docs/qa/jam-compliance-checklist.md), [Windows build checklist](docs/qa/windows-build-checklist.md), and [itch.io submission checklist](itch-submission-checklist.md).

Checked against the official joinaigamejam.com FAQ and rules on Jan 1, 2027. The trailer must be hosted on **YouTube or Vimeo** and run **60 seconds or less** in total, including titles and credits. It must contain **at least 30 seconds of unedited gameplay**, which may be split across several unedited clips, for example two 15-second clips.

> **Incorrect team-plan note:** `docs/team-plan.md` describes the trailer as 60 seconds or longer. That is wrong: the official maximum is **60 seconds** in total, including titles and credits.

## Build and preparation

- [ ] The footage comes from the **actual submitted Windows build**, running as the game itself. It is not a concept image, an animation viewer, an AI-generated video, or a staged scene that players cannot reach.
- [ ] Record the game version, full commit hash, and ZIP SHA-256 in the recording record below. The working tree used to build it was clean, or any local changes are documented.
- [ ] Prefer recording from the frozen release candidate. If the game changes after recording, compare the changes and record a new take if anything visible or audible differs.
- [ ] Decide how the capture is made and keep it to normal gameplay. Do not use debug commands, cheats, or god mode to show behavior that players cannot reproduce.
- [ ] Close desktop notifications and hide any personal information before recording. Disable the microphone unless original, cleared audio is intentionally recorded.
- [ ] Record the submitted Windows game. Unity editor footage is not used.

## Unedited gameplay clips and length

- [ ] Each gameplay clip is **unedited in-engine capture**. Within a clip there are no cuts, skipped time, speed changes, or inserted footage.
- [ ] The trailer may contain one gameplay clip or several, for example **two 15-second clips**. Cuts between separate clips are allowed.
- [ ] Keep every original recording file unchanged. Compare each exported gameplay clip with its original recording, including audio, to confirm that the content is the same.
- [ ] For each clip, record its start and end timestamps in the original file and in the final trailer. The durations should match. Log any trimming of material before or after the clip.
- [ ] Check each recording's frame timestamps for gaps, jumps, or repeated segments, and watch every clip rather than relying only on metadata.
- [ ] The unedited gameplay clips add up to **at least 30 seconds**. Do not count titles, logos, credits, or transitions toward this total. Make sure encoding or rounding does not leave the usable gameplay under 30 seconds.
- [ ] Keep **logos and credits separate** from the unedited gameplay clips, with no logo or credit overlay covering those clips.
- [ ] The **entire trailer is 60 seconds or less**, including titles, logos, credits, and any end card. Measure the exported file and the uploaded video on YouTube or Vimeo.
- [ ] Play the embedded video in My entry to detect its length, and enter the unedited gameplay time in whole seconds.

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
- [ ] Check the video title, video description, tags, chapters, pinned comments, YouTube cards and end-screen elements, and any trailer text copied into My entry.
- [ ] Check in-game HUD text, environmental signs, debug text, and watermarks, and step through brief frames where small text appears.
- [ ] The trailer and its description also avoid offsite directions and invitations to send a direct message to get the game, which the jam rules prohibit.
- [ ] Put the trailer address in the designated URL field in My entry. Repository, store, and Steam links, and the AI disclosure, go **only in the private My entry form** on joinaigamejam.com. The public description, trailer, cover, thumbnails, and end cards carry no URLs, download directions, or playtest asks.
- [ ] Watch and listen to the final uploaded video once more, from the first frame through the end card.

## People, characters, and audio

- [ ] No frame uses a **real person's likeness**, including recognizable AI lookalikes. No facecam, desktop avatar, or webcam image appears.
- [ ] No audio uses or imitates a **real person's voice**, including voice clones. This includes background conversation picked up by a microphone.
- [ ] No **copyrighted characters** from other works appear, and no character is recognizable as one. No copyrighted music is used unless the team holds the necessary license.
- [ ] Every **music track, sound effect, voice line, and ambience track** heard in the trailer is logged in `AI_DISCLOSURE.md` if AI was used, or is documented there as original or properly licensed. Each license covers use in both the game and the public trailer.
- [ ] Any AI tool used to create, edit, upscale, caption, or otherwise produce the trailer or its thumbnail is logged in `AI_DISCLOSURE.md`.
- [ ] The trailer contains none of the Dec 31, 2026 pre-jam art or derivatives of it. See the jam compliance checklist.
- [ ] The current sound files and any placeholder audio used in the recorded build are identified in the table below.

| Audio track | Source file or name | Origin | Disclosure or license record |
|---|---|---|---|
| Music | | | |
| Sound effects | | | |
| Voice / ambience | | | |
| Audio added after capture, if any | | | |

The existing `audio/sfx/2027-01-01/` set contains 20 procedural placeholder sounds and is recorded in `AI_DISCLOSURE.md`. Music: **[TODO: confirm final music and its source]**.

## UI and HUD

- [ ] The UI and HUD are the ones players see in the submitted build.
- [ ] No debug overlays are visible: no console, profiler, FPS counter, bounding boxes, debug camera, recording-software watermark, or development-build watermark.
- [ ] Any debug-like overlay that remains is intentionally part of the submitted game. Record what it is and why it appears: ______.
- [ ] The gameplay is readable, with no unintended missing textures, error messages, or UI glitches.

## Resolution, frame rate, and export

The official FAQ names only **YouTube or Vimeo** as trailer hosts. The other settings below are suggested team settings, not confirmed jam requirements.

- [ ] The trailer is hosted on **YouTube or Vimeo**.
- [ ] Resolution and aspect ratio. Suggested team setting: **1920 × 1080 (16:9)**. **[CHECK #submission-support]**
- [ ] Frame rate. Suggested team setting: **60 FPS**, constant frame rate. **[CHECK #submission-support]**
- [ ] Export one video file. Suggested team format and codecs: **MP4**, with **H.264** video and **AAC** stereo audio at 48 kHz. **[CHECK #submission-support]**
- [ ] Record the export size in MB. **[CHECK #submission-support]**
- [ ] The exported video is readable, with no visible stretching or severe compression artifacts, and audio and video are synchronized.
- [ ] Wait until YouTube or Vimeo finishes processing. Open the video in the jam entry and confirm that it plays for reviewers.
- [ ] Hosting visibility: confirm whether the video must be public or may be unlisted. **[CHECK #submission-support]**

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
