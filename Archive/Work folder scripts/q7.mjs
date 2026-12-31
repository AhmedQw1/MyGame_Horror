import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8').replaceAll('\r\n','\n');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('Shaders/Style.shader','c *= pow(max(Lum(c), 1e-5) / 0.02, _Tone.x - 1);','c *= pow(max(Lum(c), 0.02) / 0.02, _Tone.x - 1) /* only from the half dark up, so the night is never crushed to black */;');
rep('Scripts/AutoTest.Views.cs','agent.enabled = true; if (agent.isOnNavMesh) agent.Warp(new Vector3(-4f, 0, 0.2f));','if (!agent.enabled) { h.transform.position = new Vector3(-4f, 0, 0.2f); agent.enabled = true; } if (agent.isOnNavMesh) agent.Warp(new Vector3(-4f, 0, 0.2f));');
rep('Editor/Styles.cs','s.inkWidth.Override(0.009f);','s.inkWidth.Override(0.013f);');
