# Development records checklist

Sourcing, Jan 1, 2027: FAQ quotes come from https://joinaigamejam.com/#/faq. Items marked [UNCONFIRMED, ask #submission-support] are not confirmed by the FAQ. Team targets and internal testing, build, and record-keeping procedures are team choices, not jam rules.

> **Drafted Jan 1, 2027.** Keep these records in case the organizers ask for work samples or proof that the entry was made during the jam.
>
> FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence." FAQ: "Organizers may ask privately for dated work samples."

Related documents: [jam compliance checklist](docs/qa/jam-compliance-checklist.md), [Windows build checklist](docs/qa/windows-build-checklist.md), [trailer compliance checklist](trailer-compliance-checklist.md), [itch.io submission checklist](itch-submission-checklist.md), [AI disclosure audit](ai-disclosure-audit.md), and [2070 playtest session plan](playtest-session-plan-2070.md).

Use actual dates and times, with the time zone. Peter's local zone is America/Detroit. If a record needs correcting, add a new dated entry that explains the correction. **Never relabel older work as new**, and never rename, move, redate, or lightly edit pre-jam work to present it as work made during the jam.

> FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time." FAQ: "You cannot continue, polish, reskin or remaster a pre-jam prototype or release." FAQ: "Moving an old project to a new repository or listing cannot prove when work began."

> Storing time zones and correcting records with new entries are team procedures.

## 1. Git history

- [ ] Commit work as it happens. Keep the real author and commit dates that Git records. Never backdate commits or change commit dates by hand.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files."
  - Team procedure: never backdate commits or change commit dates by hand.
- [ ] Never rewrite published history: no force-pushing, rebasing, amending, or deleting commits that others have already seen. Fix mistakes with a new commit or a revert.
  - Team procedure. The FAQ does not prescribe Git workflow rules.
- [ ] Follow `docs/branch-guideline.md`. Keep pull requests and their descriptions, because they show how changes reached `main`.
  - Team procedure.
- [ ] Review dates before submission with `git log --all --format='%h %ad %cd %an %s' --date=iso`. Explain any unusual date in the daily work log.
  - FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time."
  - This Git review method is a team procedure.
- [ ] At the end of the jam, record the submitted commit and keep a copy of the full repository, including all branches and Git LFS files.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
  - Keeping a copy of the full repository is a team procedure.

### Pre-jam art in the initial commit

Keep this note with the records:

