import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
rep('proj/Assets/MonsterSuit/Editor/Strip.cs',[[
`            for (int i = data.Count - 1; i >= 0; i--) { var set = data[i].shaderKeywordSet; if (off.Any(k => set.IsEnabled(k)) || on.Any(k => !set.IsEnabled(k))) data.RemoveAt(i); }`,
`            // Never take the last version away: some passes only exist with or without a feature.
            void Drop(LocalKeyword k, bool with) { int n0 = data.Count(d => d.shaderKeywordSet.IsEnabled(k) == with); if (n0 == 0) return; if (n0 == data.Count) { Debug.Log("[Shaders] kept " + shader.name + " | " + pass.passName + " | " + pass.shaderType + " although " + k.name + (with ? " is on" : " is off")); return; } for (int i = data.Count - 1; i >= 0; i--) if (data[i].shaderKeywordSet.IsEnabled(k) == with) data.RemoveAt(i); }
            foreach (var k in off) Drop(k, true); foreach (var k in on) Drop(k, false);`]]);
for (const P of ['draft/','proj/Assets/MonsterSuit/Scripts/']) rep(P+'BoardView.cs',[['var p = Instantiate(Resources.Load<PanelSettings>("Panel")); ','var p = ScriptableObject.CreateInstance<PanelSettings>(); p.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Theme"); ']]);
