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
