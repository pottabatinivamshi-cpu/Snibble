// All layers use the sticker's original coordinate space
let serial=0
function rig(container){
 const id='eye'+serial++
 const eye=(side,path,lid,x,y,r)=>`
 <clipPath id="${id+side}"><path d="${path}"/></clipPath>
 <g class="eye ${side}">
 <path fill="white" stroke="#090706" stroke-width="10" d="${path}"/>
 <g clip-path="url(#${id+side})"><g class="look">
 <circle cx="${x}" cy="${y}" r="${r}" fill="#080606"/>
 <circle cx="${x+14}" cy="${y-10}" r="10" fill="white"/>
 </g></g></g>
 <path d="${lid}" fill="none" stroke="#080606" stroke-width="16"/>`
 const img=container.querySelector('img')
 const layer=document.createElement('div')
 layer.className='character'
 layer.setAttribute('aria-hidden','true')
 layer.innerHTML=`<svg viewBox="0 0 1254 1254" stroke="none">
 <image href="snibble.webp" width="1254" height="1254"/>
 <path fill="#fdb27f" d="M332 745Q380 731 470 733L476 763L459 808Q430 839 356 814Z M548 726L733 690L755 699L735 777Q675 832 567 798Z M455 897H609V982H455Z"/>
 ${eye('left','M342 759Q402 743 468 746C487 813 359 840 342 759Z','M339 758Q401 740 469 745',425,756,38)}
 ${eye('right','M564 735Q649 710 731 708C748 794 588 830 564 735Z','M561 734Q651 711 737 708',676,731,43)}
 <path d="M467 747C485 808 419 838 481 863C397 853 477 798 467 747" fill="#080606"/>
 <g class="expression">
 <path fill="#fdb27f" d="M533 645Q692 575 761 646L779 681L552 691Z"/>
 <path class="brow" fill="#070505" d="M550 685Q526 672 547 641C657 606 719 590 766 669C700 643 653 657 550 685Z"/>
 </g>
 <path class="mouth" d="M481 936 Q524 920 577 929" stroke="#090606" stroke-width="14" fill="none"/>
 <g class="happy"><path fill="#100909" d="M465 916 Q524 928 605 900 C587 987 495 990 465 916Z"/>
 <path fill="white" d="M480 925Q542 934 591 914L581 931Q536 944 490 936Z"/>
 <path fill="#ed7672" d="M515 957Q534 941 559 956Q540 966 515 957"/></g>
 <g class="cup west"><path fill="#1134ed" stroke="black" stroke-width="13" d="M263 664C110 721 185 920 292 927Q207 777 263 664Z"/><path d="M230 705Q200 738 206 784" fill="none" stroke="#acbcff" stroke-width="17"/></g>
 <g class="cup east"><ellipse transform="rotate(16 985 782)" cx="985" cy="782" rx="103" ry="148" stroke="black" stroke-width="12" fill="#1035f5"/>
 <path d="M958 676Q924 703 916 764" stroke="#b6bcff" stroke-width="16" fill="none"/>
 <path fill="#ffe825" d="M1040 698L1003 765 1049 761 952 874 989 799 950 799Z"/></g>
 </svg>`
 img.replaceWith(layer)
}
function installCharacters(){
 document.querySelectorAll('#buddy,#guideBuddy,.face,.aside').forEach(el=>{
  if(el.querySelector('img'))rig(el)
 })
}
installCharacters()
const passive={passive:true}
let frame=0,point=null
function follow(){
 frame=0
 if(still||paused)return
 const root=dialog.open?dialog:main
 const jobs=[]
 for(const el of root.querySelectorAll('.character')){
  const box=el.getBoundingClientRect()
  if(!box.width||box.bottom<0||box.top>innerHeight)continue
  const x=point?point.x-box.left-box.width/2:0,y=point?point.y-box.top-box.height*.59:0
  const d=Math.hypot(x,y), scale=Math.max(d,box.width*.4,85)
  jobs.push([el,x/scale,y/scale,d<box.width*.75&&!!point])
 }
 for(const [el,x,y,near] of jobs){
  el.style.setProperty('--px',(x*29-9).toFixed(1)+'px')
  el.style.setProperty('--py',(y*16).toFixed(1)+'px')
  el.style.setProperty('--tilt',(x*5).toFixed(2)+'deg')
  el.style.setProperty('--shift',(x*2).toFixed(2)+'%')
  el.style.setProperty('--nod',(y*1.8).toFixed(2)+'%')
  el.classList.toggle('near',near)
 }
}
function queue(){if(!frame)frame=requestAnimationFrame(follow)}
function reset(){point=null;queue()}
window.addEventListener('pointermove',e=>{point={x:e.clientX,y:e.clientY};queue()},passive)
window.addEventListener('scroll',queue,passive)
document.documentElement.addEventListener('pointerleave',reset)
window.addEventListener('blur',reset)
dialog.addEventListener('close',reset)
document.addEventListener('scene',queue)
function react(){
 if(still||paused)return
 const active=dialog.open?dialog:main
 active.querySelectorAll('.character').forEach(el=>{
  el.classList.add('beat')
  clearTimeout(el.endBeat)
  el.endBeat=setTimeout(()=>el.classList.remove('beat'),630)
 })
}
document.addEventListener('pointerdown',e=>{
 point={x:e.clientX,y:e.clientY};queue();react()
},passive)
document.addEventListener('click',()=>{installCharacters();queue();react()})
document.addEventListener('keydown',e=>{if(!e.repeat&&!e.target.matches('input')){installCharacters();queue();react()}})
document.addEventListener('keyup',()=>{installCharacters();queue()})
function blink(){
 if(!document.hidden&&!still&&!paused){
  const el=dialog.open?(dialog.querySelector('.face .character')||dialog.querySelector('.aside .character')):traveller.querySelector('.character')
  if(el){el.classList.add('blink');setTimeout(()=>el.classList.remove('blink'),135)}
 }
 setTimeout(blink,2750+Math.random()*3600)
}
setTimeout(blink,2300)
window.addEventListener('pointerup',e=>{if(e.pointerType!=='mouse')reset()},passive)
window.addEventListener('pointercancel',reset,passive)

