// Fixed camera. Only actors, water, wind and the sky advance with time.
// Coordinates are in the event illustration's 1923 × 818 composition.
const {sin,cos,abs,max,min,round,floor,PI}=Math
const W=1923,H=818,TAU=PI*2
export const CYCLE=96
const clamp=x=>max(0,min(1,x))
const mix=(a,b,u)=>a+(b-a)*u
function smooth(t){t=clamp(t);return t*t*(3-2*t)}
function random(i){const x=sin(148.83*i+83.7291)*42731;return x-floor(x)}
const table=(n,fn)=>Array.from({length:n},(_,i)=>fn(i,random(i+372)))
function tint(a,b,k){
  const byte=shift=>round(mix((a>>shift)&255,(b>>shift)&255,k))
  return 'rgb('+byte(16)+','+byte(8)+','+byte(0)+')'
}
export function daylight(t){
  const a=(t-6)*TAU/CYCLE,altitude=-sin(a)
  const night=smooth((.055-altitude)/.58),day=smooth((altitude-.32)/.49)
  const dawn=smooth((.3-cos(a))/.6)
  return {a,altitude,night,day,dawn,variant:night>0?1:2,blend:night+day}
}
// Banks wrap only after the last pixel is outside the frame. A positive
// velocity for every depth keeps the wind consistent, even at cycle changes.
export function cloudX(t,origin,speed,span=3100){
  return (origin+1100+speed*t)%span-1100
}
const banks=[
  [432,-132,966,384,6,0],[1520,-119,844,365,6,0],[-626,-145,885,339,6,0],
  [412,172,663,189,11,1],[1452,164,608,185,11,1],[-411,94,738,225,11,1],
  [1121,284,363,71,16,1],[1900,235,414,105,16,1],[242,299,433,102,16,1],[-432,247,349,74,16,1]
]
const stars=table(270,(i,r)=>[floor(r*W),floor(random(3530+i)*407),1+i%3,i*2.33])
const wisps=table(34,(i,r)=>[r*3100-1100,round(173+random(i+819)*211),19+floor(random(i+425)*173),9+i%8])
const colors=[
  [0x210d4e,0x5b1b7d,0xb92678,0xff6250,0xffc066],
  [0x050723,0x101142,0x202368,0x4a4190,0x8f70b4],
  [0x2551a3,0x3687cb,0x54bce4,0x97e0f3,0xffefd3]
]
const dawnPalette=[0x392982,0x88439d,0xe470a0,0xff996e,0xffdd8a]
function halo(c,s,i,x,y,r,a){
  if(a<.01)return
  c.globalAlpha=a
  c.drawImage(s.atlas,1154+86*i,1854,84,84,x-r,y-r,2*r,2*r)
  c.globalAlpha=1
}
function sparkle(c,x,y,d){
  c.fillRect(x-d,y-1,2*d,2);c.fillRect(x-1,y-d,2,d*2)
}
function heavens(c,s,t,l,left){
  const {a,night,day,dawn,variant,blend}=l
  const sky=c.createLinearGradient(0,0,0,477)
  for(let i=0;i<5;i++){
    const v=colors[0][i],v2=dawnPalette[i]
    const component=shift=>round(mix((v>>shift)&255,(v2>>shift)&255,dawn))
    sky.addColorStop(i*.25,tint((component(16)<<16)|(component(8)<<8)|component(0),colors[variant][i],blend))
  }
  // Every terrain variant is fully opaque below row 484.
  c.fillStyle=sky;c.fillRect(0,0,W,496)
  // Star positions do not follow a pointer or an artificial camera.
  c.fillStyle='#fff3dc'
  for(const [x,y,d,p] of stars){
    if(x+6<left)continue
    const alpha=(.64+.35*sin(t*2+p))*clamp(.76+1.8*night-y*.0046-day)
    if(alpha<.04)continue
    c.globalAlpha=alpha
    if(p%13<1)sparkle(c,x,y,d+2)
    else c.fillRect(x,y,d,d)
  }
  c.globalAlpha=1
  const streak=((t+1)%13)/2.35
  if(streak<1&&day<1){
    const x=1520-streak*413,y=streak*183
    for(let j=0;j<23;j++){
      c.globalAlpha=(1-j/23)*sin(PI*streak)*(1-day)
      c.fillStyle=j<7?'#ffdd8b':'#fc85bd';c.fillRect(round(x+j*5),round(y-j*2.2),6,j<5?3:2)
    }
    c.globalAlpha=1
  }
  for(const sign of [1,-1]){
    const moon=sign===-1,x=round(1337+sign*cos(a)*119),y=round(411+sign*sin(a)*278)
    const r=moon?57:79
    if(y-r>461)continue
    const light=clamp((461+r-y)/110)
    halo(c,s,moon?1:0,x,y,moon?277:490,light*(moon?.61:.92))
    halo(c,s,moon?1:0,x,y,r*1.76,light*.9)
    const disk=c.createLinearGradient(0,y-r,0,y+r)
    disk.addColorStop(0,moon?'#fffaeb':'#ffffcb')
    disk.addColorStop(1,moon?'#bbcaff':tint(0xffaf48,0xffffdd,day))
    c.fillStyle=disk
    for(let j=-r;j<=r;j+=3){
      const dx=round(Math.sqrt(r*r-j*j)/3)*3
      c.fillRect(x-dx,y+j,dx*2,3.5)
    }
    if(moon){
      c.fillStyle='#7e91d946'
      for(const [u,v,w,h] of [[-29,-27,16,11],[-33,-21,24,7],[8,11,24,14],[19,5,9,8],[-17,27,10,9],[25,-17,7,7]])c.fillRect(x+u,y+v,w,h)
      c.fillStyle='#eeeaff'
      for(let i=0;i<9;i++){
        const q=1-((t+91+i*23)%17)/17
        c.globalAlpha=q*.72*night
        c.fillRect(604+i*127,149+round(26*sin(i*2)),3,3)
      }
      c.globalAlpha=1
    }
  }
  c.fillStyle=tint(0xffab68,night>0?0x9690ed:0xeefcff,blend)
  c.globalAlpha=.23
  for(const [origin,y,len,v] of wisps){
    const x=cloudX(t,origin,v)
    if(x>W||x+len+16<left)continue
    c.fillRect(x,y,len,4);c.fillRect(x+16,y-3,len*.44,3)
  }
  c.globalAlpha=1
  for(const [origin,y,w,h,v,low] of banks){
    const x=cloudX(t,origin,v)
    if(x>W||x+w<left)continue
    const sy=low?1972:1836,sw=low?277:371,sh=low?78:134
    if(blend<1)c.drawImage(s.atlas,0,sy,sw,sh,x,y,w,h)
    if(blend>0){
      c.globalAlpha=blend;c.drawImage(s.atlas,variant*380,sy,sw,sh,x,y,w,h)
      c.globalAlpha=1
    }
  }
  // Light catches the cloud edges as the flock flies with the wind.
  if(night<1){
    c.globalAlpha=1-night;c.fillStyle='#2a1d40'
    for(let i=0;i<7;i++){
      const x=(t*69+921)%2550-i*24
      if(x+10<left||x-10>W)continue
      const y=round(216+i*(i%2?6:-6)+sin(t*.6)*29+sin(t*2-i)*4)
      const beat=round(5*sin(t*7+i))
      c.fillRect(x-3,y,6,3)
      for(let j=1;j<4;j++){
        const v=y+round(j*.34*beat)-2
        c.fillRect(x-2-j*2,v,3,3);c.fillRect(x+j*2,v,3,3)
      }
    }
    c.globalAlpha=1
  }
}


