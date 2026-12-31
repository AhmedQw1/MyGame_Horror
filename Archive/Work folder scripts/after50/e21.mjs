import fs from 'fs'; import {ed} from './ed.mjs'
let g=fs.readFileSync('after50/ground.mjs','utf8'); const r=(a,b)=>{if(!g.includes(a))throw 'no '+a.slice(0,60); g=g.replace(a,b)}
r("half3 c = lerp(lerp(ground, gravel, loose), yard, town);","ground *= 0.55; gravel *= 0.6; yard *= 0.64; half3 c = lerp(lerp(ground, gravel, loose), yard, town);")
r("tar *= half3(0.325, 0.332, 0.35)","tar *= half3(0.235, 0.242, 0.258)"); r("tar = lerp(tar, ground * 0.85, drift * 0.85)","tar = lerp(tar, ground * 1.15, drift * 0.8)")
r("lerp(lerp(0.24 + 0.18 * (1 - mid), 0.33, wet), 0.93","lerp(lerp(0.20 + 0.14 * (1 - mid), 0.28, wet), 0.93"); r("half3(0.36, 0.335, 0.27)","half3(0.30, 0.28, 0.23)")
fs.writeFileSync('after50/ground.mjs',g)
const L='proj/Assets/MonsterSuit/Shaders/Leaves.shader'; let l=fs.readFileSync(L,'utf8'); const q='s.albedo = pic.rgb * _BaseColor.rgb;'; if(!l.includes(q)) throw 'leaf'; l=l.replace(q,'s.albedo = lerp(dot(pic.rgb, half3(0.3, 0.6, 0.1)).xxx, pic.rgb, 0.66) * half3(0.90, 0.94, 1.0) * _BaseColor.rgb; /* a photo by day is greener than a forest at night */'); fs.writeFileSync(L,l)
ed('Editor/Outside.Gate.cs',[['Spot("Puddle1", G(-0.9f, 0, -3.3f), 2.6f, 1.7f, 20); Spot("Puddle0", G(1.7f, 0, -6.4f), 3.4f, 2.0f, 75); ','']])
let s=fs.readFileSync('s3art/roadside.mjs','utf8'); const z=(a,b,all)=>{if(!s.includes(a))throw 'no '+a.slice(0,50); s=all?s.replaceAll(a,b):s.replace(a,b)}
z("const sign=(k,w,h,css,b,s,cut,o=.9)=>S[k]=[w,h,page(w,h,b+rust(s,cut)+dirt(s+3,o),css)]","const sign=(k,w,h,css,b,s,cut,o=.9,clip='')=>S[k]=[w,h,page(w,h,`<div style=\"position:absolute;inset:0;${css};${clip&&'clip-path:'+clip}\">`+b+rust(s,cut)+dirt(s+3,o)+'</div>','background:transparent')]; const TRI='polygon(50% 3%,51.5% 3.6%,99% 89.6%,98% 90.4%,2% 90.4%,1% 89.6%,48.5% 3.6%)'")
z(",103,-18.0,.55)",",103,-18.0,.55,TRI)"); z(",109,-18.3,.55)",",109,-18.3,.55,TRI)"); z(",113,-18.1,.55)",",113,-18.1,.55,'circle(48.6%)')"); z("'--hide-scrollbars',","'--hide-scrollbars','--default-background-color=00000000',")
fs.writeFileSync('s3art/roadside.mjs',s)
