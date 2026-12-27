const {chromium}=require('playwright-core')
const assert=require('node:assert/strict')

async function check(browser,width,height){
 const page=await browser.newPage({viewport:{width,height},isMobile:true,hasTouch:true,deviceScaleFactor:2})
 const errors=[]
 page.on('pageerror',e=>errors.push(e.message))
 await page.goto('http://127.0.0.1:8080/')
 await page.evaluate(()=>document.fonts.ready)
 const scroll=async progress=>page.evaluate(p=>{
  const run=document.querySelector('.snackRun')
  scrollTo({top:scrollY+run.getBoundingClientRect().top+p*(run.offsetHeight-document.querySelector('.snackStage').offsetHeight),behavior:'instant'})
 },progress)
 await scroll(.16)
 await page.waitForSelector('#guideBuddy.chewing',{timeout:5000})
 await page.evaluate(()=>Promise.all([...document.querySelectorAll('.snackCards img')].map(img=>img.decode())))
 const stats=await page.evaluate(async()=>{
  const head=document.querySelector('#guideBuddy')
  const jaw=head.querySelector('.jaw > ellipse')
  const cards=[...document.querySelectorAll('.snackCards img')]
  const gaps=[],bites=new Set()
  let last=0,worst=0,drift=0
  const start=performance.now()
  while(performance.now()-start<3400){
   const now=await new Promise(requestAnimationFrame)
   if(last)gaps.push(now-last)
   last=now
   if(gaps.length<35)scrollBy({top:3,behavior:'instant'})
   const mouth=jaw.getBoundingClientRect()
   const box=head.getBoundingClientRect()
   drift=Math.max(drift,Math.abs(box.y+box.height/2-innerHeight/2))
   for(const [i,img] of cards.entries()){
    const r=img.getBoundingClientRect()
    if(+img.style.opacity && r.width>1 && r.width<mouth.width*.25 && mouth.height>mouth.width*.48){
     bites.add(i%2)
     const delta=Math.hypot(r.left+r.width/2-mouth.left-mouth.width/2,r.top+r.height/2-mouth.top-mouth.height/2)
     worst=Math.max(worst,delta)
    }
   }
  }
  gaps.sort((a,b)=>a-b)
  return {sides:bites.size,worst,drift,p95:gaps[Math.floor(gaps.length*.95)],overflow:document.documentElement.scrollWidth-innerWidth}
 })
 console.log('MOBILE',width,height,JSON.stringify(stats))
 await scroll(.91)
 await page.waitForSelector('#guideBuddy.satisfied',{timeout:3000})
 await scroll(.3)
 await page.waitForSelector('#guideBuddy.chewing',{timeout:3000})
 await scroll(-.6)
 await page.waitForSelector('.snackDock #guideBuddy',{state:'attached',timeout:3000})
 await page.emulateMedia({reducedMotion:'reduce'})
 await page.reload()
 assert.equal(await page.locator('.snackRun').isVisible(),false)
 assert.deepEqual(errors,[])
 assert.equal(stats.sides,2)
 assert.ok(stats.worst<1 && stats.overflow===0 && stats.drift<height*.06)
 await page.close()
}
;(async()=>{
 const browser=await chromium.launch({channel:'chrome'})
 try{
  for(const size of [[360,800],[390,844],[430,932],[844,390]])await check(browser,...size)
 }finally{await browser.close()}
})()