// Travel time grows with distance along the fabric. Every section shares
// the same wind field, while the brooch at u=0 stays at (1543,246).
export function flight(u,t,phase=0){
  const d=t-u*1.08
  return u*u*(sin(3.7*d+phase)*17+sin(6.3*d-phase)*5+sin(1.6*d)*8)
}
function curve(c,fill,x,y,...path){
  c.beginPath();c.moveTo(x,y)
  for(let i=0;i<path.length;i+=6)c.bezierCurveTo(path[i],path[i+1],path[i+2],path[i+3],path[i+4],path[i+5])
  c.closePath();c.fillStyle=fill;c.fill()
}
const ends=[.89,.864,.76,.71,.76,.93,1,.934,.85,.83,.76,.62,.66,.6,.604]
const bands=[0,.02,.065,.153,.22,.31,.334,.401,.5,.542,.63,.73,.77,.88,.929]
const dyes=[0xffac4c,0xff3a24,0xdd1321,0xab0d2a,0x6b0b29,0x370e25,0x800c27,0xd91420,0xff3923,0xd7111f,0xab0b20,0x730821,0x4e0b2a,0x2b1026,0x630d29]
const hem=new Float64Array(2*(ends.length+27))
function cloak(c,t,dark){
  // One continuous mantle. The irregular hem is in material coordinates,
  // so the lighter folds and the dark lining end on exactly the same edge.
  const phase=t*3.7,sway=7*sin(t*2.4),roll=sin(phase)
  function edge(v){
    const k=v*(ends.length-1),i=floor(k)
    return mix(ends[i],ends[min(ends.length-1,i+1)],k-i)
  }
  function point(u,v,index){
    const fly=flight(u,t,v*1.7)
    const length=1-Math.exp(-4.1*u)
    const x=1543+354*u+u*u*(8*sin(phase-5*u+v)+sway)
    const lift=34*sin(4.1*u)+14*sin(7*u-phase)*u+fly
    const height=length*(179+18*sin(6*u-3.7*t))
    const y=246+lift+v*height+v*v*42*u+10*length*sin(12*v-4*u+roll*u)
    if(index===undefined)c.lineTo(x,y)
    else {hem[index]=x;hem[index+1]=y}
  }
  // All fifteen folds use the same moving outer edge. Evaluate it once.
  for(let i=1;i<=14;i++)point(ends[i],i/14,2*i)
  for(let j=26;j>=0;j--)point(edge(1)*j/26,1,2*(41-j))
  // Paint the silhouette back to front, with a single outline.
  function panel(v){
    c.beginPath();c.moveTo(1543,246)
    const limit=edge(v),wave=sin(v*PI)*.042
    for(let j=1;j<=26;j++){
      const u=limit*j/26
      const ripple=sin(u*9-t*3.65)*wave*(1-j/26)*2
      point(u,v+ripple)
    }
    for(let i=2*(floor(v*14)+1);i<hem.length;i+=2)c.lineTo(hem[i],hem[i+1])
    c.closePath()
  }
  panel(0);c.strokeStyle='#1b0b25';c.lineWidth=7;c.lineJoin='round';c.stroke()
  for(let i=0;i<bands.length;i++){
    if(i)panel(bands[i])
    c.fillStyle=tint(dyes[i],i<2?0x93608c:0x230f36,dark*.61);c.fill()
  }
  // Gather fabric around the shoulder beneath the hair and pin the clasp.
  curve(c,tint(0x580726,0x180e29,dark*.62),1539,245,1554,224,1599,225,1619,250,1615,281,1573,258,1539,245)
  curve(c,tint(0xe92120,0x440e39,dark*.72),1539,245,1560,225,1587,261,1611,239,1598,267,1569,240,1539,245)
  curve(c,'#ffb554',1537,245,1541,241,1552,243,1563,247,1550,246,1546,246,1537,245)
}
function hair(c,t,dark){
  // A single scalp silhouette starting at the brow, with tapered locks that
  // share their roots. There is no hair or red cloth in the armor sprite.
  const ink='#150d1c'
  curve(c,ink,1536,197,1539,169,1584,157,1603,199,1604,224,1585,235,1565,236,1568,203,1557,208,1536,197)
  for(let i=6;i>=0;i--){
    const x=1540+4*i,y=191+5.2*i,len=[77,109,95,119,101,111,77][i]
    const wave=3.9*t+i*.53
    const mid=y+8*sin(wave-1)-8+i*2
    const rise=sin(wave-2.8)*9+sin(t*2.4-i*.46)*5
    const tip=x+len+sin(wave+1)*5,ey=y+14+rise+i*2
    curve(c,ink,x,y,x+29,y-23,x+57,mid+24,tip-15,ey-7,
      tip-6,ey-10,tip+4,ey-8,tip+9,ey+1,
      tip+1,ey-3,tip-5,ey-3,tip-11,ey+1,
      x+49,mid+38,x+24,y+1,x,y+11)
    curve(c,tint(i%2?0x542028:0x793022,0x231932,dark*.82),x+1,y+3,
      x+20,y-17,x+52,mid+21,tip-8,ey-6,x+49,mid+28,x+26,y-3,x+1,y+5)
    if(i<4)curve(c,tint(i===0?0xffbf4c:0xb85124,0x6761a0,dark),x-2,y+2,
      x+11,y-16,x+27,y-11,x+42,mid+5,x+24,y-7,x+11,y-10,x-2,y+6)
  }
}
function tail(c,t){
  const angle=sin(t*1.9)+.23*sin(3.8*t)
  const x=1787+angle*15,y=532+angle**2*6
  c.beginPath()
  c.moveTo(1765,589)
  c.bezierCurveTo(1807,581,x-25,y+8,x-6,y)
  c.bezierCurveTo(x-1,y-4,x+5,y-2,x+5,y+3)
  c.lineCap='round';c.strokeStyle='#110c1d';c.lineWidth=11;c.stroke()
  c.beginPath();c.moveTo(x-11,y+2);c.quadraticCurveTo(x-3,y-10,x+6,y-3)
  c.strokeStyle='#ffba4a';c.lineWidth=2;c.stroke()
}
function actor(c,s,t,night){
  // Quantize fabric edges in a small, reusable local pixel grid, independent
  // of the display resolution. The armor and sword remain absolutely fixed.
  const a=s.actor
  a.clearRect(0,0,212,244)
  a.save();a.scale(.5,.5);a.translate(-1500,-146)
  cloak(a,t,night)
  hair(a,t,night)
  tail(a,t)
  a.restore()
  c.drawImage(a.canvas,1500,146,424,488)
  const glint=((t+1.9)%8.5)/1.55
  if(glint<=1){
    const x=round(1340+118*glint),y=round(635-180*glint)
    c.globalAlpha=sin(PI*glint);c.fillStyle='#fffada';sparkle(c,x,y,10)
    halo(c,s,2,x,y,32,.55*sin(PI*glint))
  }
  c.globalAlpha=1
}


