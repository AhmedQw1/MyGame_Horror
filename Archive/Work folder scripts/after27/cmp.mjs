import fs from 'fs';
const [a,b]=process.argv.slice(2).map(f=>{const m=new Map();for(const l of fs.readFileSync(f,'utf8').split(/\r?\n/)){const q=/^(\w+) (.*?) px (\d+) places (\d+) at (.*)$/.exec(l);if(q){const k=q[1]+' '+q[2];const o=m.get(k);if(!o||+q[3]>o.px)m.set(k,{px:+q[3],n:+q[4],rest:q[5]});}}return m;});
const out=[];for(const[k,v]of b){if(/^(TWIN|CLEAR)/.test(k))continue;const o=a.get(k);if(!o||v.px>o.px*1.6+40)out.push([v.px-(o?o.px:0),k+' px '+(o?o.px:'-')+' -> '+v.px+' places '+(o?o.n:'-')+' -> '+v.n+' at '+v.rest]);}
out.sort((x,y)=>y[0]-x[0]);console.log(out.length);for(const o of out.slice(0,60))console.log(o[1].slice(0,210));
