// Paint on tanks and walls of Harrow Lane, most of it washed off. node ghosts.mjs <out folder>
import fs from 'fs'; import {spawn} from 'child_process'; import path from 'path'
const D=path.resolve('.'), O=path.resolve(process.argv[2]), EDGE='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', T={}
const ghost=(k,w,h,b,s,cut)=>T[k]=[w,h,`<!doctype html><meta charset=utf8><style>*{margin:0}body{width:${w}px;height:${h}px;overflow:hidden;background:transparent}</style><svg width="${w}" height="${h}"><filter id="g" x="0" y="0" width="100%" height="100%"><feTurbulence type="fractalNoise" baseFrequency=".05 .09" numOctaves="4" seed="${s}" result="a"/><feColorMatrix in="a" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 6 3 0 0 ${cut}" result="m"/><feTurbulence type="fractalNoise" baseFrequency=".011 .004" numOctaves="4" seed="${s+4}" result="c"/><feColorMatrix in="c" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 5 2 0 0 -2.5" result="n"/><feComposite in="SourceGraphic" in2="m" operator="in" result="x"/><feComposite in="x" in2="n" operator="in"/></filter><g filter="url(#g)">${b}</g></svg>`]
const t=(s,x,y,z,len,c='#b9ad8a',f='Rockwell',w=700,e='')=>`<text x="${x}" y="${y}" font-family="${f}" font-weight="${w}" font-size="${z}" text-anchor="middle" ${len?`textLength="${len}"`:''} fill="${c}" ${e}>${s}</text>`
ghost('Ghost_Felt',1024,512,t('FELT',512,330,330,940),611,-3.5)
ghost('Ghost_Foam',1024,512,t('FOAM',512,330,320,960),617,-3.45)
ghost('Ghost_Glue',1024,512,t('GLUE',512,330,320,940)+t('DO NOT TASTE',512,440,74,620,'#a4483a'),621,-3.4)
ghost('Ghost_Mills',2048,256,t('KESSLER MILLS',1024,196,214,1960),631,-3.5)
ghost('Ghost_Orton',2048,256,t('ORTON COLD STORE',1024,196,196,1980,'#9fb0b2','Bahnschrift'),637,-3.45)
ghost('Ghost_Buttons',2048,640,t('BUTTONS, THREAD',1024,220,216,1900)+t('&amp; EYES',1024,420,216,800,'#b0563f')+t('open on the side',1024,560,96,900,'#b9ad8a','Georgia',400,'font-style="italic"'),641,-3.5)
// In the yard, where everybody walked past.
ghost('Ghost_Smile',2048,512,t('NINE HOURS.',1024,220,210,1500)+t('ONE SMILE.',1024,440,210,1500,'#a4483a'),661,-3.35)
// On the asphalt of the yard.
ghost('Ghost_Load',1024,512,t('KEEP CLEAR',512,220,170,960,'#b59a4a','Bahnschrift')+t('LOADING',512,420,170,820,'#b59a4a','Bahnschrift'),647,-3.6)
ghost('Ghost_Staff',512,512,t('STAFF',256,210,160,460,'#b59a4a','Bahnschrift')+'<path d="M256 470V270M170 350L256 262L342 350" stroke="#b59a4a" stroke-width="44" fill="none"/>',653,-3.6)
fs.mkdirSync(O,{recursive:true}); fs.mkdirSync('old',{recursive:true}); const only=process.argv[3]?.split(","), jobs=Object.entries(T).filter(e=>!only||only.includes(e[0]))
const run=([k,[w,h,html]],slot)=>new Promise(done=>{fs.writeFileSync(`old/${k}.html`,html); const out=`${O}/${k}_color.png`; fs.rmSync(out,{force:true}); const p=spawn(EDGE,['--headless=new','--disable-gpu','--hide-scrollbars','--no-first-run','--default-background-color=00000000',`--user-data-dir=${D}/old/p${slot}`,`--window-size=${w},${h}`,`--screenshot=${out}`,'file:///'+(D+`/old/${k}.html`).replace(/\\/g,'/')],{stdio:'ignore'}); p.on('exit',()=>{console.log(k,fs.existsSync(out)?fs.statSync(out).size:'MISSING'); done()})})
await Promise.all([0,1,2,3].map(async s=>{while(jobs.length) await run(jobs.shift(),s)}))