// Guide mascot travels from its installation dock to a sticky feeding stage.
function snackBreak(){
 const run=$('.snackRun'), stage=$('.snackStage'), target=$('.snackTarget')
 const dock=$('.snackDock'), head=$('#guideBuddy'), face=$('.character',head)
 const svg=$('svg',face)
 svg.insertAdjacentHTML('beforeend',`
 <g class="jaw" style="display:none">
  <clipPath id="snackLips"><ellipse cx="530" cy="940" rx="128" ry="103"/></clipPath>
  <g clip-path="url(#snackLips)" stroke="#100807" stroke-width="6">
   <ellipse cx="530" cy="940" rx="130" ry="106" fill="#100807"/>
   <path fill="#ed4241" d="M410 1018Q451 962 523 988Q584 954 652 1010V1050H410Z"/>
   <path fill="#fff6e3" d="M395 813H665V880Q612 900 590 888Q545 901 524 890Q479 900 462 888Q418 897 395 878Z M462 888L466 842M524 890V827M590 888L585 839 M425 1050V1021Q457 1008 481 1020Q516 1007 537 1020Q574 1006 594 1018Q622 1009 645 1023V1060Z M481 1020V1050M537 1020V1051M594 1018V1048"/>
  </g>
  <ellipse cx="530" cy="940" rx="128" ry="103" stroke="#100807" stroke-width="12"/>
 </g>`)
 const jaw=$('.jaw',head), tray=$('.snackCards',target), note=$('.snackNote',stage)
 const shots=['weekend.webp','coffee.webp','hills.webp','weekend.webp','coffee.webp','snibble-windows.jpg']
 const cards=[]
 function loadShots(){
  if(cards.length)return
  shots.forEach((src,i)=>{
   const img=new Image()
   img.alt=''
   img.style.objectPosition=i===3||i===4?'center bottom':'center top'
   img.src=src
   cards.push(tray.appendChild(img))
  })
 }
 const clamp=x=>Math.max(0,Math.min(1,x))
 const smooth=x=>{x=clamp(x);return x*x*(3-2*x)}
 let raf=0,last=0,clock=.46,finish=null,visible=false
 function wake(){if(!raf&&visible&&!document.hidden&&!dialog.open&&!run.hidden)raf=requestAnimationFrame(draw)}
 function draw(now){
  raf=0
  if(!visible||document.hidden||dialog.open||run.hidden){last=0;return}
  loadShots()
  const dt=last?Math.min(60,now-last):0
  last=now
  const origin=dock.getBoundingClientRect(), end=target.getBoundingClientRect()
  const bounds=run.getBoundingClientRect(), h=stage.offsetHeight
  const progress=-bounds.top/(bounds.height-h)
  const mobile=innerWidth<=840
  const travel=smooth((Math.min(h*.32,220)-origin.top)/Math.max(100,end.top-origin.top-h*.16))
  const slide=smooth((Math.min(h,780)-bounds.top)/(.94*Math.min(h,780)))
  const startX=origin.left+origin.width/2, startY=origin.top+origin.height/2
  const reach=end.left+end.width/2-startX
  // Tuck into the margin while crossing the installation steps on phones.
  const tuck=mobile?smooth(travel*6)*(1-slide):0
  const x=reach*slide+tuck*(bounds.width-startX-18)
  const y=(end.top+end.height/2-startY)*travel
  const size=(origin.width+(end.width-origin.width)*slide)*(1-tuck)+tuck*36
  // Let native sticky positioning carry the rig during a swipe.
  const pinned=bounds.top<=0
  const parent=pinned?target:dock
  if(head.parentNode!==parent)parent.appendChild(head)
  const feeding=pinned && progress<.68
  if(feeding)finish=null
  if(progress>=.68&&finish===null)finish=Math.ceil(clock)

  const playing=feeding||(finish!==null&&clock<finish&&progress>=.68)
  const speed=finish===null?1:1.7
  if(playing)clock=Math.min(finish??Infinity,clock+dt*speed/1050)
  const full=progress>=.68&&clock>=finish
  note.style.opacity=smooth((slide-.85)/.15)
  const flying=travel>0&&!full
  head.classList.toggle('flying',flying)
  head.classList.toggle('satisfied',full)
  stage.classList.toggle('full',full)
  head.style.pointerEvents=travel>0&&slide<1?'none':''
  const active=playing&&!full
  head.classList.toggle('chewing',active)
  const phase=clock%1
  const open=active?smooth((phase-.32)/.39)*(1-smooth((phase-.91)/.09)):0
  const dip=active?Math.sin(phase*Math.PI*2)*size*.021:0
  const lean=active?(Math.floor(clock)%2?1:-1)*open*5:0
  if(pinned){
   head.style.transform=`translateY(${dip}px) rotate(${lean}deg)`
   tray.style.transform=`translateY(${dip}px)`
  }else{
   head.style.transform=travel?`translate3d(${x}px,${y}px,0) scale(${size/origin.width})`:''
  }
  jaw.style.display=active?'':'none'
  jaw.style.transform=`scale(${.42+open*.58},${.055+open*.945})`
  if(active){
   face.style.setProperty('--bounce',(-open*20)+'px')
   for(let i=0;i<cards.length;i++){
    const n=Math.floor(clock)+i+1, card=cards[n%cards.length]
    if(i>=4||!card.naturalWidth){card.style.opacity=0;continue}
    const remaining=n-clock, t=1-remaining/4, side=n%2?-1:1
    const path=t*Math.PI
    const distance=(1-t)*.55+.22*Math.sin(path)
    // Settle at the centre before shrinking behind the teeth.
    const approach=smooth((remaining-.17)/.55)
    const dx=side*bounds.width*distance*approach
    const dy=((n%4<2?1:-1)*Math.min(h*.22,bounds.width*.34)-size*.12)*Math.sin(path)*approach
    const zoom=(.38+.68*Math.sin(path))*(.27+.73*approach)*smooth((remaining-.07)/.11)
    card.style.opacity=smooth(t*6)*smooth(slide*3-2)*(finish!==null&&n>finish?clamp((finish-clock)*3):1)
    card.style.transform=`translate(-50%,-50%) translate3d(${dx}px,${dy}px,0) perspective(650px) rotateY(${side*(68-106*t)*approach}deg) rotateZ(${side*(13-32*t)*approach}deg) scale(${zoom})`
   }
   wake()
  }else{
   last=0
   for(const card of cards)card.style.opacity=0
  }
 }
 function sync(){
  run.hidden=paused||still
  if(run.hidden){
   if(head.parentNode!==dock)dock.appendChild(head)
   head.style.transform=head.style.pointerEvents=''
   head.classList.remove('flying','chewing','satisfied')
   jaw.style.display='none'
  }else wake()
 }
 new IntersectionObserver(([e])=>{visible=e.isIntersecting;wake()}).observe($('#install'))
 new ResizeObserver(wake).observe(dock)
 window.addEventListener('scroll',wake,passive)
 window.addEventListener('resize',wake)
 document.addEventListener('visibilitychange',wake)
 dialog.addEventListener('close',wake)
 document.addEventListener('scene',sync)
 sync()
}
snackBreak()
