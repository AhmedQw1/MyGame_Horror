import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const M='proj/Assets/MonsterSuit/Editor/';
rep(M+'Setup.cs',[
["var list = s.FindProperty(\"m_RenderingLayers\");\n            for (int i = 1; i < list.arraySize && i <= Map.rooms.Length; i++)","var list = s.FindProperty(\"m_RenderingLayers\"); if (list.arraySize < Map.rooms.Length + 1) list.arraySize = Map.rooms.Length + 1;\n            for (int i = 1; i < list.arraySize && i <= Map.rooms.Length; i++)"],
["color.postExposure.Override(0.7f); color.contrast.Override(14f);","color.postExposure.Override(1.5f); color.contrast.Override(8f);"],
["            var edge = Add<Vignette>();","            var lift = Add<LiftGammaGain>(); lift.gamma.Override(new Vector4(1f, 1f, 1f, 0.1f));\n            var edge = Add<Vignette>();"],
]);
rep(M+'Shell.cs',[
["Vector3.up * (v1 - v0), mid, 2); }\n                    if (s.band > 0) {","Vector3.up * (v1 - v0), mid, 0); }\n                    if (s.band > 0) {"],
["                    var box = P(c, (y0 + y1) / 2, -Half / 2);","                    // Invisible blocks inside the wall and on top of it. They keep moonlight out, the thin faces alone let a line through.\n                    float e0 = i == 0 ? Half : 0, e1 = i + 2 == cuts.Count ? Half : 0, long_ = w + e0 + e1, at = c + (e1 - e0) / 2;\n                    Beam(\"black\", P(at, (y0 + y1) / 2, -Half * 0.55f), alongX ? new Vector3(long_, y1 - y0, Half * 0.85f) : new Vector3(Half * 0.85f, y1 - y0, long_), null, 3, mid);\n                    if (y1 >= top - 0.01f && r.name != \"Yard\") Beam(\"black\", P(at, top + 0.2f, 0.1f), alongX ? new Vector3(long_, 0.36f, 0.5f) : new Vector3(0.5f, 0.36f, long_), null, 3, mid);\n                    var box = P(c, (y0 + y1) / 2, -Half / 2);"],
["l.bounceIntensity = 1.4f;","l.bounceIntensity = 2f;"],
]);
