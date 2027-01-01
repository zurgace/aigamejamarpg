import {createRealm} from './realm.js'

const insect=`<svg aria-hidden="true" viewBox="0 0 28 20" shape-rendering="crispEdges" fill="#180f28">
  <path d="M1 4h7v2h3v2h2V4h-2V2h5v4h3V3h4v2h-2v3h4v2h2v6h-5v3h-2v-2h-3v3h-2v-3h-3v2h-2v-3H6v-2H4v-4h3V8H6V6H1z"/>
  <path fill="#dc7d30" d="M6 10h5V8h9v2h4v2h2v2h-4v1H8v-1H6z"/>
  <path fill="#99402c" d="M13 11h3v2h4v-2h4v3H13zM17 8h1v3h-1z"/>
  <path fill="#fff6b2" d="M7 10h3v3H7zM12 10h2v3h-2zM14 6h1V4h-1zM4 4h3v1H4z"/>
</svg>`
export function heroEffects(){
  return `<div class="fx-scene" aria-hidden="true"><div class="fx-art">
      <canvas class="fx-realm" width="1440" height="612" hidden></canvas>
    </div></div>
    <button type="button" class="fx-gear" data-settings aria-label="Motion and sound settings" aria-haspopup="dialog" title="Motion and sound">
      <svg width="20" height="20" viewBox="0 0 20 20" fill="currentColor" aria-hidden="true"><path fill-rule="evenodd" d="M1 4h3V2h6v2h9v2h-9v2H4V6H1zm5 0v2h2V4zM1 14h9v-2h6v2h3v2h-3v2h-6v-2H1zm11 0v2h2v-2z"/></svg>
    </button>
    <button type="button" class="fx-roach" aria-label="Catch the pixel roach" hidden>${insect}</button>`
}

export function motionLevel(mode,{reduced=false,saveData=false,lowPower=false}={}){
  if(reduced||mode==='off')return 'off'
  if(mode==='lite'||saveData||lowPower)return 'lite'
  return 'full'
}
const prefKey='jam-effects-v1'
export function preferences(raw){
  let stored
  try {stored=JSON.parse(raw)} catch {}
  return {mode:['auto','lite','off'].includes(stored?.mode)?stored.mode:'auto',sound:stored?.sound===true}
}

export function numberChanged(node) {
  if(node.ownerDocument.documentElement.dataset.motion!=='full' || node.ownerDocument.hidden || !node.animate)return
  const bounds=node.getBoundingClientRect()
  if(bounds.bottom<0||bounds.top>window.innerHeight)return
  node.animate([{transform:'translateY(-2px)',color:'#fff7d2'},{transform:'translateY(0)',color:'#ffdc3d'}],{duration:190,easing:'ease-out'})
}

// Opt-in and local. Count successful landscape draws, not display refreshes.
export function frameSample(times){
  if(times.length<2)return null
  const gaps=times.slice(1).map((value,i)=>value-times[i]).sort((a,b)=>a-b)
  const duration=times.at(-1)-times[0]
  if(duration<=0)return null
  return {fps:1000*gaps.length/duration,p95:gaps[Math.ceil(gaps.length*.95)-1],
    stalls:gaps.filter(ms=>ms>100).length}
}
function speedTest(settings){
  const section=settings.querySelector('#fx-benchmark')
  if(!section)return {reset(){},available(){},record(){}}
  const start=settings.querySelector('#fx-test'),result=settings.querySelector('#fx-result')
  const hud=document.getElementById('fx-meter'),reading=document.getElementById('fx-reading')
  const close=document.getElementById('fx-stop')
  const note='Counts frames drawn on this device. Results stay on this page.'
  let samples,deadline,second=-1
  result.textContent=note
  function reset(){
    clearTimeout(deadline)
    samples=null;second=-1;hud.hidden=true
  }
  function finish(label){
    reset()
    result.textContent=reading.textContent=label
    close.textContent='Close'
    hud.hidden=false
  }
  close.onclick=reset
  start.onclick=()=>{
    reset()
    settings.close()
    window.scrollTo({top:0})
    samples=[]
    close.textContent='Stop'
    reading.textContent='Waiting for animation…'
    hud.hidden=false
    deadline=setTimeout(()=>finish('Test interrupted. Keep the illustration in view and try again.'),24000)
  }
  function record(now){
    if(!samples)return
    samples.push(now)
    const elapsed=now-samples[0]
    if(elapsed>=15000){
      const {fps,p95,stalls}=frameSample(samples)
      finish(fps.toFixed(1)+' FPS over 15s · 95% of frames within '+Math.ceil(p95)+' ms · '+stalls+' gaps over 100 ms')
    }else if(second!==Math.floor(elapsed/1000)){
      second=Math.floor(elapsed/1000)
      reading.textContent='Testing · '+(15-second)+'s remaining'
    }
  }
  return {reset,record,available(show){
    section.hidden=!show
    if(!show)reset()
  },pause(){if(samples?.length)reset()}}
}

