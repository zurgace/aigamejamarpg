import {JAM_START} from './community.js'
import {channelLink,linkTool,teamTool} from './community-ui.js'
import {participation,privacy} from './participation.js'
import {buildPaths,packaging,entryStatus,entryDeadline,localTime,buildStart} from './entry-guide.js'
const criteria=[
  ['Fun & gameplay',40],['Originality & creativity',20],['Execution & polish',15],
  ['Visual & audio presentation',15],['Replayability',10]
];
const rubric = `<dl class="ji-rubric">${criteria.map(([name,n])=>
  `<div><dt>${name}</dt><dd><progress aria-hidden="true" max="100" value="${n}"></progress><strong>${n}%</strong></dd></div>`
).join('')}</dl>`;
// The information pages and the FAQ share the same reporting route. The
// private command is disabled until the competition is enabled.
export function reporting(config) {
  return config.competitionPending || config.offline || config.phase==='preview'
    ? 'Follow the instructions in <strong>#report-an-issue</strong> in the jam Discord to contact the server owner privately. The <strong>/report</strong> command opens with the event.'
    : 'Use <strong>/report</strong> in the jam Discord to reach the organizers privately. If the command is unavailable, follow <strong>#report-an-issue</strong> to contact the server owner.'
}
const pagesFor = (hosted,config) => ({
  rules:{
    label:'Rules',title:'Competition rules',
    intro:'Build the most fun game you can in 28 days. The theme is open, and AI tools are optional.',
    notice:'The game must offer at least 15 minutes of gameplay. The trailer must run no longer than 60 seconds and include at least 30 seconds of unedited gameplay. Several unedited clips can count.',
    sections:[
      ['Who can enter',`<p>Entry is free. There is no overall entry cap. Work solo or with a team of any size. Each participant may enter one game. Each account has one submission. Revisions must be for that same game and go back for review. Withdrawing does not free up a new entry.</p>
        <p>Use a Discord account created <strong>before December 1, 2026 at 12:00 AM Central Time</strong>. Join through this site or sign in to verify an existing membership. The bot regularly checks membership and bans ordinary members confirmed to have accounts created on or after the cutoff. Existing messages stay in place. Organizers review unclear cases. Sign in as a jam server member to vote. Twitch is optional for creators and voters. Entrants and voters must be 18 or older, of legal age locally and accept the final terms. ${hosted?'For itch.io entries, authorize the publishing account. Spawn entries skip this step. You do not need itch.io to vote. ':''}Check the <a href="#/terms">participation guidelines</a> before submitting.</p>`],
      ['Build a new game',`<p>${JAM_START} Your local start is ${localTime(buildStart)}.</p>
        <ul>
          <li><strong>Before January 1</strong> you may learn to use a tool or collect general-purpose assets. Save detailed design work, project-specific prompts, code, art, menus and levels for the jam.</li>
          <li><strong>Reuse</strong> general tools, open-source libraries or reusable assets you have the rights to use. Disclose substantial reuse and credit third-party work. A reusable camera system qualifies. Bringing over levels built for this game does not.</li>
          <li><strong>Start fresh.</strong> Continuing an earlier prototype, reskinning a release or remastering an existing game is ineligible. A sequel must be a genuinely new game begun during the jam.</li>
          <li><strong>Keep dated evidence</strong> such as version history, screenshots or exports. Organizers may request it privately. A new itch.io listing alone does not establish a development date.</li>
        </ul>
        <p>Choose any engine, language, genre, art style or player count. Select every AI tool you used, including ideas, autocomplete, debugging, code, art, writing, audio, cover images and trailers. Choose Other to name an unlisted tool, or None if you used no AI. You must have the rights to everything you include. You can make an original character inspired by Asmongold. Do not use his name, likeness, voice, AI imitation or marks without prior written permission. The jam does not grant it.</p>
        <p>Unsure about a project? Describe what already exists and what you plan to build in <strong>#submission-support</strong>. Do not post project links or files. See <a href="#/team">organizer contacts</a> and check <strong>#announcements</strong> for official updates.</p>`],
      ['Teams and individual consent',`<p>Each creator signs in with Discord. Twitch is optional. For itch.io entries, only the representative links the publishing account. Once entry opens, use the private team codes in <a href="#/submit">My entry</a> so everyone can accept the terms individually. Check the final roster before submitting. It locks on first submission. The site checks the representative and every confirmed teammate. One failed Discord age check blocks the entry.</p>
        <p><a href="#/team">Find a team and see all the steps</a>.</p>`],
      ['Choose a platform for review',`<p>Publish a new public itch.io or Spawn game page dated January 1, 2027 or later. Keep the game free to play throughout the event, without a purchase or paid subscription.</p>
        ${buildPaths(hosted)}
        <p><strong>itch.io packaging.</strong> Use the free main download on itch.io. External downloads and uploads marked as demos are ineligible. Use stored or Deflate compression with up to 10,000 entries, 512 MiB per file and 200× expansion per file and overall. No passwords, embedded archives, disk images or file links.</p>
        <p><strong>Engine exports.</strong> ${packaging} For help, share your engine, export format and error text in ${channelLink('submission-support')}. Keep files and download links private.</p>
        <p>When submitting an itch.io game here, you authorize the jam to download, scan and periodically recheck your ZIP. ${hosted?'The scanner records the original upload, calculates a SHA-256 fingerprint on the first verified download and compares later downloads against it. No local file selection is needed. ':''}Organizers check the ZIP against the size and SHA-256 recorded for that revision. Keep the ZIP unchanged. A new build or entry edit requires another scan and approval. Listings can change between checks. A clean scan cannot guarantee safety.</p>
        <p><strong>Spawn ownership.</strong> Submit the public page, such as <code>https://www.spawn.co/@handle/game</code>. After submitting, copy the exact line from <a href="#/submit">My entry</a> (<code>Jam verification AJ27-…</code>). Use the publishing account to post it as a public note or reply on your game. Add no rating, links or keys. Return to My entry to check it. You can remove the post after success. Repeat after edits. Only if automatic verification is unavailable, put the code in the public description or changelog for staff review.</p>
        <p>Staff review rights, safety and free access in isolation. The jam cannot hash or scan the hosted build. We check the public Spawn project, publisher ID, original date, version and listing details at submission and review. Approved games rotate through checks, aiming for once an hour when the queue and Spawn allow. Confirmed changes to the publisher, update time or reviewed details trigger a hold. Evidence expires after 24 hours without verification. Holds need staff review and do not automatically ban you.</p>
        <p><strong>Both platforms.</strong> Provide at least <strong>15 minutes of gameplay</strong> with a clear beginning and ending. Repeated matches, roguelike runs and procedurally generated content count. Reviewers must be able to play without installing extra runtimes, using a webcam or VR headset, or creating a separate login. Explain any multiplayer setup. Make the game suitable for livestreaming. Malware, credential collection, hidden downloads and requests to disable security software are prohibited. <a href="#/safety">Report suspicious entries privately.</a></p>
        <p>Only you and the organizers can see the listing and build details on the jam site. You may add private links to the same game on Steam, Epic Games Store and GOG. Submitted listing addresses are locked.</p>`],
      ['Submit by January 28',`<p>${entryStatus(config)} Joining Discord, saving a draft or posting footage does not enter your game. Use the <a href="#/submit">entry form</a> and include the following materials.</p>
        <ul><li>Title, developer or team name, team credits and a private contact. Keep links in the designated URL fields.</li>
        <li>Game page, description, genre, controls, setup instructions and estimated playtime.</li>
        <li>For itch.io only · ${hosted?'One free ZIP on the linked itch.io page. We check the file and its fingerprint automatically.':'The size and SHA-256 of the ZIP on itch.io, calculated locally when you choose the file.'}</li>
        <li>A cover image (the YouTube thumbnail can be used automatically) and a YouTube or Vimeo trailer lasting <strong>no more than 60 seconds</strong>, including <strong>at least 30 seconds of unedited gameplay</strong> in total. Several unedited clips can count. Play the embedded video to detect its length. Enter the unedited gameplay time in whole seconds. Keep both the trailer and its description free of download links, QR codes, external instructions and directions to download elsewhere.</li>
        <li>Asset and AI disclosures, plus your channel link if entering the creator award.</li></ul>
        <p>After submitting, put the verification code in your public itch.io game description or complete the Spawn proof check above. You can update your entry until <strong>January 28 at 11:59 PM Central Time</strong>. Only update the same game. Withdrawing does not let you submit a different game.</p>
        <p>After the deadline the game stays locked. Only the submitter can report a missing AI disclosure for correction privately through <strong>/ticket → Entry</strong>. Staff can approve and log an exceptional disclosure-only correction. Get the Administrator’s permission before any urgent fix. Rechecks can pause eligibility. Only the Administrator can grant replacement voting time.</p>`],
      ['Community voting',`<p>Eligible jam Discord members can vote without Twitch or itch.io. Both rounds are based on gameplay trailers only. The site keeps game and store links out of public entries, finals and results. From January 29–31, watch trailers in the <a href="#/games">trailer gallery</a> and upvote or downvote approved entries. Rankings consider positive and negative votes and how many people rated each game. The top 30 eligible games advance. Standings stay hidden through the showcase and final vote. You can browse trailers in random order or by title.</p>
        <p>On February 1, watch the live showcase on <a href="https://www.twitch.tv/zackrawrr" rel="noopener noreferrer">Twitch</a> or <a href="https://kick.com/asmongold" rel="noopener noreferrer">Kick</a>. Qualifying votes reset. After the showcase, each verified voter can choose up to three different finalists. The three highest vote totals win the community prizes. At the cutoff or for a prize, the panel scores the tied games against the rubric to choose its favorite.</p>`],
      ['Prize verification',`<p>Cross Realm, Inc. contacts potential prize recipients privately after the contest. Voters do not need to provide ID to vote. Never send ID, tax forms or payment information through Discord, email or support tickets. <a href="#/privacy">How the jam handles your details</a>.</p>`],
      ['Judges’ choice',`<p>Organizers review the submitted game, trailer and description before approval. The panel independently awards $10,000 to one finalist using these weights.</p>${rubric}`],
      ['Content creator award',`<p>For the separate 5,000 gifted subscriptions, register an established Twitch, Kick or YouTube livestreaming channel when submitting. That channel must have at least <strong>500 followers</strong> (subscribers on YouTube) and be eligible to receive gifts. You must contribute meaningfully to making the game. Organizers review channel ownership, your contribution and gift eligibility.</p>
        <p>We check linked Twitch and verified YouTube counts at entry and again before the award. For YouTube, put the proof code from <a href="#/submit">My entry</a> in your public channel description. You can remove it once verified. We cannot award gifted subscriptions if the count is hidden or unavailable. For Kick, staff must document at least 500 followers. Leave the award channel blank to enter for cash prizes only.</p>
        <p>Only a Twitch award application requires linking Twitch. You can enter for the cash prizes with no following. Voters only need Discord.</p>
        <p>The panel considers every eligible creator entry, including games outside the top 30. A game can win multiple awards. <a href="#/prizes">See the prize breakdown →</a></p>`],
      ['Fair play',`<p>You and your teammates can vote for your own game in both rounds. Streamers may ask viewers to vote for their entry. Be clear about your role. No rewards, vote swaps, bots, alternate accounts or coordinated fraud. Stream development, recruit teammates and ask for feedback on footage. Share progress with <strong>#asmongamejam</strong>. When voting opens, use <strong>Share trailer</strong> to send viewers to your jam entry.</p>
        <p>Keep builds, installers, archives, store pages and download links out of the jam Discord. Do not ask jam members to playtest, including by direct message. Keep QR codes, offsite directions and requests to DM for a build out of trailers, descriptions, thumbnails, cover art, overlays and end cards. Read the <a href="#/safety">community safety guide</a> before sharing.</p>
        <p>Only authorized reviewers, judges and production staff may receive playable copies through the jam. The jam can broadcast and archive footage. Read the <a href="#/terms">participation guidelines</a>.</p>
        <p>Organizers may request development evidence, investigate unusual activity, invalidate fraudulent votes and disqualify rule violations.</p>`]
    ]
  },
  team:{
    label:'Teams',title:'Find a team',
    intro:'Meet collaborators in the jam Discord. Post once, keep replies together in a thread and change the tag when your team is full.',
    notice:config.competitionPending||config.phase==='upcoming'||config.phase==='preview'?'You can recruit now. Game-specific work begins January 1, 2027. Team confirmation becomes available when entries open.':config.phase==='submission'&&!config.controls?.entries?'Confirm your roster in My entry before the first submission. A team code alone does not complete consent.':'Team changes are closed. Check the official announcements for updates.',
    sections:[
      ['Start a recruitment thread',`<p>Choose <strong>Join Discord</strong> above if you are not a member. In ${channelLink('looking-for-team')}, open <strong>Threads</strong> and search for a tag. To recruit, post once and choose <strong>More (⋯) → Create Thread</strong> on your message. Start the thread title with the same tag and a short project name. When your roster is full, update the post and title to <strong>[Team Complete]</strong>.</p>
        ${teamTool()}
        <p>Paste the template into Discord and replace the prompts with your details. Keep personal information, portfolio links, files, free-tool referrals and requests to test a build out of the post. Agree on a contact method before messaging privately.</p>`],
      ['Agree on roles and prizes',`<p>Work solo or in a team of any size. One person may enter one game. Decide who will submit, own the itch.io or Spawn listing and handle communications. Agree on contributions, credit, rights and any prize split in writing. Read the <a href="#/terms">participation guidelines</a>.</p>
        <p>Use separate accounts. Never give a teammate passwords, login codes, payment information or remote access to your computer.</p>`],
      ['Confirm each teammate',`<p>When submissions are open, each creator must use an eligible Discord account, verify jam membership and individually confirm age and the terms. Only the representative links the itch.io account for an itch.io entry. Spawn entries do not require one.</p>
        <ol>
          <li><strong>Representative.</strong> In <a href="#/submit">My entry</a>, enter your title and team name. Create one private single-use team code per teammate. It expires after 24 hours or at the entry deadline, whichever comes first. Give each code only to its intended recipient through a contact method you both agreed on.</li>
          <li><strong>Teammate.</strong> Sign in yourself at joinaigamejam.com. Open My entry, choose <strong>Join with a team code</strong> and check the code. Verify the correct game and team before confirming your age and accepting the terms. Never enter a code from a stranger.</li>
          <li><strong>Before submitting.</strong> Refresh the team and cancel unused codes. You can leave a team or remove a teammate before submission. Resolve any changes before the representative submits. The roster locks on first submission. Withdrawing does not unlock an entry for a different game.</li>
        </ol>`],
      ['Get help from organizers',`<p>Use <strong>/staff</strong> in the jam Discord. Check the <strong>Jam Organizer</strong> role and verify updates in ${channelLink('announcements')}. Ask about eligibility in ${channelLink('submission-support')} or site issues in ${channelLink('technical-support')}. For a suspicious offer, <a href="#/safety">follow the private reporting steps</a>. Never forward a file, code or untrusted link.</p>`]
    ]
  },
  safety:{
    label:'Safety',title:'Community safety',
    intro:'Community voting is based exclusively on gameplay trailers. You never need to download, install, launch or play a submitted game to vote.',
    notice:'Do not open unsolicited files, follow download instructions or accept playtesting requests from other participants. Competition approval and malware scans cannot guarantee that a game or external file is safe.',
    sections:[
      ['Report a concern',`<p>${reporting(config)}</p>
        <p>Describe what happened. Include the entry title, a joinaigamejam.com trailer link or a jam Discord message link if available. For a video, include the timestamp. Never forward a suspicious link or file, post private information, or share passwords or login codes.</p>`],
      ['Rights, removal and private reports',`<p>Email Cross Realm, Inc. privately for a <a href="mailto:partnerships@crossrealm.com?subject=IP%20Complaint">copyright or rights complaint</a>, an <a href="mailto:partnerships@crossrealm.com?subject=Intimate%20Image%20Removal">intimate image removal request</a> or a <a href="mailto:partnerships@crossrealm.com">privacy or security concern</a>. Identify the location without sending the image, a game file, identity documents or credentials. Report urgent safety issues immediately. Read the <a href="#/privacy">privacy information</a> for more about your data.</p>`],
      ['Watch and vote here',`<p>Open the <a href="#/games">trailer gallery</a> and use the embedded player. Vote on what the footage shows in both rounds. If a trailer asks you to scan a QR code, install a tool, follow a link or contact someone for a build, stop and report it. Ignore direct messages asking you to take extra steps to vote.</p>`],
      ['Clean a trailer link for Discord',`<p>Use the jam entry link when available. For feedback before publication, post a direct video URL on its own line in <strong>#trailers</strong> or <strong>#work-in-progress</strong>. Extra tracking or sharing parameters may cause Discord to block a valid video.</p>
        ${linkTool()}`],
      ['Share footage for feedback',`<p><strong>Posting a clip does not submit a game or confirm eligibility.</strong> Use <a href="#/submit">My entry</a> to submit and check your review status.</p>
        <p>Discuss the footage, controls on screen, art, sound and pacing. Share official jam entry links or permitted YouTube and Vimeo trailers only where the channel allows them. Include screenshots in your footage where useful. Keep descriptions, thumbnails, covers, overlays and end cards free of QR codes, download directions and invitations to DM for a build.</p>
        <p>Do not distribute game files, installers, archives, storefront links, file-sharing links or browser builds in the jam Discord. Do not solicit playtests from members or send unsolicited requests by DM. Report suspicious requests privately, even if they come from a familiar account.</p>
        <p>Ask coding questions once in <strong>#programming</strong>. Keep replies in the same thread. Do not post referral promotions or repeat the same pitch in multiple channels. Avoid offers of free access that ask you to follow a profile link. Never share account credentials, private team codes or a game build in a public thread.</p>`],
      ['Submitting a game',`<p>Use <a href="#/submit">the entry form</a> for your itch.io or Spawn listing and optional Steam, Epic Games Store and GOG product pages. The jam keeps these links out of public entries, finalist pages and results. Listings on other platforms may still be public. Organizers review itch.io builds in isolation and document checks for hosted Spawn entries separately. See the <a href="#/rules">competition rules</a> for build requirements.</p>`]
    ]
  },
  terms:participation,
  privacy
});

