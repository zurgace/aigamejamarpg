# FAQ changes since 2027-01-01 (morning snapshot)

- Old: `docs/qa/faq-sources-2027-01-01-pm/faq-2027-01-01.md` and the other `*-2027-01-01.md` pages, generated from `raw-2027-01-01/` (fetched 08:37–08:38 AM ET).
- New: `docs/qa/faq-sources-2027-01-01-pm/faq-2027-01-01-pm.md` and `rules-/privacy-/terms-/safety-/team-2027-01-01-pm.md`, generated from `raw-2027-01-01-1400/` (fetched 1:58 PM ET, Jan 1, 2027).
- Method: both snapshots were rendered locally from their raw modules with the same generator, then diffed sentence by sentence. The new render was cross-checked against the live pages in headless Chrome (1:59 PM ET).
- Every quote below is verbatim from those snapshots. "Affects team" marks changes that touch the trailer, the ZIP, the start rule, assets, team age, locking or records.

## Checking the reported changes

| Reported | What the live files say |
| --- | --- |
| Splice answer | The answer text in `community.js` matches the report: "Yes. Several unedited gameplay clips can add up to at least 30 seconds. For example, two unedited 15-second clips in a 59-second trailer can qualify. Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less. A 63-second trailer is too long." On the rendered FAQ page, `home.js` now gives this question the id `footage`, which appends the link text "Clean a trailer link before sharing it." So the rendered answer ends with that link text. |
| Start rule | Confirmed verbatim: "A game you started earlier is ineligible even if you never published it. Set aside old designs and AI mockups. Do not continue or remake a pre-jam prototype. A new game can reuse a broad idea or a world and cast you own." (The source really does say "cast you own".) |
| "Set aside earlier GDDs, puzzle layouts, implementation prompts and AI mockups" | Not verbatim. The live wording is: "Set aside earlier game design documents (GDDs), puzzle layouts, implementation prompts and AI mockups." |
| Records kept private | Confirmed: "Keep dated notes and project history private in case organizers ask for proof." |
| JAM_TEAM_AGE, JAM_ASSETS, JAM_SIZE, WIP_HELP, draft/lock FAQ | All present. Quoted in the sections below. |

## Start rule (affects team: start rule, records)

FAQ "I started last week. Can I enter that game?" and Rules §02 "Build a new game":
- Old: "Previously developed or released games are ineligible."
- Old: "You can brainstorm broad ideas, learn tools, gather licensed assets and recruit teammates beforehand."
- Old: "Wait until January 1 to write a game design document, make a prototype or create game-specific assets."
- New: "A game you started earlier is ineligible even if you never published it."
- New: "Set aside old designs and AI mockups."
- New: "Do not continue or remake a pre-jam prototype."
- New: "A new game can reuse a broad idea or a world and cast you own."
- New (FAQ only, added): "Keep dated notes and project history private in case organizers ask for proof."

Rules §02 list, old bullets removed:
- "Before January 1 you may learn to use a tool or collect general-purpose assets. Save detailed design work, project-specific prompts, code, art, menus and levels for the jam."
- "Reuse general tools, open-source libraries or reusable assets you have the rights to use. Disclose substantial reuse and credit third-party work. A reusable camera system qualifies. Bringing over levels built for this game does not."
- "Start fresh. Continuing an earlier prototype, reskinning a release or remastering an existing game is ineligible. A sequel must be a genuinely new game begun during the jam."
- "Keep dated evidence such as version history, screenshots or exports. Organizers may request it privately. A new itch.io listing alone does not establish a development date."

Rules §02, new text:
- "Reuse general tools" / "An engine, camera library or 3D model you have the rights to use can carry over. Credit third-party work and disclose substantial reuse."
- "Set aside early work" / "Leave old designs, game-specific prompts and AI mockups behind. A new game can use a broad idea or a world and characters you own."
- "Start fresh" / "Don’t continue or remake a pre-jam prototype. A reskin, remaster or new listing cannot reset the start date."
- "You can use generic asset packs from a store if the license covers your use. Credit third-party work and disclose substantial reuse. A license does not let you bring an earlier game or prototype into the jam."
- "Keep dated notes, screenshots, project files, version history and AI records privately. You don’t need a public repository, a livestream or a Discord post to prove your start date. Organizers may ask to compare dated work samples with the game you submit. Verify their role with /staff before following private instructions."
- New ruling box "Unsure about a project? Ask for a ruling", which replaces "Unsure about a project? Describe what already exists and what you plan to build in #submission-support. Do not post project links or files. See organizer contacts and check #announcements for official updates."

