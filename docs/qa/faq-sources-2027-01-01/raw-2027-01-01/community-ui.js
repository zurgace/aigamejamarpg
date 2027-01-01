import {JAM_FAQ,JAM_TAGS,TRAILER_FORMATS,faqIntent} from './community.js'
import {parts, trailerURL} from './listings.js'

// Only existing channels in the event server. A member link never issues an invite.
const channels = {
  announcements:'1587449292485042176', rules:'1587449329726005269',
  'submission-support':'1587449947165429791', 'technical-support':'1587449917448790068',
  'looking-for-team':'1587449497062080562', 'work-in-progress':'1587449735814586379',
  trailers:'1587449766353047562', 'trailer-discussion':'1587449469492793474',
  safety:'1587892877265207399'
}
export function channelLink(name) {
  if(!Object.hasOwn(channels,name))throw new TypeError('Unknown channel')
  return '<a target="_blank" rel="noopener noreferrer" href="https://discord.com/channels/1587446251660644405/'+channels[name]+'">#'+name+'</a>'
}

export function cleanTrailerLink(raw) {
  if(typeof raw!=='string'||raw.length>1000)return ''
  const input=raw.trim(), direct=trailerURL(input)
  if(direct)return direct
  // Strict raw grammar first. The input is never requested, embedded or opened.
  const {host,path}=parts(input)
  if(!host||!path.includes('?'))return ''
  const [base,query,extra]=path.split('?')
  if(!query||extra!==undefined)return ''
  const seen=new Set()
  let id=''
  for(const pair of query.split('&')){
    const match=/^([a-z0-9_]+)=([a-zA-Z0-9_-]{1,128})$/.exec(pair)
    if(!match||seen.has(match[1]))return ''
    const [,key,value]=match
    seen.add(key)
    if(key==='v'){
      if(base!=='/watch'||!/^[-\w]{11}$/.test(value))return ''
      id=value
    }else if(!['si','feature','share','fl','fe','utm_source','utm_medium','utm_campaign'].includes(key)
      &&!(['start','t'].includes(key)&&/^\d{1,7}s?$/.test(value)))return ''
  }
  return trailerURL('https://'+host+base+(id?'?v='+id:''))
}

export function linkTool() {
  return `<div class="jc-tool" data-share-tool>
    <label for="jc-trailer">Clean a YouTube or Vimeo link</label>
    <p id="jc-note">Paste a public video URL. This removes sharing parameters on your device. It does not open or check the video.</p>
    <p>Use your own video ID in one of these formats.</p>
    <div class="jc-formats">${TRAILER_FORMATS.map(url=>'<code>'+url+'</code>').join('')}</div>
    <input type="url" maxlength="1000" id="jc-trailer" data-share-url aria-describedby="jc-note" autocomplete="off" spellcheck="false" autocapitalize="off" placeholder="Paste a video link">
    <div data-share-output hidden>
      <label for="jc-result">Link for Discord</label>
      <textarea id="jc-result" rows="2" data-copy-value readonly spellcheck="false"></textarea>
      <button type="button" data-copy-text>Copy clean link</button>
    </div>
    <div role="status" data-tool-status></div>
  </div>`
}

export function teamTemplate(tag) {
  if(!JAM_TAGS.includes(tag))return ''
  if(tag==='Team Complete')return '[Team Complete] Our roster is full. Thanks for your interest!'
  return '['+tag+']\n'+[
    'I can offer …','We need …','Genre or concept …','Engine and tools …',
    'Time zone and weekly availability …','Contact preference …','Reply in the thread.'
  ].join('\n')
}
export function teamTool() {
  return `<div class="jc-tool" data-team-tool>
    <label for="jc-team-tag">Recruitment tag</label>
    <select id="jc-team-tag" data-team-tag>${JAM_TAGS.map(t=>'<option>'+t+'</option>').join('')}</select>
    <label for="jc-message">Message template</label>
    <textarea rows="8" readonly id="jc-message" data-copy-value>${teamTemplate(JAM_TAGS[0])}</textarea>
    <button type="button" data-copy-text>Copy template</button>
    <div role="status" data-tool-status></div>
  </div>`
}

