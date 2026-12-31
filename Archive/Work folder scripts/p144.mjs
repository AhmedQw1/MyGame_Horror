import fs from 'fs'; const F='st2/Assets/MonsterSuit/Scripts/Apron.cs'; let s=fs.readFileSync(F,'utf8').replace(/\r\n/g,'\n'); const r=(a,b)=>{if(s.split(a).length!==2)throw (s.split(a).length-1)+'x '+a.slice(0,90);s=s.replace(a,()=>b)};
// heavy leather: more brake, less wind when he runs, and it does not like to bend
r("const float Late = 0.3f;","const float Late = 0.42f;");
r("math.exp(-3.4f * h)","math.exp(-9f * h)");
r("(below - p[n]) * 95f + (aim[n] - p[n]) * math.lerp(60f, 4f, r)","(below - p[n]) * 110f + (aim[n] - p[n]) * math.lerp(80f, 12f, r)");
r("fast = math.lerp(v[n], fast, 0.35f);","fast = math.lerp(v[n], fast, 0.12f);");
r("quick > 3.2f ? fast * (3.2f / quick)","quick > 2f ? fast * (2f / quick)");
r("wind = fresh ? float3.zero : (float3)gone * -Late","wind = fresh ? float3.zero : (float3)gone * (-Late * Mathf.Min(1f, 2.2f * dt / Mathf.Max(1e-5f, gone.magnitude)))");
r("                    // Between two knots the leather is straight, and a knee is not.","                    for (int n = Cols * 2; n < All; n++) { var l = p[n]; l.yz += ((p[n - Cols].yz * 2f - p[n - Cols * 2].yz) - l.yz) * 0.06f; p[n] = l; }\n                    // Between two knots the leather is straight, and a knee is not.");
fs.writeFileSync(F,s);