const river=[[1311,556,6],[1205,581,17],[1256,606,16],[1130,640,26],[1175,658,18],[1086,706,33]]
const ripples=table(126,(i,r)=>[r,random(i+193)-.5,.074+(i%4)*.009])
const windows=[[1001,353],[1023,350],[1043,344],[1069,293],[1078,290],[1095,281],[1102,271],[1117,229],[1121,241],[1142,284],[1152,341],[1173,345]]
const embers=table(54,(i,r)=>[812+r*1090,603+random(i+161)*170,i*5.2])
function valley(c,s,t,{night,day}){
  // Each glint follows the same downstream bends, spreading towards the viewer.
  const foam=tint(0xffec9b,0xc4edff,night+day)
  const deep=tint(0xb14156,0x312e80,night+day*.73)
  for(const [p,side,speed] of ripples){
    const q=(p+t*speed)%1,z=q*5,i=floor(z),u=z-i
    const [x,y,width]=river[i],[nx,ny,nw]=river[i+1],w=mix(width,nw,u)
    const len=round(w*(.27+.6*p)),light=sin(p*128+t*4)
    c.globalAlpha=(.55+.42*light)*clamp(10*min(q,1-q))
    c.fillStyle=p<.29?deep:foam
    c.fillRect(round(mix(x,nx,u)+w*side-len/2),round(mix(y,ny,u)),len,q>.6?3:2)
  }
  c.globalAlpha=1
  if(night>0){
    for(const [x,y] of windows){
      const k=(.71+.16*sin(t*3+x))*night
      halo(c,s,2,x,y,13,k)
      c.globalAlpha=k;c.fillStyle='#ffdf81';c.fillRect(x-1,y-3,3,7)
    }
    c.globalAlpha=1
  }
  for(const [u,v,p] of embers){
    const x=round(u+sin(p+t*.55)*19),y=round(v+cos(p*2+t*.76)*26)
    const k=(.39+.61*night)*(.5+.49*sin(p+t*2.2))*(1-day)
    if(k<.13)continue
    halo(c,s,2,x,y,12,k*.83)
    c.fillStyle='#ffda6f';c.globalAlpha=k;c.fillRect(x,y,3,3)
  }
  c.globalAlpha=1
}

