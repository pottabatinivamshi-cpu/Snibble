'use strict'
const $ = (s, root=document) => root.querySelector(s)
const $$ = (s, root=document) => [...root.querySelectorAll(s)]
const dialog=$('dialog'), content=$('#content'), title=$('#title')
const icon = id => '<svg class="ico" aria-hidden="true"><use href="#'+id+'"/></svg>'
const tools=[['snap','Snip Snap','Capture an area'],['long','Scrollzilla','Scrolling capture'],['page','PDF Press','Make a PDF'],['belly','Stack Attack','Merge captures'],['book','Snip Stash','Search shots'],['settings','Knob Lab','Settings']]
const samples=[
 {id:'weekend',title:'A weekend outdoors',text:'Picnic · River walk · Hills',source:'Weekend guide'},
 {id:'coffee',title:'Iced coffee at home',text:'Coffee · Milk · Ice',source:'Kitchen notes'}
]
let order=[0,1], selected=0, page=0, cameFromDesk=false, lastAlt=0, altOnly=false
let still=matchMedia('(prefers-reduced-motion: reduce)').matches, paused=false, visible=false, timer, step=0
const artwork=i=>'<span class="shot '+samples[i].id+'" role="img" aria-label="'+samples[i].title+' website screenshot"></span>'
const original=i=>'<img class="poster" src="'+samples[i].id+'.webp" alt="'+samples[i].title+' sample">'
const postcard=(i,extra='')=>'<span class="postcard">'+artwork(i)+extra+'</span>'
const move=(el,frames,options={})=>{
 if(!still && window.Motion) return Motion.animate(el,frames,{duration:.45,ease:[.2,.75,.25,1],...options})
}
function desktop(root,expand=false){
 root.innerHTML='<div class="desktop"><div class="dial" role="group" aria-label="Snibble menu"><button class="face" aria-label="Toggle toolbox" aria-expanded="true"><img src="snibble.webp" alt="Snibble"></button>'+
 '<div class="pad">'+tools.map(([key,label,desc],i)=>'<button class="padkey" data-open="'+key+'">'+icon(key)+'<strong>'+label+'</strong><small>'+desc+'</small></button>').join('')+
 '<button class="watch" data-open="long">▶ &nbsp; Watch scroll to PDF &nbsp; →</button></div></div><div class="bar" aria-hidden="true">'+icon('windows')+'<span class="folder"></span><span class="edge"></span><img src="snibble.webp" alt=""><span class="time">10:24 AM</span></div>'+
 (expand?'<button class="expand" data-open="desk" aria-label="Expand desktop">'+icon('expand')+'</button>':'')+'</div>'
 const dial=$('.dial',root)
 toggle(dial,true)
}
function toggle(dial,open=$('.face',dial).getAttribute('aria-expanded')!=='true'){
 $('.face',dial).setAttribute('aria-expanded',open)
 dial.classList.toggle('closed',!open)
 $('.pad',dial).inert=!open
}

