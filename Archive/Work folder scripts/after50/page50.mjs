import fs from 'fs'; const P='after50/page/p/', n=process.argv[2]||'74', speed=fs.existsSync('after50/speed.html')?fs.readFileSync('after50/speed.html','utf8'):'';
for (const f of fs.readdirSync(P)) fs.unlinkSync(P+f);
const cp=(a,b)=>{ fs.copyFileSync(a,P+b); return 'p/'+b };
const pair=(k,t)=>`<figure><h3>${t}</h3><div class="two"><div><img loading="lazy" src="${cp('out50/before_spots/'+k+'_start.jpg','b_'+k+'.jpg')}" alt="${t}, version 0.4.2"><span>Before, 0.4.2</span></div><div><img loading="lazy" src="${cp('after50/after_spots'+n+'/'+k+'_start.jpg','a_'+k+'.jpg')}" alt="${t}, version 0.5.0"><span>After</span></div></div></figure>`;
const one=(src,k,t)=>`<figure><img loading="lazy" src="${cp(src,k+'.jpg')}" alt="${t}"><figcaption>${t}</figcaption></figure>`;
const g=(d,k)=>`after50/p${n}${d}/${k}_start.jpg`, dr=k=>`after50/d${n}/${k}.jpg`;
const cfg=JSON.parse(fs.readFileSync('after50/page50.json','utf8'));
const sec=s=>`<section class="band${s.dark?' dark':''}" id="${s.id}"><div class="in"><h2>${s.title}</h2><p>${s.text}</p>${s.big?one(s.big[0]=='drive'?dr(s.big[1]):g(s.big[0],s.big[1]),'big_'+s.id,s.big[2]):''}<div class="grid">${s.one.map(([d,k,t],i)=>one(d=='drive'?dr(k):g(d,k),s.id+i,t)).join('')}</div>${s.pairs.map(([k,t])=>pair(k,t)).join('')}</div></section>`;
const old=fs.readFileSync('out50/page/index.html','utf8'); let css=old.slice(old.indexOf('<style>')+7, old.indexOf('</style>'));
css+=`figure{margin:0}figcaption,.two span{display:block;padding:8px 0 0;font-size:16px;color:#c9c3b4}.two{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:22px 14px;margin:22px 0 40px}.dark{background:#0b1222}figure h3{margin:26px 0 10px}table{margin:0 0 26px;border-collapse:collapse;font-variant-numeric:tabular-nums}td,th{padding:8px 22px 8px 0;text-align:left;border-bottom:1px solid #33415f}@media(max-width:760px){.two,.grid{grid-template-columns:minmax(0,1fr)}}`;
const html=`<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8"><title>${cfg.title}</title>
<meta name="claude:search" content="${cfg.search}">
<meta name="viewport" content="width=device-width,initial-scale=1">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Rokkitt:wght@700;800&family=Barlow:wght@400;600&display=swap">
<style>${css}</style></head><body>
<header class="band red"><div class="in"><h1>${cfg.h1}</h1><p>${cfg.lead}</p></div></header>
<nav>${cfg.sections.map(s=>`<a href="#${s.id}">${s.nav}</a>`).join('')}<a href="#speed">Speed</a></nav>
<main>${cfg.sections.map(sec).join('')}<section class="band red" id="speed"><div class="in"><h2>Speed and checks</h2>${speed}</div></section></main></body></html>`;
fs.writeFileSync('after50/page/index.html',html); console.log(html.length, fs.readdirSync(P).length);