export function buildLayers(atlas,make){
  // Cache the horizontal contrast gradient in a single scanline.
  const veil=make(802,1),ctx=veil.getContext('2d')
  const shade=ctx.createLinearGradient(195,0,802,0)
  shade.addColorStop(0,'#0c0823f7');shade.addColorStop(.56,'#10092abc');shade.addColorStop(1,'#12092c00')
  ctx.fillStyle=shade;ctx.fillRect(0,0,802,1)
  return {atlas,veil,actor:make(212,244).getContext('2d')}
}
export function drawRealm(c,s,t,mobile=false){
  const l=daylight(t)
  c.save()
  // At 67vw tall with right-aligned cover, phones show the last 63.44%.
  // Leave a small margin for subpixel rounding, without moving the camera.
  const left=mobile?floor(c.canvas.width*.35):0
  if(left){
    c.beginPath();c.rect(left,0,c.canvas.width-left,c.canvas.height);c.clip()
  }
  c.scale(c.canvas.width/W,c.canvas.height/H)
  c.imageSmoothingEnabled=false
  heavens(c,s,t,l,left*W/c.canvas.width)
  if(l.blend<1)c.drawImage(s.atlas,0,0,1440,612,0,0,W,H)
  if(l.blend>0){
    c.globalAlpha=l.blend
    c.drawImage(s.atlas,0,l.variant*612,1440,612,0,0,W,H)
    c.globalAlpha=1
  }
  valley(c,s,t,l)
  actor(c,s,t,l.night)
  c.drawImage(s.veil,0,0,1070,H)
  c.restore()
}

