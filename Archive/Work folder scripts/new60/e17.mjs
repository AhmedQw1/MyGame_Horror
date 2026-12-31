import fs from 'fs'; import {ed} from '../after50/ed.mjs'
ed('Scripts/AutoTest.Crew.cs',[[`                case "words": Log(`,`                case "jump": if (Arrival.Instance != null) Arrival.Instance.Invoke("Jump", 0f); break;
                case "words": Log(`]])
let f='ct/scenarios.mjs', t=fs.readFileSync(f,'utf8'); if(!t.includes('  skipped:S(')) t=t.replace("  late:S(",`  skipped:S('the host skips the drive: everybody still hears what the night is about',[
    H('open lan cap 2; wait players 2; start; wait night; wait all; wait 14; words; jump; wait 6; words; wait 7; words; wait 7; words; wait 7; words; leave'),
    F('ali','join; ready; wait night; wait all; wait 22; words; wait 14; words; wait ending')],{limit:240}),
  late:S(`); fs.writeFileSync(f,t)
let c='proj/CHANGELOG.md', q=fs.readFileSync(c,'utf8'), i=q.indexOf('0.5.0'); let nl=q.includes('\r\n')?'\r\n':'\n'; let head=q.slice(0,i), k=head.lastIndexOf(nl+'- '); let e=head.indexOf(nl,k+3); if(!head.includes('joins late no longer')) q=head.slice(0,e)+nl+'- Whoever joins late no longer sees a friend next to the hook instead of on it.'+head.slice(e)+q.slice(i); fs.writeFileSync(c,q)
