// Mirrors the Worker timestamps in src/phases.js. These are display times,
// not permission to submit. An entry also needs the server's active phase.
export const buildStart = Date.parse('2027-01-01T00:00:00-06:00')
export const voteStart = Date.parse('2027-01-29T00:00:00-06:00')
export const voteEnd = Date.parse('2027-02-01T00:00:00-06:00')
export const entryDeadline = voteStart - 60_000

export function localTime(instant) {
  const date = new Date(instant)
  const label = new Intl.DateTimeFormat('en-US', {
    month:'short',day:'numeric',hour:'numeric',minute:'2-digit',timeZoneName:'short'
  }).format(date)
  return `<time datetime="${date.toISOString()}">${label}</time>`
}

export function entryStatus({competitionPending,phase,controls,offline}) {
  if (offline) return 'Live status unavailable. You can still prepare a draft in this browser.'
  if (competitionPending) return 'Team confirmation and submissions are closed for now. No advance registration or draft required.'
  if (phase === 'submission') return controls?.entries ?
    'Team confirmation and submissions are paused. Keep working on your draft.' :
    'Team confirmation and submissions are open. Submit once your game is ready.'
  if (phase === 'upcoming' || phase === 'preview') return 'Team confirmation and submissions are closed for now. No advance registration or draft required.'
  return 'Team confirmation and submissions are closed.'
}

export const packaging = 'Unreal .pak, .ucas and .utoc files are checked by content. The extension alone does not disqualify a build. Nested archives and disk images can put it on hold.'

// This is information only. The submitted page URL still chooses the route.
export function buildPaths(hosted) {
  const zip=hosted?'Link the publishing account. The jam retrieves and scans your ZIP. ':
    hosted===false?'Choose the same ZIP in the form to calculate its fingerprint. ':''
  return `<div class="jg-paths" role="group" aria-label="Choose one game platform">
    <div>
      <b>itch.io</b><em>Windows PC or browser</em>
      <p>Publish one free standalone ZIP as your only upload. Include the playable export for a browser game. The game must work without installing extra software, including runtimes.</p>
      <strong>512 MiB compressed · 2 GiB unpacked</strong>
      <p>${zip}After submission, put your proof code in the game description.</p>
    </div>
    <div>
      <b>Spawn</b><em>Hosted browser game</em>
      <p>Publish the complete game for free on Spawn. It must run in the browser without downloads, installers or a separate login.</p>
      <strong>No ZIP or itch.io account needed</strong>
      <p>After submission, post the verification line as the game’s publisher. Check it in My entry. Staff review the hosted game separately.</p>
    </div>
  </div>`
}
