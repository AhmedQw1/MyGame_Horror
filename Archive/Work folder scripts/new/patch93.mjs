import fs from 'fs';
const E='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Editor/';
let f=E+'Furnish.Show.cs',t=fs.readFileSync(f,'utf8');
const i=t.indexOf('{ using var track_ = Track("reel");'), j=t.indexOf('\n',i);
t=t.slice(0,i)+`{ // Two tin plates with a rim, a hub and five spokes, and the film wound between them.
            using var track_ = Track("reel"); var up = turn * Vector3.forward; foreach (float h in new[] { 0f, 0.026f }) { var o = at + up * h; Lathe("steel", o, up, Line(0, r * 0.86f, 0, r, 0.004f, r, 0.004f, r * 0.86f, 0, r * 0.86f), 30); Lathe("steel", o, up, Line(0, 0.012f, 0, r * 0.3f, 0.004f, r * 0.3f, 0.004f, 0.012f, 0, 0.012f), 20); for (int k = 0; k < 5; k++) { var q = turn * Quaternion.Euler(0, 0, k * 72 + 11); Beam("steel", o + q * Vector3.up * (r * 0.58f) + up * 0.002f, new Vector3(r * 0.17f, r * 0.62f, 0.0036f), q, 0); } }
            Lathe("black", at, up, Line(0.005f, 0.02f, 0.005f, r * 0.78f, 0.025f, r * 0.78f, 0.025f, 0.02f), 26, 0); }`+t.slice(j);
if(i<0)console.log('no reel');
const a='Styles.Lamp, i == 4 ? 12 : 10'; if(t.split(a).length!==2)console.log('no footlight'); t=t.replace(a,'Styles.Lamp, i == 4 ? 7 : 6'); fs.writeFileSync(f,t); console.log('ok');