export function infoPage(route,config={}) {
  const pages=pagesFor(config.hostedScans,config);
  const page=pages[route];
  const active=config.phase==='submission'&&!config.competitionPending&&!config.controls?.entries;
  return `<div class="jam-info wrap">
    <div class="ji-kicker">AI Game Jam · 2027</div>
    <h1>${page.title}</h1><p class="ji-intro">${page.intro}</p>
    <nav class="ji-tabs" aria-label="Event information">${Object.entries(pages).map(([key,{label}])=>
      `<a href="#/${key}" ${key===route?'aria-current="page"':''}>${label}</a>`).join('')}</nav>
    <div class="ji-layout"><article>
      <div class="ji-notice"><span aria-hidden="true">!</span>${page.notice}</div>
      ${page.sections.map(([title,body],i)=>`<section><h2><span aria-hidden="true">${String(i+1).padStart(2,'0')}</span>${title}</h2>${body}</section>`).join('')}
    </article>
    <aside>${route==='team'?`<div class="ji-kicker">Team checklist</div><strong>One entry</strong><p>One representative per team. Each teammate confirms individually.</p>
      <a class="btn btn-primary" href="#/submit">${active?'My entry':config.competitionPending||config.phase==='upcoming'||config.phase==='preview'?'Prepare a draft':'View entry'}</a>`:route==='safety'?`<div class="ji-kicker">Official jam site</div><strong>Watch here</strong>
      <p>Use joinaigamejam.com for voting and submissions. Check <b>/safety</b> in the jam Discord for help.</p>
      <a class="btn btn-primary" href="#/games">Trailer gallery</a>`:`<div class="ji-kicker">Entry deadline</div><strong>January 28</strong>
      <p>11:59 PM Central Time<span class="jg-time">Your time · ${localTime(entryDeadline)}</span></p>
      ${config.competitionPending?'<p>Entries and voting aren’t open yet. Drafts stay in this browser.</p>':''}
      <a class="btn btn-primary" href="#/submit">${config.competitionPending?'Prepare a draft':active?'Submit your game':['voting','showcase','finals','results'].includes(config.phase)?'View entry':'Prepare your entry'}</a>`}
      <div class="ji-links"><a href="#/schedule">Event schedule <span>→</span></a><a href="#/prizes">Prizes <span>→</span></a><a href="#/faq">FAQ <span>→</span></a></div></aside>
    </div></div>`;
}