FAQ "What about brainstorming, design docs or AI prompts?":
- Old: "Before January 1 you can explore broad ideas, learn an engine and recruit."
- Old: "A genre idea like a puzzle game about trains is fine."
- Old: "Wait until the start to write a game design document (GDD), specify puzzle layouts, prepare implementation prompts, generate art or build a prototype."
- Old: "The same rule applies to work with AI."
- Old: "If you already made detailed plans or mockups, ask #submission-support before building on the idea."
- New: "Before January 1 you can brainstorm broad ideas, learn tools, gather licensed assets and recruit teammates."
- New: "Set aside earlier game design documents (GDDs), puzzle layouts, implementation prompts and AI mockups."
- New: "You can keep a broad idea, such as a puzzle game about trains."
- New: "Start its design, art and prototype fresh on January 1."
- New: "Ask #submission-support about borderline cases."

FAQ "Can I adapt a story I wrote before the jam?":
- Old: "You need the rights to the source material." / "An existing novel or lore document is separate from game-specific work." / "Wait until January 1 to write interactive scenes, branching dialogue or gameplay for this entry." / "If the world or cast comes from an earlier game, describe what already existed and what will be new in #submission-support." / "Ask for an organizer ruling before proceeding."
- New: "Yes, if you own the rights." / "A genuinely new game can reuse a broad idea or a world and cast you own." / "You can draw on an existing novel or lore document." / "Set aside old game designs and AI mockups." / "Write this game’s interactive scenes, branching dialogue and gameplay on or after January 1." / "Ask #submission-support if you’re unsure what counts as an adaptation."

FAQ "Can I restart a prototype or make a sequel, spin-off or prequel?":
- Old: "A sequel, prequel or spin-off must be a genuinely new game begun during the jam." / "You cannot continue, polish, reskin or remaster a pre-jam prototype or release." / "Starting over with new assets, rewriting the same project or uploading to a new page does not reset its start date."
- New: "You cannot continue or remake a pre-jam prototype, even if it was never published." / "Rewriting the project, replacing its art or creating a new listing does not reset the start date." / "A sequel, prequel or spin-off can reuse a world and cast you own if it’s a genuinely new game begun on or after January 1." / "Set aside earlier game designs and AI mockups."

Participation guidelines §02 "Entering a game" (new):
- "Start fresh on January 1, 2027 at midnight Central. Set aside earlier designs and AI mockups. Do not continue or remake a prototype. A genuinely new game can reuse a broad idea or a world and characters you own."
- Old: "Keep dated evidence of your work." New: "Keep dated evidence of your work privately."

FAQ page, new panels above the questions:
- "What can I reuse? See three examples": the same three examples as Rules §02.
- "Ask an organizer for a ruling": "Check /staff for organizers. Only approved, dated organizer answers are official. Ask in #submission-support or privately through /ticket → Rule question. Choose New request first if shown." Template: "Before the start I had [earlier work]. I intend to reuse [item]. I’m building [new work] from scratch. My question is [question]."

## Assets (affects team: assets)

FAQ question renamed. Old: "Can I reuse code, an engine or artwork?" New: "Can I use store assets or reuse code, an engine or artwork?"
- Old: "You can reuse general-purpose tools, libraries and assets you have rights to use, including your own engine, sounds or 3D models." / "A reusable camera library is fine." / "Wait until January 1 to create levels, menus or gameplay logic for this entry." / "Disclose substantial reuse in your credits." / "Reusing an engine does not make a previously developed game eligible."
- New: "You can use generic asset packs from a store if the license covers your use. Credit third-party work and disclose substantial reuse. A license does not let you bring an earlier game or prototype into the jam. You can reuse general-purpose tools and licensed resources such as a camera library, sounds or 3D models. Build this game’s levels, menus and gameplay logic on or after January 1."

## Records and proof (affects team: records)

FAQ "How will organizers verify the start date?":
- Old: "Keep dated design notes, screenshots, version history, AI usage records and project files." / "Organizers may ask privately for evidence." / "Moving an old project to a new repository or listing cannot prove when work began." / "Keep private files and credentials out of public chat."
- New: "Keep dated design notes, screenshots, version history, AI usage records and project files privately as you work." / "Keep the originals with their dates." / "You don’t need to post proof, livestream or send screenshots up front." / "Organizers may ask to compare dated work samples with the submitted game." / "Verify the organizer with /staff and follow their private instructions." / "A new repository or listing alone cannot prove when work began." / "Check the start rule."