function tear(){
 let n=49;const random=()=>((n=n*16807%2147483647)/2147483647)
 let points=['0 100%']
 for(let i=0;i<=350;i++)points.push((i/3.5)+'% '+(38+Math.sin(i/7)*12+Math.sin(i/21)*13+random()*26)+'%')
 $('.tear').style.clipPath='polygon('+points.join(',')+',100% 100%)'
}
tear()
const stages=[
 ['long','Select the page to capture'],
 ['long','Scrollzilla captures both screens'],
 ['long','Join the screenshots into one long image'],
 ['long','PDF Press splits the image into two pages']
]
function mock(i,n){
 const image=original(n)
 const pages=['','lower'].map(c=>'<span class="split '+c+'">'+image+'</span>').join('')
 return '<span class="mini m'+i+'"><span class="strip">'+samples[n].source+' &nbsp; / &nbsp; '+['Selected','Capturing…','Stitched','PDF · 2 pages'][i]+'</span><span class="screen">'+(i===3?pages:image)+'</span></span>'
}
const pdf=file=>'<a class="action" href="'+file+'.pdf" download>Download PDF ↓</a>'
let demoTimer
function demo(i){
 clearTimeout(demoTimer)
 const file=samples[selected].id
 content.innerHTML='<div class="sequence">'+mock(i,selected)+'</div><p class="progress" aria-live="polite">'+(i+1)+' / 4 &nbsp; '+stages[i][1]+'</p>'+
 row('<button class="plain" data-swap>Switch sample</button>'+(i===3?'<button class="plain" data-run="0">Replay</button>'+pdf(file):'<button class="action" data-run="'+(i+1)+'">Next step →</button>'))
 if(i<3&&!still&&!paused)demoTimer=setTimeout(()=>demo(i+1),[1700,3350,2100][i])
}
const words=$$('.word'), player=$('#sample')
$('#dots').innerHTML=stages.map(([key,label],i)=>'<button data-step="'+i+'" aria-label="'+label+'"></button>').join('')
let drifts=[]
function rest(){
 clearTimeout(timer)
 drifts.forEach(a=>a.pause())
}
function sync(){
 rest()
 if(still||paused||!visible||document.hidden||dialog.open) return
 if(!drifts.length && window.Motion) drifts=words.map((el,i)=>move(el,{transform:['translate(0px,0px) rotate(0deg)','translate('+(i%2?-12:14)+'px,'+(i%3?14:-15)+'px) rotate('+(i%2?-4:4)+'deg)']},{duration:3.8+i*.48,repeat:Infinity,repeatType:'mirror',ease:'easeInOut'}))
 drifts.forEach(a=>a.play())
 timer=setTimeout(()=>stage((step+1)%4),4200)
}
function stage(i){
 step=i
 $$('[data-step]').forEach(el=>el.setAttribute('aria-pressed',+el.dataset.step===i))
 player.innerHTML=mock(i,0)
 player.dataset.open=stages[i][0]
 player.setAttribute('aria-label',stages[i][1])
 $('#caption').textContent=stages[i][1]; document.dispatchEvent(new Event('scene'))
 if(visible&&!paused){
  move(player,{opacity:[.2,1],transform:['translateY(22px) rotateY(-14deg) scale(.92)','translateY(0px) rotateY(0deg) scale(1)']},{duration:.58})
  move($('#caption'),{opacity:[0,1],transform:['translateY(10px)','translateY(0px)']})
 }
 sync()
}
function playback(){
 const off=paused||still
 $('#pause').setAttribute('aria-label',off?'Play animation':'Pause animation')
 $('#pause').innerHTML='<svg class="ico" viewBox="0 0 24 24">'+(off?'<path d="M7 4 20 12 7 20Z" fill="currentColor"/>':'<path d="M8 5v14M16 5v14"/>')+'</svg>'
 document.documentElement.classList.toggle('still',still||paused);document.dispatchEvent(new Event('scene'))
 sync()
}
stage(0)
playback()
$('#pause').onclick=()=>{if(still){still=false;paused=false}else paused=!paused; playback()}
new IntersectionObserver(([entry])=>{visible=entry.isIntersecting;sync()},{threshold:.1}).observe($('#how'))
document.addEventListener('visibilitychange',sync)
const pen=new IntersectionObserver(entries=>entries.forEach(({isIntersecting,target})=>{
 if(!isIntersecting)return
 pen.unobserve(target)
 if(!still&&!paused){const len=target.getTotalLength();target.animate([{strokeDasharray:len,strokeDashoffset:len},{strokeDasharray:len,strokeDashoffset:0}],{duration:830,easing:'ease-in-out'})}
}))
$$('.swish path,#why svg path').forEach(el=>pen.observe(el))
const go=(key,text,cl='plain')=>'<button class="'+cl+'" data-open="'+key+'">'+text+'</button>'
const row=(s)=>'<div class="row">'+s+'</div>'
const titles={desk:'Snibble',...Object.fromEntries(tools),find:'Snip Stash',keys:'Shortcuts',credits:'Credits',view:'Saved shot',print:'PDF preview'}
function renderShots(query=''){
 const words=query.toLowerCase().trim().split(/\s+/)
 $('#results').innerHTML=samples.map((s,i)=>words.every(word=>(s.title+' '+s.text+' '+s.source).toLowerCase().includes(word))?'<button data-view="'+i+'">'+artwork(i)+'<b>'+s.title+'</b><small>'+s.text+'</small></button>':'').join('')||'<p>No matches in the two samples</p>'
}
function openPanel(mode){
 clearTimeout(demoTimer)
 if(mode==='desk')cameFromDesk=true
 if(!dialog.open&&mode!=='desk')cameFromDesk=false
 dialog.dataset.mode=mode
 title.innerHTML=titles[mode]+(mode==='desk'?'<small>Windows preview</small>':'')
 const back=go('desk','Back to tools')
 const change='<button class="plain" data-swap>Switch sample</button>'
 const current=samples[selected]
 switch(mode){
 case 'desk':desktop(content);break
 case 'long':demo(0);break
 case 'snap':
  content.innerHTML='<p>Capture the first screen of this sample</p><div class="preview">'+postcard(selected)+'</div>'+row(change+'<button class="action" data-save>Save to Snip Stash</button>')
  break
 case 'page':
  content.innerHTML='<p>Split the long shot into two pages</p><div class="preview"><div class="split '+(page?'lower':'')+'">'+original(selected)+'</div></div>'+row('<button class="plain" data-page>Page '+(page+1)+' of 2 · '+(page?'Previous':'Next')+'</button>'+go('print','Preview PDF','action'))
  break
 case 'print':{
  const one=dialog.dataset.single==='yes'
  content.innerHTML='<p>Sample PDF · '+(one?2:4)+' pages</p><div class="preview"><div class="sheet">'+(one?['','lower'].map(c=>'<div class="split '+c+'">'+original(selected)+'</div>').join(''):order.map(i=>original(i)).join(''))+'</div></div>'+row(go(one?'page':'belly','Back')+pdf(one?current.id:order.map(i=>samples[i].id).join('-')));break}
 case 'belly':
  content.innerHTML='<p>Choose the order of your two sample captures</p>'+order.map((id,i)=>'<div class="pile">'+artwork(id)+samples[id].title+'<button class="plain" data-order>Move '+(i?'up':'down')+'</button></div>').join('')+row(back+go('print','Preview PDF','action'));break
 case 'find':
 case 'book':
  content.innerHTML='<p>'+(dialog.dataset.saved?'Saved '+current.title+' to this demo':'Search the text in two sample captures')+'</p><input id="query" type="search" placeholder="Search for picnic or coffee" aria-label="Search Snip Stash"><div id="results" class="gallery" aria-live="polite"></div>'+row(back+go('belly','Combine shots'))
  delete dialog.dataset.saved
  $('#query').value=mode==='find'?'picnic':''
  $('#query').oninput=e=>renderShots(e.target.value)
  renderShots($('#query').value)
  break
 case 'view':
  title.textContent=current.title
  content.innerHTML='<p>'+current.source+'</p>'+(current.crop?'<div class="preview">'+postcard(selected)+'</div>':original(selected).replace('poster','pageView'))+row(go('book','Back to Snip Stash')+go('snap','Snap region','action'));break
 case 'settings':
  content.innerHTML='<label class="line">Reduce motion<input id="still" type="checkbox" '+(still?'checked':'')+'></label><label class="line">Play walkthrough automatically<input id="auto" type="checkbox" '+(!paused&&!still?'checked':'')+'></label>'+row(back+go('keys','Shortcuts'))
  $('#still').onchange=e=>{still=e.target.checked;$('#auto').checked=!still&&!paused;playback()}
  $('#auto').onchange=e=>{paused=!e.target.checked;if(!paused)still=$('#still').checked=false;playback()}
  break
 case 'keys':
  content.innerHTML='<p>Use these shortcuts while the preview is in focus</p><div class="line">Toggle the menu <div><kbd>Alt</kbd> twice</div></div>'+tools.map(([id,name,desc],i)=>'<button class="line key" data-open="'+id+'">'+icon(id)+name+' · '+desc+'<kbd>'+(i+1)+'</kbd></button>').join('')+'<div class="line">Close the window <kbd>Esc</kbd></div>';break
 case 'credits':
  content.innerHTML='<p>Snibble is an interactive Windows concept with sample captures</p><p>Original inspiration, paper and type assets from <a href="https://github.com/How2Invade/gobble" target="_blank" rel="noopener">Gobble by Meet Mangaonkar</a> · <a href="Gobble-LICENSE.txt">MIT license</a></p><p>Motion by <a href="motion-license.txt">Motion</a> · Fonts by <a href="dm-sans-license.txt">DM Sans</a>, <a href="chewy-license.txt">Chewy</a>, <a href="OFL-GloriaHallelujah.txt">Gloria Hallelujah</a> and <a href="LICENSE-HomemadeApple.txt">Homemade Apple</a></p>';break
 }
 if(!dialog.open){dialog.showModal();rest()}
 dialog.scrollTop=0
 $('#close').focus({preventScroll:true})
 const notes={desk:"What catches your eye?",keys:"My kind of piano",snap:"Just the good bit",long:"How far does it go?",page:"Mind the fold",belly:"Which goes first?",book:"Where did I put it?",find:"Aha, the picnic!",settings:"My tempo, your call",view:"Worth a second look",print:"Ready for paper?",credits:"Cue the credits"}
 $('.aside span').textContent=notes[mode]
 move($('.aside'),{opacity:[0,1],transform:['translateY(-8px)','translateY(0px)']})
 if(mode!=='desk')move(content,{opacity:[0,1],transform:['translateY(7px)','translateY(0px)']},{duration:.24})
}
function dismiss(){
 if(cameFromDesk&&dialog.dataset.mode!=='desk')openPanel('desk')
 else dialog.close()
}
$('#close').onclick=dismiss
dialog.oncancel=e=>{e.preventDefault();dismiss()}
dialog.onclose=()=>{clearTimeout(demoTimer);sync()}
const mobile=$('.mobileNav')
function menu(on){$('nav').classList.toggle('shown',on);mobile.setAttribute('aria-expanded',on)}
document.addEventListener('click',e=>{
 const target=e.target.closest('button,a')
 if(target===mobile){menu(!$('nav').classList.contains('shown'));return}
 menu(false)
 if(e.target===dialog){dialog.close();return}
 if(!target)return
 const d=target.dataset
 if(target.matches('.face'))toggle(target.closest('.dial'))
 if('step' in d)stage(+d.step)
 if(d.open){
  if(d.open==='print')dialog.dataset.single=dialog.dataset.mode==='page'?'yes':'no'
  if(d.open==='long')selected=target.closest('.calendar')?1:0
  if(d.open==='snap'&&dialog.dataset.mode!=='view')selected=0
  if(d.open==='page')page=0
  openPanel(d.open)
 }
 if('view'in d){selected=+d.view;openPanel('view')}
 if('swap'in d){selected=1-selected;openPanel(dialog.dataset.mode)}
 if('order'in d){order.reverse();openPanel('belly')}
 if('save'in d){samples[selected].crop=dialog.dataset.mode==='snap';dialog.dataset.saved='yes';openPanel('book')}
 if('page'in d){page=1-page;openPanel('page')}
 if('run'in d)demo(+d.run)
})
document.addEventListener('keydown',e=>{
 if(e.repeat||e.target.matches('input,textarea'))return
 altOnly=e.key==='Alt'
 if(e.key==='Escape')menu(false)
 if(!e.ctrlKey&&!e.metaKey&&!e.altKey&&/^[1-6]$/.test(e.key))openPanel(tools[+e.key-1][0])
})
document.addEventListener('keyup',e=>{
 if(e.key!=='Alt'||!altOnly||e.target.matches('input'))return
 const now=performance.now()
 if(lastAlt&&now-lastAlt<480){
  e.preventDefault()
  if(dialog.open&&dialog.dataset.mode==='desk')toggle($('.dial',dialog))
  else openPanel('desk')
  lastAlt=0
 }else lastAlt=now
})