const common=new Set('a an am and are at be can could do does for have how i if in is it me my of on or our please should the there this to we allowed what when where which who will with would you your'.split(' '))
function words(str) {
  return str.normalize('NFKC').toLowerCase().replace(/\b(?:github|gitlab)\b/g,'repository')
    .replace(/\bjanuary first\b/g,'january 1').replace(/\bjan(?:uary)?\s+0?1(?:st)?\b/g,'january 1').match(/[a-z0-9]+/g)||[]
}
function searchTerms(query){
  const tokens=words(query.slice(0,100))
  // A place need not be a known keyword. Find the general eligibility answer
  // without trying to decide which places qualify. Avoid dates and “from scratch”.
  const phrase=tokens.join(' ')
  if(/\b(?:enter|join|participate|register|compete|vote|people|i am|i m|im) from (?!scratch\b|jan(?:uary)?\b|dec(?:ember)?\b|\d)\w|\b(?:live|reside|based|living|located) in \w/.test(phrase))return ['countries']
  return tokens.filter(w=>!common.has(w))
}
function matches(terms,source){
  return terms.every(t=>source.some(w=>w===t||t.length>=3&&(w.startsWith(t)||t.endsWith('s')&&w===t.slice(0,-1))))
}
const byHeading=new Map(JAM_FAQ.map(topic=>[topic.q,topic]))
function intendedQuestion(query){
  const id=faqIntent(query)
  return id&&JAM_FAQ.find(topic=>topic.id===id)?.q
}
export function matchFAQ(query,haystack){
  const intended=intendedQuestion(query)
  if(intended)return haystack.includes(intended)
  const terms=searchTerms(query)
  return terms.length?matches(terms,words(haystack)):!query.trim()
}
function filterFAQ(input){
  const region=input.closest('[data-faq]'),items=region.querySelectorAll('details')
  const phrase=words(input.value).join(' '), terms=searchTerms(input.value)
  const exact=phrase&&[...items].find(item=>words(item.querySelector('summary').textContent).join(' ')===phrase)
  const intended=!exact&&intendedQuestion(input.value)
  let shown=0
  for(const item of items){
    const heading=item.querySelector('summary').textContent
    // Search the answer without appended navigation labels such as “participation guidelines”.
    // Build instructions and site-only answers vary with the current configuration.
    const shared=byHeading.get(heading)
    const answer=shared&&shared.id!=='zip'?shared.a:item.querySelector('p').textContent
    const match=exact?exact===item:intended?heading===intended:
      !input.value.trim()||terms.length>0&&matches(terms,words(item.dataset.keywords+' '+heading+' '+answer))
    item.hidden=!match
    if(match)shown++
  }
  region.querySelector('[data-faq-count]').textContent=shown?shown+(shown===1?' answer':' answers'):'No matches. Try fewer words or use /staff in the jam Discord for an organizer.'
  region.querySelector('[data-clear-faq]').disabled=!input.value
}
async function copyText(tool){
  const value=tool.querySelector('[data-copy-value]'),status=tool.querySelector('[data-tool-status]')
  if(!value.value)return
  const text=value.value
  try{
    await navigator.clipboard.writeText(text)
    if(value.value===text)status.textContent='Copied.'
  }catch{
    if(value.value!==text)return
    value.focus()
    value.select()
    status.textContent='Text selected. Use your device’s Copy command.'
  }
}
// The SPA replaces the current view on navigation. Bind once to its persistent root.
export function wireCommunity(main){
  main.addEventListener('input',({target})=>{
    if(target.matches('[data-faq-query]'))filterFAQ(target)
    if(target.matches('[data-share-url]')){
      const tool=target.closest('[data-share-tool]'),result=cleanTrailerLink(target.value)
      tool.querySelector('[data-copy-value]').value=result
      tool.querySelector('[data-share-output]').hidden=!result
      tool.querySelector('[data-tool-status]').textContent=result?'Ready to copy. Post this link on its own line.':
        target.value.trim()?'Use a direct HTTPS link to one public YouTube or Vimeo video. No redirects or extra links.':''
    }
  })
  main.addEventListener('change',({target})=>{
    if(!target.matches('[data-team-tag]'))return
    const tool=target.closest('[data-team-tool]')
    tool.querySelector('[data-copy-value]').value=teamTemplate(target.value)
    tool.querySelector('[data-tool-status]').textContent=''
  })
  main.addEventListener('click',({target})=>{
    const filter=target.closest('[data-clear-faq],[data-faq-topic]')
    if(filter){
      const input=filter.closest('[data-faq]').querySelector('[data-faq-query]')
      input.value=filter.dataset.faqTopic||''
      filterFAQ(input)
      input.focus()
    }
    const copy=target.closest('[data-copy-text]')
    if(copy)copyText(copy.closest('.jc-tool'))
  })
}
