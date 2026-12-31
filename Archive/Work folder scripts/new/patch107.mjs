import fs from 'fs';
const E='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Editor/Furnish.Show.cs',[
['P("metal_trash_can", 2.45f, 23.55f, 40, y);','using (Track("film bin")) { Lathe("band green", V(2.4f, y, 23.52f), Vector3.up, Line(0, 0, 0, 0.13f, 0.3f, 0.165f, 0.304f, 0.171f, 0.312f, 0.168f, 0.308f, 0.158f, 0.02f, 0.124f, 0.02f, 0), 28); } Solid("Film bin", V(2.4f, y + 0.155f, 23.52f), V(0.27f, 0.31f, 0.27f));'],
['var o = V(2.45f, y + 0.62f, 23.55f);','var o = V(2.4f, y + 0.27f, 23.52f);'],
['V(Mathf.Cos(a) * (0.1f + k * 0.03f), 0.02f + 0.06f','V(Mathf.Cos(a) * (0.08f + k * 0.025f), 0.02f + 0.06f'],
['Tin(V(4.7f + (tin % 3) * 0.006f, y + h + i * 0.034f, 26.35f + o + (tin++ % 2) * 0.008f), 0.15f, tin);','Tin(V(4.675f + (tin % 3) * 0.005f, y + h + i * 0.034f, 26.35f + o * 0.95f + (tin++ % 2) * 0.006f), 0.14f, tin);'],
['Hang(0.2f, 26.7f, y + 3f,','Hang(2.3f, 25.9f, y + 3f,']]);