New FAQ "Does my repository have to be public?":
- "No. A private repository is fine. Keep your dated commits and project history for verification. You don’t need to share source code in Discord. For coding help, describe the issue and paste a short snippet without secrets. Leave repository links, download links and files out of chat. The game page you submit on itch.io or Spawn must be public."

## Trailer (affects team: trailer)

FAQ "Can I splice shorter clips to make up the 30 seconds of unedited gameplay?":
- Old: "For example, you can use two unedited 15-second clips."
- New: "For example, two unedited 15-second clips in a 59-second trailer can qualify."
- New (added): "A 63-second trailer is too long."
- Rendered page only (added link text): "Clean a trailer link before sharing it."

FAQ "How long do my game and trailer need to be?" (added): "For example, 59 seconds can qualify, but 63 seconds is too long."

Rules §05 "Submit by January 28" (added): "A 59-second trailer with two unedited 15-second gameplay clips meets those limits. Titles and credits count toward the cap. A 63-second trailer is too long."

## ZIP and platform (affects team: ZIP)

FAQ question renamed. Old: "Which file should I submit?" New: "What are the file size limits for my game?"
- Old: "For itch.io, make one free standalone ZIP the only upload hosted directly on your itch.io game page."
- New: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."
- Old: "Maximum 512 MiB compressed, 2 GiB unpacked, 10,000 entries and 512 MiB per file."
- New: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined."
- New (added): "The jam scanner enforces these limits even if your itch.io account allows a larger upload."
- Old: "Use stored or Deflate compression." / "Maximum 200× expansion per file and overall."
- New: "Use stored or Deflate." / "Up to 200× expansion per file and overall."
- Old: "Include a playable export for browser games." / "Leave the reviewed ZIP unchanged."
- New: "Include any browser export." / "Keep the ZIP unchanged."

New FAQ "What counts toward the 10,000 limit in a ZIP?":
- "An itch.io ZIP can contain up to 10,000 files and explicitly listed folders combined. A folder that appears only in a file path adds nothing to the count. For example, 9,999 files plus one separately listed folder reach the limit. Each person may enter one game, solo or on a team. There is no event-wide entry cap."

Rules §04 "itch.io packaging":
- Old: "Use stored or Deflate compression with up to 10,000 entries, 512 MiB per file and 200× expansion per file and overall."
- New: "The jam scanner enforces these limits even if your itch.io account allows a larger upload." + "Use stored or Deflate compression with up to 10,000 files and explicitly listed folders combined, 512 MiB per file and 200× expansion per file and overall."

Rules §04 platform:
- Added: "A restricted page won’t qualify." / "The host can list the game publicly." / "The jam keeps store and download links off the ballot and results."
- Old: "You may add private links to the same game on Steam, Epic Games Store and GOG."
- New: "Matching Steam, Epic Games Store and GOG pages are optional." / "Steam or Roblox alone cannot replace itch.io or Spawn."
- New FAQ "Can my itch.io or Spawn page be private or restricted?": "No. Use a new public game page dated January 1, 2027 or later. A private, restricted or password-protected page won’t qualify. Keep the game free to play throughout the event. Your host can list the game publicly. Put the page link in My entry and keep it out of Discord. The jam shows trailers to voters and keeps store and download links off the ballot and results. Check the platform requirements."
- Participation guidelines §03 adds: "Use a public game page on itch.io or Spawn. It remains discoverable through its host."

## Drafts and locking (affects team: locking)

- FAQ "Can I submit or vote yet?" adds: "There’s no draft deadline or reservation."
- FAQ "How do I sign up for the jam?":
  - Old: "Join Discord on the jam website." / "You can sign in and save a local draft without a trailer." / "A draft does not enter your game." / "Once submissions open, link your accounts, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central."
  - New: "Build before you sign up, starting January 1, 2027 at midnight Central (06:00 UTC)." / "Any theme is welcome." / "AI is optional." / "List every AI tool and how you used it." / "Join Discord on the website." / "You can save a local draft without a trailer." / "When submissions open, confirm eligibility and submit your game with its trailer through My entry by January 28 at 11:59 PM Central."
