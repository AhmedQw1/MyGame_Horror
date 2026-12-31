import fs from 'fs';
let f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Scripts/AutoTest.Crew.cs';let t=fs.readFileSync(f,'utf8');
let a='"arrived" => () => Arrival.Instance == null || Arrival.Instance.Over,';if(t.split(a).length!==2)throw 'x';
t=t.replace(a,a+' "yard" => () => Arrival.Instance != null && Arrival.Instance.Stage.Value == Trip.Out,');fs.writeFileSync(f,t);
f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/ct/scenarios.mjs';t=fs.readFileSync(f,'utf8');
a="  lag:S(";if(t.split(a).length!==2)throw 'y';
// Ports are given in order, so the new case goes to the very end.
const end=t.lastIndexOf('\n};')<0?t.lastIndexOf('}'):t.lastIndexOf('\n};');let head=t.slice(0,end).trimEnd();if(!head.endsWith(','))head+=',';
t=head+`
  path:S('two go in over the forest path without suits, before the staff door has opened',[
    H('open lan cap 2; wait players 2; start; wait night; wait all; bot; wait yard 260; still; put 0 -30 0.3 9 0; wait 3; dump; mark one; put 1 -28 0.3 9 0; wait arrived 10; wait 2; dump; leave',{players:2,args:['-msarrive','1']}),F('ali','join; ready; wait night; bot; wait yard 260; still; wait ending',{players:2,args:['-msarrive','1']})],{limit:330,check:logs=>{const n=[...logs[0].matchAll(/arrival: (\\w+)/g)].map(m=>m[1]);console.log("  the trip: "+n.join(", "));return n.at(-1)==="Done"?[]:["the night did not begin"]}}),`+t.slice(end);
fs.writeFileSync(f,t);