export function setupEffects(toast){
  const root=document.documentElement,settings=document.getElementById('fx-settings')
  const mode=settings.querySelector('#fx-mode'),audio=settings.querySelector('#fx-audio')
  const meter=speedTest(settings)
  const explain=settings.querySelector('#fx-explain')
  const reduce=matchMedia('(prefers-reduced-motion: reduce)')
  let stored
  try {stored=localStorage.getItem(prefKey)} catch {}
  const prefs=preferences(stored)
  mode.value=prefs.mode
  audio.checked=prefs.sound
  const Engine=window.AudioContext||window.webkitAudioContext
  if(!Engine){
    audio.disabled=true; audio.checked=false
    settings.querySelector('#fx-sound-info').textContent='This browser does not support sound effects.'
  }
  let context,level,realm,scene,view,spot,eggTimer,retireTimer,taps=0,until=0
  const visibility=typeof IntersectionObserver==='function' ? new IntersectionObserver(entries=>{
    for(const entry of entries)if(entry.target===view)scene.toggleAttribute('data-idle',!entry.isIntersecting)
    animateScene()
  }):null
  function animateScene(){
    meter.available(Boolean(realm)&&level==='full')
    if(!scene||!realm)return
    if(level==='full'&&!document.hidden&&!scene.hasAttribute('data-idle'))realm.play()
    else {realm.pause();meter.pause?.()}
  }
  function apply() {
    level=motionLevel(prefs.mode,{reduced:reduce.matches,saveData:navigator.connection?.saveData,
      lowPower:(navigator.deviceMemory??8)<=2 || (navigator.hardwareConcurrency??8)<=2})
    root.dataset.motion=level
    explain.textContent=reduce.matches?'Your device requests reduced motion. Animations are off.':
      level==='full'?'Auto follows your device’s motion and data-saving preferences.':
      level==='lite'?'Ambient animation is paused. Buttons keep brief feedback.':'Decorative motion is off.'
    animateScene()
    if(level!=='full'){
      if(spot)spot.hidden=true
      clearTimeout(eggTimer)
    }
  }
  function save() {
    prefs.mode=mode.value; prefs.sound=audio.checked
    try {localStorage.setItem(prefKey,JSON.stringify(prefs))} catch {}
    apply()
  }
  // A short single-oscillator UI tick. Web Audio starts on an explicit gesture.
  function sound(success=false) {
    if(!audio.checked||!Engine||document.hidden||root.dataset.scene==='obs')return
    try {
      context??=new Engine()
      if(context.state==='suspended')context.resume().catch(()=>{})
      const source=context.createOscillator(),gain=context.createGain()
      const t=context.currentTime,end=t+(success ? .145 : .052)
      source.type='triangle'
      source.frequency.setValueAtTime(success?510:430,t)
      source.frequency.exponentialRampToValueAtTime(success?1130:225,end)
      gain.gain.setValueAtTime(.0001,t)
      gain.gain.exponentialRampToValueAtTime(.052,t+.005)
      gain.gain.exponentialRampToValueAtTime(.0001,end)
      source.connect(gain).connect(context.destination)
      source.start(t);source.stop(end+.008)
    } catch {
      audio.checked=false;save()
      settings.querySelector('#fx-sound-info').textContent='Sound could not start on this device.'
    }
  }
  function pop(target){
    if(!target?.isConnected||level!=='full'||document.hidden||!target.animate)return
    target.animate([{transform:'scale(1)'},{transform:'scale(1.035)'},{transform:'scale(1)'}],{duration:220,easing:'ease-out'})
  }
  function notify(text){
    if(!/^(Vote saved|Final pick saved|Entry sent for review|Saved|Winner revealed)\./.test(text))return
    sound(true)
    pop(document.querySelector('.jp-vote [aria-pressed=true],#jp-pick,.jp-callout code,.show-winner'))
  }
  function reveal(){
    if(!spot?.isConnected||!spot.hidden||level!=='full'||document.hidden||scene.hasAttribute('data-idle'))return
    spot.hidden=false
    clearTimeout(retireTimer)
    retireTimer=setTimeout(()=>{if(spot&&!spot.matches(':focus,:hover'))spot.hidden=true},13000)
  }
  function syncScene(){
    const hero=document.querySelector('.hero')
    if(scene===hero)return
    meter.reset();meter.available(false)
    realm?.dispose();realm=null
    visibility?.disconnect()
    scene=hero;view=hero?.querySelector('.fx-scene');spot=hero?.querySelector('.fx-roach')
    clearTimeout(eggTimer);clearTimeout(retireTimer)
    if(!scene)return
    const canvas=hero.querySelector('.fx-realm')
    if(canvas&&typeof Image==='function')realm=createRealm(canvas,meter.record)
    if(visibility){
      // One initial measurement avoids waiting for a throttled first callback.
      // Subsequent visibility changes are handled only by the observer.
      const box=level==='full'&&!document.hidden?view.getBoundingClientRect():null
      scene.toggleAttribute('data-idle',!box||box.bottom<=0||box.top>=window.innerHeight)
      visibility.observe(view)
    }
    animateScene()
    if(Math.random()<.12)eggTimer=setTimeout(reveal,4500+Math.random()*6500)
    if(spot)spot.onclick=()=>{
      const focused=spot.matches(':focus-visible')
      spot.hidden=true
      if(focused)hero.querySelector('.fx-gear').focus({preventScroll:true})
      toast('Roach caught! +1 tiny spectator.')
      sound(true)
      pop(hero.querySelector('.fx-gear'))
    }
  }
  audio.onchange=()=>{save();if(audio.checked)sound(true)}
  mode.onchange=save
  settings.querySelectorAll('.fx-dismiss,.fx-done').forEach(b=>b.onclick=()=>settings.close())
  settings.addEventListener('click',e=>{if(e.target===settings)settings.close()})
  document.addEventListener('click',e=>{
    if(e.target.closest('[data-settings]'))settings.showModal()
    if(e.target.closest('.brand') && scene) {
      if(performance.now()>until)taps=0
      until=performance.now()+2000
      if(++taps===3){taps=0;reveal()}
    }
    if(e.target.closest('button,a,summary') && !e.target.closest('.fx-roach'))sound()
  })
  document.addEventListener('visibilitychange',()=>{root.toggleAttribute('data-fx-paused',document.hidden);animateScene()})
  navigator.connection?.addEventListener?.('change',apply)
  reduce.addEventListener?.('change',apply)
  apply()
  return {syncScene,notify}
}
