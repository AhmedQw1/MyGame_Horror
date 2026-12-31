import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a;fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('Works.cs','(-5.45f, 0.46f, -16.4f)','(-5.6f, 0.46f, -16.2f)');rep('Furnish.cs',' Head(0, -5.68f, 0.46f, -16.1f, 30);','');
