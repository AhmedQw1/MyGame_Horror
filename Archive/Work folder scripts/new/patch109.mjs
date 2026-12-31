import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Furnish.Show.cs',[
['foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, 0f), (1.4f, -0.25f) }) Reel(','foreach (var (h, o) in new[] { (0.412f, -0.2f), (0.412f, 0.2f), (0.975f, 0f), (1.538f, -0.22f) }) Reel('],
['foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, -0.2f), (0.95f, 0.22f), (1.4f, 0f) }) Reel(','foreach (var (h, o) in new[] { (0.412f, -0.2f), (0.412f, 0.2f), (0.975f, -0.2f), (0.975f, 0.22f), (1.538f, 0f) }) Reel('],
['foreach (var (h, o, n) in new[] { (0.4f, -0.2f, 5), (0.4f, 0.2f, 3), (0.95f, -0.2f, 2), (0.95f, 0.2f, 6), (1.4f, -0.18f, 4), (1.4f, 0.21f, 1) })','foreach (var (h, o, n) in new[] { (0.381f, -0.2f, 5), (0.381f, 0.2f, 3), (0.662f, 0.2f, 4), (0.944f, -0.2f, 2), (0.944f, 0.2f, 6), (1.225f, -0.21f, 5), (1.507f, -0.18f, 4), (1.507f, 0.21f, 1) })'],
['Hang(2.3f, 25.9f, y + 3f, 1.36f, 9, true, 0.2f);','Hang(1.0f, 26.2f, y + 3f, 0.8f, 11, true, 0.2f); Sconce(-4.848f, y + 2.1f, 27.85f, 90, 5f, 0, Lamp.Kind.Main, true);']]);
ed(E+'Check.cs',[['all.Where(p => p.prop && p.anchor == "Floor" && !p.name.Contains("tree_"))','all.Where(p => p.prop && p.anchor == "Floor" && !p.name.Contains("tree_") || !p.prop && p.box.size.y < 0.06f && (p.name.StartsWith("reel") || p.name.StartsWith("film tin")))']]);
ed(S+'proj/CHANGELOG.md',[['his post is behind him, the crossbar runs through his sleeves, and he points with a gloved hand.','his post and the crossbar are behind his shoulders, and he points with a gloved hand.']]);