// Deadlines follow a 30 Hz clock, independent of refresh rate. A little
// tolerance handles early callbacks. Skip debt after stalls instead of
// submitting a burst of frames to an already busy device.
export function frameClock(mobile){
  const floorTier=mobile?3:1
  let tier=0,deadline,first,frames=0,slow=0,fast=0,overruns=0,spare=0
  const interval=()=>1000/(tier===floorTier?15:30)
  function reset(){
    deadline=undefined
    frames=slow=fast=overruns=spare=0
  }
  function due(now){
    const step=interval()
    if(deadline!==undefined&&now<deadline-step*.16)return false
    deadline=max(now+step*.56,(deadline??now)+step)
    return true
  }
  function change(now,delta){
    tier+=delta
    reset()
    deadline=now+interval()
  }
  function record(now,cost){
    if(!frames)first=now
    frames++
    if(cost>(mobile?15:26))slow++
    if(cost<(mobile&&tier!==floorTier?11:18))fast++
    overruns=cost>27?overruns+1:0
    // Submitted work can look cheap when GPU presentation is falling
    // behind. Also check the elapsed time over a full window of draws.
    if(frames<30&&overruns<6)return
    const average=(now-first)/(frames-1)
    const overloaded=overruns>=6||slow>=12||average>(mobile&&tier<2?37:48)
    if(overloaded&&tier<floorTier)return change(now,1)
    // Restore a single step only after several good windows. In 15 Hz
    // mode, compare delivery to its own deadline to allow recovery.
    const good=fast>=27 && average<(tier===floorTier?71:35)
    spare=good?spare+1:0
    if(tier && spare>=(tier===floorTier?2:5))return change(now,-1)
    frames=slow=fast=overruns=0
  }
  return {due,record,reset,get tier(){return tier}}
}

