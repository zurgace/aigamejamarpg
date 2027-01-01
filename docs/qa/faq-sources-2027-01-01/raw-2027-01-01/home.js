import {gamepad,book,calendar,hour,spark,arrow} from './icons.js'
import {heroEffects,numberChanged} from './effects.js'
import {reporting} from './info.js'
import {JAM_FAQ} from './community.js'
import {channelLink} from './community-ui.js'
import {buildStart,voteStart,voteEnd,entryDeadline,localTime,entryStatus,buildPaths} from './entry-guide.js'
export {wireCommunity} from './community-ui.js'
const times=[buildStart,voteStart,voteEnd]
const steps=()=>[
 ['JAN 01','Start building','Game-specific work begins at midnight CT (06:00 UTC). Existing games are ineligible.',localTime(buildStart)],
 ['JAN 28','Entry deadline','Submit the finished game, trailer and cover image by 11:59 PM CT.',localTime(entryDeadline)],
 ['JAN 29–31','Watch & vote','Vote on trailers from midnight Jan 29 through 11:59 PM Jan 31 CT.',localTime(voteStart)+' – '+localTime(voteEnd-60_000)],
 ['FEB 01','Live finals','Watch the top 30 on <a href="https://www.twitch.tv/zackrawrr" rel="noopener noreferrer">Twitch</a> or <a href="https://kick.com/asmongold" rel="noopener noreferrer">Kick</a>. A fresh vote decides the top three.','Twitch and Kick']
]
const prizes=[
 ['1st place','$50,000','Community vote'],['2nd place','$25,000','Community vote'],['3rd place','$15,000','Community vote'],['Judges’ choice','$10,000','Judging panel'],['Best creator game','5,000 gifted subs','500+ followers on one eligible channel']
]
const questions=config=>{
  const {hostedScans:hosted,competitionPending}=config
  const links={
    signup:' <a href="#/submit">Open My entry</a>, read the <a href="#/terms">participation guidelines</a> and check the <a href="#/privacy">privacy notice</a>.',
    countries:' Check the <a href="#/terms">participation guidelines</a>.',
    discord:' See <a href="#/privacy">account permissions</a>.',
    start:' <a href="#/rules">Read the start rule</a>.',
    timezone:' <a href="#/schedule">See the event schedule</a>.',
    story:' Open '+channelLink('submission-support')+'.',
    setup:' Open '+channelLink('submission-support')+'.',
    matches:' Open '+channelLink('submission-support')+'.',
    fan:' Ask in '+channelLink('submission-support')+'.',
    likeness:' <a href="#/terms">Read the participation guidelines</a>.',
    platform:' Open '+channelLink('submission-support')+'.',
    team:' <a href="#/team">Find teammates and get a recruitment template</a>.',
    accounts:' Use <strong>/verify</strong> in the jam server to check your account.',
    identity:' Read <a href="#/terms">prize verification guidance</a>.',
    invite:' <a href="#/submit">Check My entry</a>.',
    ownership:' See the <a href="#/terms">participation guidelines</a>.',
    verification:' <a href="#/submit">Open My entry</a>.',
    entry:' <a href="#/submit">Check My entry</a>.',
    judging:' Read <a href="#/rules">how judging works</a>.',
    creator:' <a href="#/rules">Check the creator requirements</a>.',
    download:' <a href="#/games">Watch trailers</a> or <a href="#/safety">read the safety guide</a>.',
    prize:' See the <a href="#/terms">participation guidelines</a>.',
    audience:' <a href="#/prizes">View the prize breakdown</a>.',
    zip:hosted?' The jam retrieves the ZIP from itch.io. You don’t have to select or upload a local file.':hosted===false?' Choose the same local ZIP to calculate its size and SHA-256.':'',
    staff:' Visit '+channelLink('announcements')+', '+channelLink('submission-support')+' or '+channelLink('technical-support')+'.',
    feedback:' <a href="#/safety">Clean a trailer link</a> or open '+channelLink('work-in-progress')+' to share footage.',
    deadline:' See the <a href="#/schedule">event schedule</a>.'
  }
  return [
    ...(competitionPending?[[ 'Can I submit or vote yet?','Entries and voting aren’t open yet. You can <a href="#/submit">prepare a draft</a> without signing in. Drafts stay in this browser. Return here to submit once entries open. Signing in or linking an account does not enter the competition.','registered account open pending draft sign up' ]]:[]),
    ...JAM_FAQ.map(({id,q,a,keywords})=>[q,a+(links[id]||''),keywords]),
    ...(hosted?[[ 'How does the automatic scan work?',
      'For itch.io entries, authorize itch.io in <a href="#/submit">My entry</a>. With your permission, the scanner downloads the ZIP from itch.io, checks the pinned file, records its SHA-256 fingerprint, scans for threats and periodically checks for changes. Disconnecting suspends eligibility. See <a href="#/privacy">privacy details</a> for permissions and rechecks. Organizers review builds separately. A clean scan cannot guarantee safety. Spawn games use a separate hosted review and have no ZIP scan.' ]]:[]),
    ['How do I report an unsafe entry?',reporting(config)+' Explain what happened. Include the entry title, a jam entry link or a message link from the jam Discord. Never forward suspicious files or links. <a href="#/safety">Read the safety guide</a>.'],
  ]
}
function faq(config){
  const entries=questions(config)
  return `<section class="section wrap faq" id="faq" data-faq aria-labelledby="faq-heading">
    <h2 class="sectiontitle" id="faq-heading">${spark} FAQ ${spark}</h2>
    <div class="jc-search">
      <label for="jc-query">Search the jam FAQ</label>
      <div><input id="jc-query" data-faq-query type="search" maxlength="100" autocomplete="off" placeholder="Try “old game”" aria-controls="jc-questions"><button type="button" data-clear-faq disabled>Clear</button></div>
      <div class="jc-filters" aria-label="Suggested searches" role="group">
        ${['January 1','Teams','Trailer','Spawn','ZIP','Voting','Prizes','Ownership'].map(t=>'<button type="button" data-faq-topic="'+t+'">'+t+'</button>').join('')}
      </div>
      <div role="status" data-faq-count>${entries.length} answers</div>
    </div>
    <div id="jc-questions">${entries.map(([q,a,keywords=''])=>`<details data-keywords="${keywords}"><summary>${q}</summary><p>${a}</p></details>`).join('')}</div>
    <p class="jc-contact">Need a ruling? Join Discord and ask in ${channelLink('submission-support')}. Use <strong>/staff</strong> to find the organizers. For safety issues, <a href="#/safety">report privately</a>.</p>
    <a class="more" href="#/rules">Read all rules ${arrow}</a>
  </section>`
}
const clockLabels=['Jam starts in','Entries close in','Voting ends in','Live finals']
export function eventClock(now,phase,competitionPending=false,votingPaused=false) {
  if(competitionPending&&now>=times[0])return {label:'Drafts only',values:null}
  if(phase==='finals'&&votingPaused)return {label:'Final vote paused',values:null}
  let stage=times.findIndex(t=>t>now)
  if(stage===-1 || ['showcase','finals','results'].includes(phase))stage=3
  const secs=stage===3?0:Math.ceil((times[stage]-now)/1000)
  return {
    label:competitionPending?'Building starts in':phase==='results'?'Winners announced':phase==='finals'?'Final vote open':clockLabels[stage],
    values:stage===3?null:[Math.floor(secs/86400),Math.floor(secs/3600)%24,Math.floor(secs/60)%60,secs%60]
  }
}
const clockAction=(phase,pending,votingPaused)=>pending?'<a class="btn btn-primary" href="#/schedule">View schedule →</a>':
  phase==='results'?'<a class="btn btn-primary" href="#/results">See results →</a>':
  phase==='finals'&&!votingPaused?'<a class="btn btn-primary" href="#/games">Choose your picks →</a>':
  '<a class="btn btn-primary" href="#/games">Watch trailers →</a>'
