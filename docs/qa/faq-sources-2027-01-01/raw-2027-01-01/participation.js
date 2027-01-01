// Confirmed participation instructions and current service behavior only.
const contact='<a href="mailto:partnerships@crossrealm.com">partnerships@crossrealm.com</a>';
export const participation={
  label:'Participation',title:'Taking part in the jam',
  intro:'Cross Realm, Inc. administers Asmongold’s $100,000 AI Game Jam. Entry and voting are free.',
  notice:'Signing in, joining Discord or preparing an entry does not enter you in the competition or record acceptance of terms.',
  sections:[
    ['Who can participate',`<p>Entrants and voters must be at least 18 and of legal age where they live. Use your own Discord account created before December 1, 2026 at midnight Central. Join through this site or sign in to verify existing membership.</p>
      <p>Each creator must independently agree to the terms when participating. Voters must also confirm age and accept the terms before voting. Read the <a href="#/rules">competition rules</a> and <a href="#/privacy">account and privacy information</a>.</p>`],
    ['Entering a game',`<p>Each person may enter one game, alone or on one team. Confirm your <a href="#/team">team roster</a> before the first submission. You can revise the same game until the deadline. You cannot switch to another game.</p>
      <p>Use material you have the rights to use. List all AI tools and how you used them, including work on ideas and trailers, or select None. Keep dated evidence of your work.</p>`],
    ['Review and broadcasting',`<p>The jam limits access to playable copies to authorized review, judging and production. Public voting uses trailers only. The jam keeps storefront and download links private even after voting. Gameplay and trailers may appear in broadcasts, clips and archives.</p>`],
    ['Voting and awards',`<p>Use one eligible Discord account. You may vote for your own game and ask viewers to support it. Do not buy, trade or reward votes or use bots or more than one account. Standings stay hidden during voting.</p>
      <p>Twitch is optional. Only a Twitch channel entered for the <a href="#/prizes">gifted subscription award</a> requires linking Twitch. Cross Realm, Inc. contacts potential prize recipients privately after the event.</p>`],
    ['Contact the Administrator',`<p>Contact Cross Realm, Inc. at ${contact} for questions about eligibility, rights or prizes. Use the <a href="#/safety">safety guide</a> to report a concern. Never send identity documents, tax forms, bank details or sign-in codes by email or through Discord.</p>`]
  ]
};

export const privacy={
  label:'Privacy',title:'How the jam uses your information',
  intro:'Cross Realm, Inc. handles privacy and security requests for the jam. Contact '+contact+'.',
  notice:'You can read the rules and prepare an entry without signing in. Until you submit, your saved entry text stays in this browser.',
  sections:[
    ['Discord and sign-in',`<p>We use your Discord account ID and username, calculate the account creation date from the ID and check jam server membership. Join Discord separately asks to add you to the server. The bot checks the account cutoff and records enforcement activity. Discord maintains the ban list.</p>
      <p>Sign-in uses a one-hour session. Cloudflare hosts the site. Turnstile helps protect joins, entries and unusual voting activity. We use hashed network identifiers for rate limits and to investigate suspicious voting.</p>`],
    ['Optional channels',`<p>Linking Twitch shares your channel ID and name. You can disconnect in the account menu. Once you participate as a creator, a linked Twitch ID stays reserved to prevent reuse. We do not save Discord or Twitch access tokens in the event database.</p>
      <p>For the gifted subscription award we check channel ownership and follower or subscriber counts. Twitch and YouTube checks record the channel, result, count when available and check time. YouTube verification reads your public description for a proof code. Kick uses staff review.</p>`],
    ['Publisher access',`<p>For itch.io entries only, the submitting creator authorizes access to a profile, private projects and earnings, and downloads for games they develop, own or can get free. The jam uses this permission for the submitted game. The scanner retrieves the ZIP, checks it for threats and records its fingerprint for rechecks. The grant is encrypted until you disconnect or February 8, 2027 at midnight Central, whichever comes first.</p>
      <p>Disconnect through the account menu or <a href="#/submit">My entry</a>. This suspends an itch.io entry and stops checks. Its account ID remains reserved. Reconnecting requires a fresh scan and review. Spawn uses public project, maker, ownership proof and version information without an itch.io grant.</p>`],
    ['Private team confirmations',`<p>The representative sees teammate Discord names and confirmation status. We record individual confirmations, including the version, time and age confirmation, to enforce one entry per person. Voting records are linked to your Discord account. Staff can review activity and investigate abuse.</p>`],
    ['Public and private information',`<p>Approved titles, credits, descriptions, cover art, trailers and disclosures can be public. Keep personal information out of public fields. The jam does not publish your private roster, contact details, storefront links, files, individual votes or support messages. Publisher pages and proof posts may be public on their own platforms.</p>
      <p>Only the Administrator and necessary legal, accounting or specialist providers handle private identity or payment paperwork. Never send it through the jam form, Discord, tickets or email.</p>`],
    ['Browser storage and video',`<p>The browser saves your entry text and display preferences locally. Private contact details, confirmations and ZIP files are excluded. Use Clear draft in My entry to remove locally saved text. A shared browser profile can expose saved text to others.</p>
      <p>Embedded players contact YouTube or Vimeo and may set cookies. YouTube features use the <a href="https://www.youtube.com/t/terms" rel="noopener noreferrer">YouTube Terms of Service</a> and <a href="https://policies.google.com/privacy" rel="noopener noreferrer">Google Privacy Policy</a>.</p>`],
    ['Questions, corrections and removal',`<p>Email ${contact} about your information or to request correction or removal. For a <a href="#/safety">security concern</a>, describe what happened without sending credentials, personal documents or files.</p>`]
  ]
};
