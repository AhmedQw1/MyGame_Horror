import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8').replaceAll('\r\n','\n');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('Shaders/Style.shader','c *= pow(max(l, 1e-5) / _Tone.z, _Tone.x - 1); l = Lum(c); }','c *= pow(max(Lum(c), 1e-5) / 0.02, _Tone.x - 1); l = Lum(c); }');
rep('Scripts/ArtStyle.cs','        public Color hanging',`        /// <summary>A surface in the color of this style. Name of the material, color, how much, how bright against before.</summary>
        [System.Serializable] public struct Dye { public string surface; public Color color; public float amount, light; }
        public Dye[] dyes = new Dye[0];
        public Color hanging`);
rep('Scripts/LookBook.cs','if (m == null || !seen.Add(m)) continue;',`if (m == null || !seen.Add(m)) continue; foreach (var d in s.dyes) if (d.surface == m.name && m.HasColor("_BaseColor")) { Color b = m.GetColor("_BaseColor").linear, c = d.color.linear; float lb = b.r * 0.21f + b.g * 0.72f + b.b * 0.07f, lc = Mathf.Max(0.001f, c.r * 0.21f + c.g * 0.72f + c.b * 0.07f), k = lb / lc * d.light; var to = new Color(Mathf.Min(1, c.r * k), Mathf.Min(1, c.g * k), Mathf.Min(1, c.b * k), b.a); m.SetColor("_BaseColor", Color.Lerp(b, to, d.amount * intensity).gamma); }`);
const dyes=(a)=>a.map(([n,c,am,l])=>`D("${n}", "${c}", ${am}f, ${l}f)`).join(', ');
const p0=[['wall brick','B0485A',.8,1.5],['wall green brick','2F8F86',.85,1.5],['girder','3FA08F',.8,1.7],['yellow','F2B632',.7,1.5],['band green','2F8F86',.8,1.5],['door green','2F8F86',.7,1.5],['door red','C2455A',.7,1.5],['door wood','D8A05A',.6,1.3],['bench','D98E54',.6,1.3],['wood','D9A066',.6,1.2],['floor hall','CDB491',.6,1.15],['floor wood','D49A62',.6,1.2],['wall peeling','8FB88C',.6,1.2],['wall sheet','4A8C96',.7,1.4],['wall corrugated','6FA79C',.6,1.1],['locker','5A9A96',.7,1.2],['cloth red','D2384E',.7,1.6],['wall red','A83C50',.8,1.4],['wall yellow','E0B048',.6,1.2]];
const p1=[['wall brick','A8406E',.9,1.5],['wall green brick','3E6FA8',.9,1.6],['girder','36B0A0',.9,1.8],['yellow','FFC83A',.8,1.6],['band green','3E6FA8',.85,1.6],['door green','36B0A0',.8,1.6],['door red','F0586A',.8,1.7],['bench','F0905A',.7,1.4],['wood','F0A868',.7,1.3],['floor hall','B9A6C8',.7,1.2],['floor wood','E89468',.7,1.2],['wall peeling','7FC8B4',.7,1.3],['wall sheet','5A78C0',.8,1.5],['wall corrugated','6FA0D0',.7,1.2],['locker','F08A5A',.7,1.2],['cloth red','F03E5E',.8,1.8],['wall red','B03C70',.8,1.5],['wall yellow','FFC850',.7,1.3]];
const p2=[['wall brick','8E2A32',.7,1.1],['wall green brick','1F5560',.7,1.1],['girder','245A66',.7,1.2],['yellow','D89A30',.6,1.2],['cloth red','B0182A',.8,1.6],['wall peeling','3E7C7A',.5,1],['wall sheet','2C5468',.6,1.1],['door red','A02030',.7,1.3],['door green','1F5C62',.7,1.3]];
rep('Editor/Styles.cs','        static T Part<T>','        static ArtStyle.Dye D(string surface, string color, float amount, float light) => new ArtStyle.Dye { surface = surface, color = C(color), amount = amount, light = light };\n        static T Part<T>');
rep('Editor/Styles.cs','            AssetDatabase.SaveAssets(); return sheets;',`            sheets[0].dyes = new[] { ${dyes(p0)} };
            sheets[1].dyes = new[] { ${dyes(p1)} };
            sheets[2].dyes = new[] { ${dyes(p2)} };
            foreach (var s in sheets) EditorUtility.SetDirty(s); AssetDatabase.SaveAssets(); return sheets;`);
rep('Editor/Styles.cs','s.weave.Override(0.34f); s.weaveCount.Override(180);','s.weave.Override(0.26f); s.weaveCount.Override(150);');
rep('Editor/Styles.cs','s.contrast.Override(1.06f); s.colorful.Override(1.16f);','s.contrast.Override(1.08f); s.colorful.Override(1.22f);');
rep('Editor/Styles.cs','s.darkAmount.Override(0.42f); s.bright','s.darkAmount.Override(0.32f); s.bright');
rep('Editor/Styles.cs','C("FFD07A"), C("B8F0E6"), C("FF4F5E"), C("A9A4FF"), 0.35f, 0.35f, 2.4f','C("FFDDB4"), C("C8F0EA"), C("FF4F5E"), C("B0ACFF"), 0.25f, 0.35f, 3.5f');
rep('Editor/Styles.cs','s.steps.Override(0.7f); s.stepsPerStop.Override(0.8f);','s.steps.Override(0.5f); s.stepsPerStop.Override(0.75f);');
rep('Editor/Styles.cs','s.dots.Override(0.22f); s.dotSize.Override(6);','s.dots.Override(0.12f); s.dotSize.Override(5);');
rep('Editor/Styles.cs','s.dark.Override(C("4B2F6E")); s.darkAmount.Override(0.5f); s.bright.Override(C("FFD36B")); s.brightAmount.Override(0.2f); s.contrast.Override(1.04f); s.colorful.Override(1.35f);','s.dark.Override(C("5A4690")); s.darkAmount.Override(0.36f); s.bright.Override(C("FFDCC0")); s.brightAmount.Override(0.12f); s.contrast.Override(1f); s.colorful.Override(1.18f);');
rep('Editor/Styles.cs','s.contrast.Override(1.2f); s.colorful.Override(1.2f);','s.contrast.Override(1.12f); s.colorful.Override(1.2f);');
rep('Editor/Styles.cs','f.volumetricFogDensity.Override(0.06f)','f.volumetricFogDensity.Override(0.045f)');
rep('Scripts/AutoTest.Views.cs','light = !lit && !me.Torch.Value','light = !lit && me.Torch.Value');
rep('Scripts/AutoTest.Views.cs','? 1.75f : 2.2f;','? 1.75f : 2.62f;');
// styles only, no light bake
rep('Editor/Styles.cs','        public static void Remake() => Make();','        public static void Remake() { var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(Factory.ScenePath); Setup.Run(); UnityEngine.Object.FindAnyObjectByType<LookBook>().styles = Make(); UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene); }');