> The initial commit of `zurgace/aigamejamarpg`, `f04daed1`, contains character style-test art made on Dec 31, 2026, under `concept-art/style-tests/2026-12-31/`. That commit was recorded on Jan 1, 2027 at 5:56 AM EST. The art itself predates the jam. It was removed in PR #3, commit `4787640`, on Jan 1, 2027, and was not used in the jam entry. It remains only in the earlier git history.
>
> FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI." FAQ: "You cannot continue, polish, reskin or remaster a pre-jam prototype or release."
>
> [UNCONFIRMED, ask #submission-support] Does unused pre-jam game-specific art that remains only in git history affect eligibility?

- [ ] Before the final build, confirm that the note is still true by running the pre-jam art checks in the [jam compliance checklist](docs/qa/jam-compliance-checklist.md). If any of that art or a derivative was used, correct the note and report the actual use.
  - FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI."
- [ ] The pre-jam folder included a Hero 3 reference image with no recorded source. See the [AI disclosure audit](ai-disclosure-audit.md). Don't reuse it.
  - FAQ: "You need the rights to everything you include." FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI."

## 2. Daily work log

Add one entry for each day of work, starting **Jan 1, 2027**, through submission on **Jan 28, 2027**. Write it on the same day. Keep the log in the repository, for example `docs/dev-log.md`, or in the private records folder. Check with the coordinator which location the team uses, and use one location consistently.

> FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time." FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence." FAQ: "Submit by January 28 at 11:59 PM Central."

> Keeping a daily log in a particular location is a team procedure.

If a day was missed, write a new entry with the actual writing date, say that it describes earlier work, and cite the commits or files that support it. Both team members, REX MODE (Peter) and Elf (The Nose Knows), should add their work or tell the person maintaining the log.

> Team procedure.

```markdown
## YYYY-MM-DD

- Time entries added: <actual time and time zone>
- Who worked: <person and AI tools used>
- What changed: <code, art, audio, design, builds, tests>
- Evidence: <commits, PRs, asset paths, build hashes>
- AI_DISCLOSURE.md updated: yes (commit) / no change needed
- Problems, removed work, or corrections:
- Backup completed:
```

## 3. Generated art

For every generated image, 3D model, animation, or other generated asset:

> FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files."

> The specific generation details requested throughout this section are team procedures.

- [ ] Save the full prompt, negative prompt if any, and any reference inputs and their sources.
- [ ] Save the seed and generation settings, such as size, steps, and guidance.
- [ ] Save the tool and model names and versions, including text encoders, VAEs, or LoRAs where used. Examples are Anima and FLUX Klein through stable-diffusion.cpp, and Grok Bot's cloud image generation.
- [ ] Save the actual generation date.
  - FAQ: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time." FAQ: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype. The same rule applies to work with AI."
- [ ] Keep the **raw output before any edit**. Save edited, shaded, upscaled, or converted versions as separate files, and record what changed and which tool made the change.
- [ ] Keep unselected variants or at least record where they are stored.
- [ ] Link the raw file to the file used in the Unity project, and add a SHA-256 for each.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
- [ ] If a tool doesn't provide a seed, model name, or timestamp, write "not provided by the tool". Don't guess. The Jan 1 world images are one example: the cloud tool doesn't show which model it used.
- [ ] Copy files that exist only on a temporary cloud workspace or a single machine into the main records location. The Jan 1 disclosure audit found raw world images, alternates, and unselected seeds stored outside the repository.
  - Team procedure.

| Asset in project | Raw output | Tool and model | Seed | Generated on | Edits | SHA-256 of final file |
|---|---|---|---|---|---|---|
| | | | | | | |

## 4. Audio sources and licenses

- [ ] Record every music track, sound effect, ambience track, and voice line used in the game or trailer.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "You need the rights to everything you include."
- [ ] For third-party audio, save the creator, source page, download date, license name and version, a saved copy or screenshot of the license, and any required attribution.
  - FAQ: "You need the rights to everything you include." FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets."
- [ ] For generated audio, save the same details listed for generated art.
- [ ] For procedural or self-made audio, keep the source script or project file. The `Assets/_Game/Audio/sfx/2027-01-01/` set of 20 procedural placeholder sounds is recorded in `AI_DISCLOSURE.md`; record any replacement when it happens.
- [ ] Mark placeholder audio that was removed, so the final record matches the submitted build.

| Audio file | Source or creator | Date created or downloaded | License and saved copy | Used in game / trailer | In AI_DISCLOSURE.md |
|---|---|---|---|---|---|
| | | | | | |

## 5. Build screenshots and recordings

- [ ] Take dated screenshots or a short recording of each playable build, including the first working build, major additions, and the release candidate.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
- [ ] Put the actual date and commit in the filename, for example `2027-01-03_<short-commit>_arena.png`, and keep the original capture.
- [ ] Record the game version, full commit, build type, and ZIP SHA-256 for each release candidate.
- [ ] Keep the final submitted ZIP. Keep earlier builds that are referenced by playtests if storage allows; otherwise keep their hashes and remove them only with a note in the work log.
  - FAQ: "Leave the reviewed ZIP unchanged."
- [ ] Keep the original full-run recording and the original trailer footage. Record recording details as described in the [trailer compliance checklist](trailer-compliance-checklist.md).
- [ ] Save the submission confirmation screenshot and the actual submission time after submitting through My entry on joinaigamejam.com. The deadline is Jan 28, 2027, 11:59 PM Central, which is Jan 29, 2027, 12:59 AM Eastern.
  - FAQ: "Once submissions open, link your accounts, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central." FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."

## 6. Playtest logs

- [ ] For each session, save the session setup table, notes log, Unity `Player.log` files, performance CSVs, screenshots, bug reports, and recording.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
- [ ] Record the runtime and version for every session, such as a specific Proton version or native Windows.
- [ ] Record which commit fixed each bug and which later build confirmed the fix.

## 7. Keeping AI_DISCLOSURE.md in sync

- [ ] Update `AI_DISCLOSURE.md` in the same change that adds or removes an AI tool, generated asset, or licensed asset.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "Credit third-party assets and disclose substantial reuse of earlier code or assets."
  - Updating the repository file in the same change is a team procedure.
- [ ] Include AI tools used for code, design documents, QA documents, 3D assets, animation, audio, the cover, and the trailer. Cover every item in the AI tools and licensed assets section of the [jam compliance checklist](docs/qa/jam-compliance-checklist.md).
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
- [ ] Mark removed assets as removed or unused if they remain listed in the disclosure.
- [ ] Make a final comparison on the release commit. **Team procedure:** the disclosure pasted into the My entry form and the AI generation disclosure setting on itch.io (a required team step) must match it, as described in the [itch.io submission checklist](itch-submission-checklist.md).
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." FAQ: "Correct omissions in My entry before the deadline."
  - Setting itch.io’s AI generation disclosure is a team step. Pasting the full AI_DISCLOSURE.md file into My entry is a team procedure.

## 8. AI agent transcripts and pull requests

- [ ] Save a transcript, export, or private link for each **Grok Bot**, **Claude Code**, and **Grok Build** session that contributed to the entry. Do the same for any other agent used, such as Cursor or Gemini.
  - FAQ: "AI agents can help build it. The creator must disclose the tools, have the rights to the work, test the game and meet the same January 1 start rule as everyone else."
  - Saving agent transcripts and the details in this section are team procedures.
- [ ] If a transcript can't be exported, save the corresponding PR link and commit hashes, and note which agent made the change.
- [ ] Save transcripts the same day or at least by the end of each week, because cloud sessions and temporary workspaces may not remain available.
- [ ] Keep an index with the date, agent, task, resulting commits or PRs, and the location of the saved transcript.
- [ ] Don't upload full transcripts to the public repository. They can contain personal information, machine paths, or credentials.
  - FAQ: "Keep private files and credentials out of public chat."

## 9. Retention location and backup

The following location is proposed. The team should confirm it in the first work-log entry.

- **Main location:** a private folder, `jam-dev-records/`, in a storage location Peter chooses. While development runs only on cloud compute, collect files in `/workspace/jam-dev-records/` on the cloud box and copy them to the main location regularly.
- **Backup:** a second copy on a different device or in a private cloud storage account. A second folder on the same disk doesn't count as a backup.

```text
jam-dev-records/
  dev-log/
  art/<YYYY-MM-DD>/raw/
  art/<YYYY-MM-DD>/edited/
  audio/
  licenses/
  builds/
  media/<YYYY-MM-DD>/
  playtests/<session-id>/
  agent-transcripts/
  disclosure-snapshots/
  pre-jam-2026-12-31/      # only if retained; clearly separated and labeled unused
  submission/
```

- [ ] Main location confirmed: ______.
- [ ] Backup location confirmed: ______.
- [ ] Back up at the end of each working day, at the Jan 26, 2027 freeze, and after submission.
  - Team target: back up at the Jan 26, 2027 internal freeze; all backup timing here is a team procedure.
- [ ] Generate a SHA-256 list for the archive and open a few backed-up files to check that the backup works.
- [ ] Never place the records folder inside the Unity `Assets/` folder or the shipped ZIP.
  - FAQ: "Keep private files and credentials out of public chat."
- [ ] **Team target:** keep the records until judging is finished and any awards or disputes are resolved.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
  - [UNCONFIRMED, ask #submission-support] How long must the team retain development records?
- [ ] Before a cloud sprint ends or the cloud box is reset, copy any records that exist only there to the main location.

## 10. If organizers ask

Prepare a private response pack containing only what the organizers request:

> FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."

- [ ] A short timeline of development from Jan 1, 2027 to submission, with the daily work log.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
- [ ] The final commit hash, submitted ZIP SHA-256, and access to the repository history or a list of relevant commits and PRs.
- [ ] The note about the removed Dec 31, 2026 pre-jam art.
- [ ] The final `AI_DISCLOSURE.md`, matching the one submitted in My entry.
  - FAQ: "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
- [ ] Dated screenshots, the full-run recording, and playtest logs if relevant.
- [ ] Samples of generated art with prompts, seeds, models, dates, and raw outputs.
- [ ] Audio licenses and other third-party licenses.
- [ ] Selected agent transcript excerpts or PR links.
- [ ] A review of the pack before sending, removing passwords, tokens, private team codes, and unrelated personal information. Peter approves and sends the response.
  - FAQ: "Keep private files and credentials out of public chat." FAQ: "Never post sign-in codes or team codes."
