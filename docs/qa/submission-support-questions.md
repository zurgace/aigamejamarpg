# Questions for #submission-support

> Compiled Jan 1, 2027 from the FAQ sourcing pass (FAQ fetched 08:37 AM Eastern; see sources/). † = covered on another official page (quoted in docs/qa), not the FAQ.

1. Must the extracted game run without the player installing any extra software or runtime? †Competition rules
2. Are all URLs prohibited in the description, cover, thumbnails, screenshots, and end cards, or only download links and offsite directions? (The FAQ explicitly bans URLs only in the trailer.)
3. Do promotional restrictions also cover banners, titles, image captions, alt text, credits, pinned devlogs, and other itch.io page extras? †partly
4. Are invitations to DM prohibited in the description as well as the trailer? †
5. Are feedback requests prohibited in public page copy?
6. Must repository links and the AI disclosure appear only in the private My entry form, and must the full AI_DISCLOSURE.md text be pasted there? †Rules, Privacy
7. Is My entry where the initial AI disclosure is entered? †
8. Can approved disclosures become public? †Privacy
9. Must the game page and trailer address go in designated URL fields? †
10. Must the itch.io verification code be added after submission? †
11. Does the jam use the YouTube thumbnail automatically if no cover is supplied? †
12. Must every entry stay free, and the page accessible, throughout the event? †
13. Does unused pre-jam art remaining only in git history affect eligibility?
14. May new art or trailer material be derived from game-specific pre-jam art?
15. How long must development records be retained?
16. Must every part of the trailer show the actual submitted build, and what footage may appear outside the unedited clips?
17. What edits are allowed within a clip counted as unedited gameplay?
18. Should the team play the embedded video in My entry to detect length and enter unedited gameplay time in whole seconds? †
19. Do trailer restrictions cover spoken audio, subtitles, and the video's YouTube/Vimeo description? †partly
20. Do they also cover the video title, tags, chapters, pinned comments, YouTube cards, and trailer text in My entry?
21. Trailer specs: required resolution/aspect ratio, frame rate, format/codecs, max file size, and whether unlisted is allowed.
22. May the public itch.io description name the event "Asmongold AI Game Jam 2027"?
23. [UNCONFIRMED, ask #submission-support] How does the jam define "unedited gameplay" in the trailer? Inside the 30 s of counted gameplay, are any of these allowed: (a) a running gameplay counter or timer overlay, (b) cuts between clips, beyond the FAQ's yes to splicing several unedited clips, (c) speed ramps or slow motion, (d) colour grading? The FAQ says only: "Keep logos and credits separate from the unedited gameplay clips." and "Yes. Several unedited gameplay clips can add up to at least 30 seconds." The FAQ defines nothing further. Related to Q17. Reference: docs/trailer/trailer-beat-sheet.md (once committed).
24. [UNCONFIRMED, ask #submission-support] Does in-engine slow motion (a gameplay mechanic rendered live by the game, not added in editing) count as unedited gameplay in the trailer? The FAQ says only that the trailer "must include at least 30 seconds of unedited gameplay across one or more clips" and "Keep logos and credits separate from the unedited gameplay clips." Impact: the current trailer plan has 36.0 s of gameplay if the slow-motion beats count, or 32.0 s without them; both meet 30 s, but the margin changes. Related to Q17 and Q23.
25. [UNCONFIRMED, ask #submission-support] Does audio or text layered over a counted gameplay clip affect whether it is "unedited gameplay"? Specifically: (a) replacing the in-game music with a trailer music track, (b) adding or reinforcing sound effects, (c) short captions or callouts over the gameplay. The FAQ says only that the trailer "must include at least 30 seconds of unedited gameplay across one or more clips" and "Keep logos and credits separate from the unedited gameplay clips." Q23 covers visual edits (overlays, cuts, speed ramps, grading); this question covers audio and captions. Related to Q17, Q23 and Q24.
26. [UNCONFIRMED, ask #submission-support] Before the start we wrote a team and AI alignment plan, labeled "Pre-Kickoff Brainstorm". It includes the game premise, core loop, cast archetypes and ending twist, as well as team roles, tooling and a roadmap. It was committed after the start and is still in our repository (`docs/team-plan.md`). Our game design document, written after the start, lists it as a source, and the game follows its premise and loop. The FAQ says "Set aside old designs and AI mockups." and "Set aside earlier game design documents (GDDs), puzzle layouts, implementation prompts and AI mockups." It also says "A new game can reuse a broad idea or a world and cast you own." Does keeping this plan in the repository, or having used it as a source for the post-start design document, affect eligibility? If it must be set aside, what should we do with it, given that the FAQ says "Keep your dated commits and project history for verification."?
27. [UNCONFIRMED, ask #submission-support] Does "Set aside old designs and AI mockups." cover team-process, tooling, roadmap and rules-summary notes written before the start, or only game design content?
28. [UNCONFIRMED, ask #submission-support] Before the start we wrote audio, trailer and cover planning notes (a leitmotif idea, key, tempo and instrumentation, and a cover concept). They are not in the repository. Our post-start design document lists them as a source, and our post-start music direction uses a similar leitmotif, key and tempo. Does that count as building on earlier designs, or as reusing "a broad idea"?
29. [UNCONFIRMED, ask #submission-support] For the ZIP limit "10,000 files and explicitly listed folders combined": does the jam scanner count folder entries only when they are stored as separate entries in the ZIP, as the FAQ says ("A folder that appears only in a file path adds nothing to the count.")? Please confirm that a Unity Windows build's `MonoBleedingEdge/` and `<Game>_Data/Managed/` folders are counted the same way.
30. [UNCONFIRMED, ask #submission-support] Our first submission locks the entry: "Your first submission locks the game, team and listings. Update only that game by January 28 at 11:59 PM Central." If a pre-jam content question (Q26–Q28) is still open at that point, can we submit and then update the same game after a ruling, or should we wait for the ruling before the first submission?
