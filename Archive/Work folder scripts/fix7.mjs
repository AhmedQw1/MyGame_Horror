import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const M='proj/Assets/MonsterSuit/Editor/';
rep(M+'Shell.cs',[
["float e0 = i == 0 ? Half : 0, e1 = i + 2 == cuts.Count ? Half : 0, long_ = w + e0 + e1, at = c + (e1 - e0) / 2;",
 "bool Open(float u) => Map.At(P(u, (y0 + y1) / 2, -Half)) == null; float e0 = i == 0 ? (Open(a - 0.4f) ? 0.7f : Half) : 0, e1 = i + 2 == cuts.Count ? (Open(b + 0.4f) ? 0.7f : Half) : 0, long_ = w + e0 + e1, at = c + (e1 - e0) / 2, under = y0 <= low + 0.01f ? 0.4f : 0f;"],
["P(at, (y0 + y1) / 2, -Half * 0.55f), alongX ? new Vector3(long_, y1 - y0, Half * 0.85f) : new Vector3(Half * 0.85f, y1 - y0, long_)","P(at, (y0 - under + y1) / 2, -Half * 0.55f), alongX ? new Vector3(long_, y1 - y0 + under, Half * 0.85f) : new Vector3(Half * 0.85f, y1 - y0 + under, long_)"],
]);
rep(M+'Art.cs',[["            m.SetFloat(\"_Metallic\", look != null","            if (key.StartsWith(\"wall \")) m.SetFloat(\"_Smoothness\", m.GetFloat(\"_Smoothness\") * 0.5f);\n            m.SetFloat(\"_Metallic\", look != null"]]);
