// the corner pieces looked the wrong way; the box of the passage closes at the bottom
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Grounds.cs',[
 ['(w.alongX ? Vector3.right : Vector3.forward) * gap, Vector3.up * (hi - lo)','(w.alongX ? Vector3.right * -w.way : Vector3.forward * w.way) * gap, Vector3.up * (hi - lo)'],
 ['(w.alongX ? Vector3.forward : Vector3.right) * 0.6f, Vector3.up * (hi - lo)','Vector3.Cross((w.alongX ? Vector3.right : Vector3.forward) * away, Vector3.up) * 0.6f, Vector3.up * (hi - lo)'],
 ['Outer("wall corrugated", false, -15, -1, 9.2f, 32.2f, 3.9f, 7.3f, false);','Outer("wall corrugated", false, -15, -1, 9.2f, 32.2f, 3.8f, 7.3f, false);'],
 ['Outer("wall corrugated", true, 32, 1, -15.25f, -12.1f, 3.9f, 7.3f, false);','Outer("wall corrugated", true, 32, 1, -15.25f, -12.1f, 3.8f, 7.3f, false);'],
]);