// Move one shared character between reserved spaces in the three scenes
const traveller=$('.traveller'),thought=$('.thought'),main=$('main')
const docks=$$('.dock')
let buddySize,pageWidth,stops=[],pending=false,scene=-1
function layoutBuddy(){
 const rect=main.getBoundingClientRect(),size=traveller.offsetWidth;buddySize=size;pageWidth=main.clientWidth
 stops=docks.map(el=>{
  const b=el.getBoundingClientRect()
  return {x:b.left-rect.left,y:b.top-rect.top,s:b.width/size,at:b.top+scrollY+b.height/2-innerHeight*.45}
 })
 stops[0].at=Math.max(0,stops[0].at)
 stops[1].at=Math.max(stops[0].at+150,stops[1].at+innerHeight*.17)
 stops[2].at=Math.max(stops[1].at+150,stops[2].at+innerHeight*.21)
 positionBuddy()
}
function positionBuddy(){
 pending=false
 if(!stops.length)return
 const idx=scrollY<stops[1].at?0:1,a=stops[idx],b=stops[idx+1]
 const start=idx===1?a.at+Math.min(260,(b.at-a.at)*.32):a.at
 let t=Math.min(1,Math.max(0,(scrollY-start)/(b.at-start)))
 t=t*t*(3-2*t)
 const next=idx+(t>.5?1:0),quiet=still||paused
 if(quiet)t=Math.round(t)
 const arc=Math.sin(t*Math.PI),lerp=k=>a[k]+(b[k]-a[k])*t
 const small=innerWidth<=840, size=buddySize
 const phase=Math.min(1,t*6,(1-t)*6)
 const bend=phase*phase*(3-2*phase)
 const scale=small?lerp('s')*(1-bend)+bend*38/size:lerp('s')
 const x=small?lerp('x')*(1-bend)+bend*(pageWidth-39):lerp('x')+arc*(idx?112:-24)
 traveller.style.pointerEvents='none'
 $('#buddy').style.pointerEvents=phase>0.3?'none':'auto'
 traveller.style.transform='translate3d(' +x+'px,'+(lerp('y')-arc*44)+'px,0) scale('+scale+')'
 const text=next===0?'Did you save that?':next===1?['That bit right there','One more scroll','Seams invisible!','Two pages, one file'][step]:'Try “picnic”'
 if(scene!==next||text!==thought.textContent){
  scene=next
  traveller.classList.toggle('away',next>0)
  traveller.classList.toggle('last',next===2)
  thought.textContent=text
  if(!quiet)move(thought,{opacity:[0,1]},{duration:.35})
 }
 thought.style.opacity=quiet?1:Math.max(0,1-(small?bend:arc)*1.6)
}
function queueBuddy(){if(!pending){pending=true;requestAnimationFrame(positionBuddy)}}
window.addEventListener('scroll',queueBuddy,{passive:true})
window.addEventListener('resize',layoutBuddy)
document.addEventListener('scene',queueBuddy)
new ResizeObserver(layoutBuddy).observe(main)
document.fonts.ready.then(layoutBuddy)
layoutBuddy()
const reveal=new IntersectionObserver(entries=>entries.forEach(e=>{
 if(!e.isIntersecting)return
 reveal.unobserve(e.target)
 if(!paused)move(e.target,{opacity:[0,1],transform:['translateY(28px)','translateY(0px)']},{duration:.68})
}),{threshold:.18})
$$('.theatre,.calendar,.story').forEach(el=>reveal.observe(el))
