import fs from 'fs';
const f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Scripts/AutoTest.Scout.cs';let t=fs.readFileSync(f,'utf8');
const i=t.indexOf('            // One line for each piece and kind, the biggest first.');const j=t.indexOf('Sight.byHand = false;\n',i)<0?t.indexOf('Sight.byHand = false;',i):t.indexOf('Sight.byHand = false;',i);if(i<0||j<0)throw 'x';
let body=t.slice(i,j);const nl=t.includes('\r\n')?'\r\n':'\n';
t=t.slice(0,i)+'            Sight.byHand = false;'+t.slice(j+'Sight.byHand = false;'.length);
// written after every round, so that a check that is stopped halfway still says something
const lines=body.split(nl).map(s=>s.trim()).filter(Boolean);
const loop='            foreach (bool open in new[] { false, true })'+nl;const k=t.lastIndexOf(loop,i);if(k<0)throw 'loop';
const local='            // One line for each piece and kind, the biggest first. Written after both rounds, so a check that is stopped halfway still tells something.'+nl+'            void Write()'+nl+'            {'+nl+lines.slice(1).map(s=>'                '+s).join(nl)+nl+'            }'+nl;
t=t.slice(0,k)+local+t.slice(k);
const e='if (n % 12 == 0) yield return null;'+nl+'                }'+nl;if(t.split(e).length!==2)throw 'end '+t.split(e).length;t=t.replace(e,()=>e+'                Write();'+nl);
fs.writeFileSync(f,t);