export function tick(){
  const el=document.getElementById('countdown')
  if(!el)return
  const phase=el.dataset.stage
  const pending=el.dataset.pending==='true'
  const votingPaused=el.dataset.votingPaused==='true'
  const {values,label:title}=eventClock(Date.now(),phase,pending,votingPaused)
  const label=el.querySelector('.when')
  if(label.textContent!==title)label.textContent=title
  const group=el.querySelector('.digits')
  if(!values){
    group.removeAttribute('role')
    if(!group.querySelector('a'))group.innerHTML=clockAction(phase,pending,votingPaused)
    return
  }
  group.querySelectorAll('b').forEach((n,i)=>{
    const number=String(values[i]).padStart(2,'0')
    if(n.textContent!==number){n.textContent=number;numberChanged(n)}
  })
}
export function accountDelay({accountsOpenAt},now=Date.now()){
  if(!Number.isSafeInteger(accountsOpenAt)||accountsOpenAt<=now||accountsOpenAt>8640000000000000)return ''
  const time=new Intl.DateTimeFormat('en-US',{timeZone:'America/Chicago',dateStyle:'long',timeStyle:'short'}).format(accountsOpenAt)
  return 'Sign-in is scheduled for '+time+' CT.'
}
export function home(config,now=Date.now()){
  const pending=Boolean(config.competitionPending)
  const votingPaused=Boolean(config.controls?.voting)
  const clock=eventClock(now,config.phase,pending,votingPaused)
  const playing=!pending&&['voting','showcase','finals'].includes(config.phase),finished=!pending&&config.phase==='results'
  const draftsOnly=pending||['preview','upcoming'].includes(config.phase)
  const paused=config.phase==='submission'&&config.controls?.entries
  const primary=draftsOnly?'Start a draft':finished?'View results':config.phase==='showcase'||(playing&&config.controls?.voting)?'Watch trailers':playing?'Watch & vote':config.entry?'My entry':paused?'Prepare a draft':'Enter the jam'
  return `<section class="hero" aria-labelledby="title">
    ${heroEffects()}
    <div class="wrap hero-inner"><div class="copy">
      <div class="dates">${calendar} Jan 1 – Feb 1, 2027</div>
      <h1 id="title"><span>Asmongold’s</span> <strong>AI Game Jam</strong></h1>
      <p>Build the most fun game you can in 28 days.<br>Compete for <b>$100,000</b> and <b>5,000 gifted subs.</b>${pending?'<br><small>Entries and voting aren’t open yet.</small>':''}</p>
      <div class="hero-actions"><a class="btn btn-primary" href="#/${finished?'results':playing?'games':'submit'}">${gamepad} ${primary}</a><a class="btn btn-secondary" href="#/rules">${book} View rules</a></div>
    </div></div>
  </section>
  <section class="timer-band" aria-label="${clock.values?'Event countdown':'Event status'}">
    <div id="countdown" class="wrap timer" data-pending="${pending}" data-voting-paused="${votingPaused}" data-stage="${['finals','results','showcase'].includes(config.phase)?config.phase:''}">
      <div class="timer-label">${hour}<span class="when">${clock.label}</span></div>
      <div class="digits"${clock.values?' role="timer"':''}>${clock.values?['Days','Hours','Mins','Secs'].map((l,i)=>`<div><b>${String(clock.values[i]).padStart(2,'0')}</b><small>${l}</small></div>`).join('<i>:</i>'):clockAction(config.phase,pending,votingPaused)}</div>
      <a href="/jam.ics" class="cal" download="AI-Game-Jam-2027.ics">${calendar} Add to calendar</a>
    </div>
  </section>
  <section class="jc-start wrap" aria-label="Jam participation">
    <div><h2>${draftsOnly?'Planning your entry':finished?'The jam has ended':playing?'Watch the trailers':paused?'Submissions paused':'Ready to enter?'}</h2>
      <p>${draftsOnly?'Start game-specific work on January 1 at midnight CT ('+localTime(buildStart)+' your time). '+entryStatus(config):finished?'Find the published awards and revisit the finalists.':playing?(config.controls?.voting?'Voting is paused. ':'')+'Voters need Discord only. No downloads.':paused?entryStatus(config):'Verify your jam Discord membership. Submit by January 28 at 11:59 PM Central.'}</p></div>
    <nav aria-label="Jam resources"><a href="#/team">Find a team ${arrow}</a><a href="#/faq">Search FAQ ${arrow}</a><a href="#/safety">Share safely ${arrow}</a></nav>
    ${playing||finished?'':`<div class="jg-compare"><h3>Choose one platform for review</h3>${buildPaths(config.hostedScans)}
      <p>Joining Discord, sharing footage and saving a draft do not submit an entry. A showcase does not confirm eligibility. <a href="#/rules">See all build requirements →</a></p></div>`}
  </section>
  <section class="section wrap prizes" id="prizes">
    <h2 class="sectiontitle">${spark} Prize pool ${spark}</h2>
    <p class="intro">$100,000 in cash and 5,000 gifted subscriptions. One game can win multiple awards. Cross Realm, Inc. will contact potential prize recipients privately. <a href="#/rules">See award requirements</a>.</p>
    <div class="podium">${prizes.slice(0,3).map(([a,b,c],i)=>`<article class="award place-${i}"><img src="/assets/cup.svg" width="68" height="68" alt=""><h3>${a}</h3><strong>${b}</strong><small>${c}</small></article>`).join('')}</div>
    <div class="extras">${prizes.slice(3).map(([a,b,c])=>`<article>${spark}<div><h3>${a}</h3><small>${c}</small></div><strong>${b}</strong></article>`).join('')}</div>
    <a class="more" href="#/rules">How judging works ${arrow}</a>
  </section>
  <div class="schedulebg"><section class="section wrap" id="schedule">
    <h2 class="sectiontitle">${spark} Jam schedule ${spark}</h2>
    <p class="intro">${pending?'Planned dates · ':''}January 1 – February 1, 2027 · Central Time</p>
    <p class="jg-status">${entryStatus(config)}</p>
    <div class="timeline">${steps().map(([date,title,detail,local])=>`<article><span>${date}</span><h3>${title}</h3><p>${detail}</p><small>${local.includes('<time')?'Your time · ':''}${local}</small></article>`).join('')}</div>
    <div class="show-links"><a class="more" href="/jam.ics" download="AI-Game-Jam-2027.ics">${calendar} Add all four dates</a>
    ${pending?'':`<a class="more" href="#/show">Live finals presentation ${arrow}</a>`}</div>
  </section></div>
  ${faq(config)}`
}