- New FAQ "When is my draft due? Can I change it?": "There’s no draft deadline. Save draft stores text in this browser, excluding contact details, confirmations and ZIPs. It doesn’t reserve a spot, submit, scan or validate your game. You can change plans, even from 2D to 3D. Check /status for availability and /entry for submissions. Your first submission locks the game, team and listings. Update only that game by January 28 at 11:59 PM Central. Withdrawing does not free a slot."
- Privacy §06 adds: "Saving a draft does not submit a game, scan a build or validate the trailer."

## Team age (affects team: team age)

- New FAQ "Can a parent enter with their child?": "Every entrant, including each teammate, must be at least 18 and of legal age where they live. A parent cannot enter on a minor’s behalf or include a minor as a teammate. Two eligible adults in the same family can enter together. If you are unsure whether a contribution makes someone a teammate, ask an organizer privately before relying on it. Leave out names, ages and personal details."
- Rules §03 and the Find a team page add the same two sentences at the start of the teams text.
- New FAQ "Does a guest voice actor have to join my team?": "Ask an organizer before you submit. In #submission-support, describe the role and what the person made for this entry. Leave names, files and private details out. For a private ruling, use /ticket → Rule question when available. Check /staff for official contacts. Every confirmed teammate needs their own eligible Discord account and can enter only one game. The roster locks on first submission."
- Find a team §03, old: "When submissions are open, each creator must use an eligible Discord account, verify jam membership and individually confirm age and the terms." New: "When submissions are open, each creator must use a Discord account created before December 1, 2026 at midnight Central, verify jam membership and individually confirm age and the terms." / "You can join the server later." Also added: "Teammates don’t need Twitch or a following for cash prizes. The separate gifted-subscription award needs one eligible channel with 500+ followers or YouTube subscribers. Only a Twitch application requires linking Twitch."

## Discord sharing (WIP_HELP)

- New: "Direct attachments are disabled. Share development notes in #work-in-progress. To show screenshots or art, include them in a video and share a jam entry link or a clean YouTube or Vimeo link."
- New FAQ "Can I post screenshots or attach gameplay clips in Discord?" adds: "Put the link on its own line in #work-in-progress or #trailers. Keep dated proof and project files private. No image hosts, file-sharing links, QR codes, builds or playtest requests. Never download or run unsolicited files."
- Safety §05 drops: "Share official jam entry links or permitted YouTube and Vimeo trailers only where the channel allows them." / "Include screenshots in your footage where useful."
- FAQ "How do I share a trailer for feedback?": old "Use a jam entry link or a clean YouTube or Vimeo link on its own line." New: "Use a jam entry link or a clean YouTube or Vimeo link on its own line without punctuation." Old "Submit through My entry when entries are open." New "Submit through My entry when entries open."
- Safety link cleaner adds: "Use your own video ID. Leave off surrounding brackets, extra text and trailing punctuation." Old "This removes sharing parameters on your device." New "This removes sharing parameters and trailing punctuation on your device."

## Other changes (no direct effect on submission content)

- Support tickets: new FAQ entries on opening, resuming and reopening private tickets, bot DMs, reporting scams, and expired forms. The terms, privacy, safety and team pages add "Private Discord support" sections. Reporting text changed from "Follow the instructions in #report-an-issue in the jam Discord to contact the server owner privately. The /report command opens with the event." to "Use /report in the jam Discord for a private safety report. ..."
- Official answers: old "Check #announcements and #rules for updates." New "Check #announcements and #rules." New: "Only approved, dated organizer answers are official."
- Voting: new FAQ "Do Discord reactions count as votes?": "No. Reactions, likes, views and comments do not count. ..." The participation guidelines and safety page add "Only votes on the jam website count. Trailer likes and Discord reactions have no effect." and "Trailer likes and Discord reactions do not count as votes."
- Creator award: old "Register separately when submitting if you want to compete for gifted subscriptions." New "The 500-follower minimum applies only to the separate gifted-subscription award. Register one eligible Twitch, Kick or YouTube channel when you submit if you want to compete for that award." Old "You can win cash without an audience or any followers." New "You can enter and win cash without an audience or any followers."
- Genre: new FAQ "Can I select more than one genre?"
- Theme: added "There is no required theme."
- Discord join: added "Use Join Discord on the jam website for access. No invite link is needed."
- Recruitment (Find a team): thread instructions replaced by forum-post instructions, plus a new #development-feedback note.
- Sponsorship: "Direct sponsorship inquiries to Tips Out."
