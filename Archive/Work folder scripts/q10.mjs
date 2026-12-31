import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const f=R+'Resources/Style.uss';let t=fs.readFileSync(f,'utf8');
// good = lamp gold, headings = lamp gold, red stays for danger, messages and the choice
t=t.replaceAll('#a5cf86','#ffc483');for(const c of ['.section','.jobtitle','.callsmall']){const n=t.split('\n').map(l=>l.startsWith(c+' {')?l.replace('#f0705c','#f3b676'):l).join('\n');if(n===t)throw c;t=n;}
fs.writeFileSync(f,t);
const g=R+'Editor/Interface.cs';let u=fs.readFileSync(g,'utf8');for(const [a,b] of [['new Color(1f, 0.8f, 0.56f), 46','Styles.Lamp, 46'],['back.color = new Color(0.55f, 0.7f, 0.95f)','back.color = Styles.Moon']]){if(u.split(a).length!=2)throw a;u=u.replace(a,b);}fs.writeFileSync(g,u);