// Keep the fallback visible until the first complete frame. The surface is
// bounded even on a 4K projector, and resizing never resets animation time.
export function createRealm(canvas,onFrame){
  let layers,frame,last,loading=false,running=false,disposed=false
  let elapsed=0,clock,surface
  const mobile=typeof matchMedia==='function'?matchMedia('(max-width:760px)'):null
  function size(){
    clock=frameClock(mobile?.matches)
    if(last!==undefined)clock.due(last)
    surface=undefined
  }
  function fit(){
    const small=mobile?.matches
    const next=small?min(2,clock.tier):0
    if(surface===next)return
    surface=next
    // Every tier preserves the same 40:17 artwork rectangle. Resize
    // immediately before drawing so no blank canvas can be presented.
    if(!next){
      canvas.width=small?960:1440
      canvas.height=small?408:612
    }else{
      canvas.width=next===1?800:640
      canvas.height=next===1?340:272
    }
  }
  const make=(w,h)=>{
    const layer=document.createElement('canvas')
    layer.width=w;layer.height=h
    return layer
  }
  function resize(){
    if(!layers||disposed)return
    size()
    if(!running||document.hidden||!canvas.isConnected){canvas.hidden=true;return}
    try {paint()} catch {dispose()}
  }
  function paint(){
    fit()
    drawRealm(canvas.getContext('2d',{alpha:false}),layers,elapsed,mobile?.matches)
    if(canvas.hidden)canvas.hidden=false
  }
  const pause=()=>{
    running=false
    cancelAnimationFrame(frame)
    frame=last=undefined
    clock?.reset()
  }
  const dispose=()=>{
    disposed=true;pause();layers=null
    mobile?.removeEventListener?.('change',resize)
    canvas.hidden=true
  }
  function tick(now){
    frame=undefined
    if(!running||disposed||!canvas.isConnected||document.hidden){pause();return}
    if(clock.due(now)){
      elapsed+=last==null?0:max(0,min(.12,(now-last)*.001))
      last=now
      const start=performance.now()
      try {paint()} catch {dispose();return}
      clock.record(now,performance.now()-start)
      // A failed optional meter must never interrupt the artwork.
      try {onFrame?.(now)} catch {onFrame=undefined}
    }
    if(running&&!disposed)frame=requestAnimationFrame(tick)
  }
  function play(){
    if(disposed||document.hidden||!canvas.isConnected)return
    running=true
    if(layers){
      if(frame==null)frame=requestAnimationFrame(tick)
      return
    }
    if(loading)return
    loading=true
    const art=new Image()
    art.decoding='async'
    art.fetchPriority='high'
    art.onload=()=>{
      loading=false
      if(disposed||!running||!canvas.isConnected)return
      try {
        layers=buildLayers(art,make)
        size()
        mobile?.addEventListener?.('change',resize)
        // Paint immediately. A still page can throttle its next frame request.
        tick(performance.now())
      } catch {dispose()}
    }
    art.onerror=dispose
    art.src='/assets/atlas.webp'
  }
  return {play,pause,dispose}
}
