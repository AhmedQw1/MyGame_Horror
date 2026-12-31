// The last findings of the map check after stage 3.
import fs from 'fs'; const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/'; let bad=0;
function f(file,list){let t=fs.readFileSync(R+file,'utf8');for(const [a,b] of list){const n=t.split(a).length-1;if(n!==1){console.log(file,n,'x',a.slice(0,90));bad++;continue}t=t.replace(a,()=>b)}fs.writeFileSync(R+file,t)}
f('Editor/Works.Quests.cs',[
 ['(V(12.175f, 1.85f, 31.2f), 90f)','(V(12.175f, 1.85f, 32.6f), 90f)'],['(V(11.825f, 1.85f, 20.9f), 270f)','(V(5.6f, 1.85f, 19.175f), 0f)'],
 ['On(-0.96f + i * 0.64f, 2.2f, 1.44f)','On(-0.96f + i * 0.64f, 2.156f, 1.44f)'],
 ['new[] { V(s, 1.06f, 26.05f), V(s, 2.74f, 26.05f) }','new[] { V(s, 1.08f, 26.05f), V(s, 2.74f, 26.05f) }']]);
f('Editor/Works.Fun.cs',[
 ['("dressform", 11.1f, 14.9f, 220, 0)','("dressform", 10.7f, 16.4f, 220, 0)'],['("dressform", 13.4f, 40.7f, 120, 0)','("dressform", 14.6f, 40.2f, 120, 0)'],['("plastic_monobloc_chair_01", -14.4f, 26.1f, 200, 0)','("plastic_monobloc_chair_01", -13.1f, 17.6f, 250, 0)'],
 ['a.position = g + V(0, 0.95f, 0)','a.position = g + V(0, 0.935f, 0)']]);
f('Editor/Check.cs',[['("^CUT .*Audience/Guest", "they sit in their seats"),','("^CUT .*Audience/Guest", "they sit in their seats"), ("^(CUT|FLOAT) .*Confetti cannon/.*Confetti cannon/", "a barrel lies in its wagon"), ("^WALL .*Foam floor", "foam lies on the floor and goes a little into it"),']]);
console.log(bad?'NOT all':'all done');
