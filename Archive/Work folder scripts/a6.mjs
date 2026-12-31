import fs from 'fs';const D='proj/Assets/MonsterSuit/Editor/';let p,f;
const open=n=>{f=n;p=fs.readFileSync(n,'utf8')},save=()=>fs.writeFileSync(f,p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
open(D+'Cast.cs');
r('            var from = Art(key); string path = Root + "/Materials/Art/" + key + " " + n + ".mat";','            if (artMats.TryGetValue(key + " " + n, out var made) && made != null) return made;\n            var from = Art(key); string path = Root + "/Materials/Art/" + key + " " + n + ".mat";');
r('            AssetDatabase.CreateAsset(m, path);\n            return m;','            AssetDatabase.CreateAsset(m, path);\n            return artMats[key + " " + n] = m;');save();
open(D+'Art.cs');
r('            if (look != null && look.tex == "") look.tex = null;','            if (look != null && look.tex == "") look.tex = null;\n            // The named color is what the surface looks like from a few meters away, whatever the photo it is made from.\n            if (look != null && color != null) tint = Balance(set, look.tint);');
r('        static void Key(Material m','        static readonly Dictionary<string, Color> averages = new Dictionary<string, Color>();\n        static Color Balance(string set, Color want)\n        {\n            if (!averages.TryGetValue(set, out var mean))\n            {\n                var t = new Texture2D(2, 2);\n                t.LoadImage(File.ReadAllBytes(ArtRoot + set + "_color.jpg"));\n                var px = t.GetPixels32(); mean = Color.black; int n = 0;\n                for (int i = 0; i < px.Length; i += 37) { mean += ((Color)px[i]).linear; n++; }\n                mean /= n; averages[set] = mean;\n                Object.DestroyImmediate(t);\n            }\n            var w = want.linear;\n            float F(float a, float b) => Mathf.Clamp(a / Mathf.Max(b, 0.004f), 0f, 6f);\n            var c = new Color(F(w.r, mean.r), F(w.g, mean.g), F(w.b, mean.b)).gamma; c.a = 1f;\n            return c;\n        }\n\n        static void Key(Material m');
r('                                b.n.Add(flat.MultiplyVector(n[j]).normalized);','                                var nn = flat.MultiplyVector(n[j]).normalized;\n                                // Deep folds would look like stripes under one lamp, so the cloth is lit as if it hung flat.\n                                if (mat == "tablecloth" && Mathf.Abs(nn.y) < 0.7f) { var o = to.MultiplyPoint3x4(v[j]) - at; var flatOut = Mathf.Abs(o.z) > 0.95f && Mathf.Abs(o.x) < 5.3f ? new Vector3(0, 0, Mathf.Sign(o.z)) : new Vector3(Mathf.Sign(o.x), 0, 0); nn = Vector3.Lerp(nn, flatOut, 0.78f).normalized; }\n                                b.n.Add(nn);');
r('G("1f6a38", "18803a", 0.35f)','G("1a4a2a", "18803a", 0.1f)');r('G("1c2844", "42609c", 0.7f)','G("141c30", "3a5890", 0.42f)');
// colors are now what you see
for(const [k,v] of Object.entries({"floor marble":"a89c8a","floor parquet":"7a5236","floor planks":"6a4a34","floor worn":"85694e","floor stone":"77726a","floor cobble":"66625a","ceiling":"b0a48c","ceiling beams":"5e4634","wainscot":"5a3622","wainscot pale":"b0a890","paper crimson":"8a2420","paper gold":"96733a","paper green":"4c6a48","paper blue":"3e5a7c","paper plum":"6c4664","paper old":"96886c","paper rose":"a87468","tile wall":"86a09a","brick wall":"6c625a","plaster wall":"948468","carpet":"86202a","carpet blue":"2c4066","carpet green":"2e5236","carpet trim":"b08a38"})){const re=new RegExp('(\\{ "'+k+'", T\\("[^"]+", [\\d.]+f, ")[0-9a-f]{6}');if(!re.test(p))throw k;p=p.replace(re,'$1'+v)}
for(const [k,v] of Object.entries({wood:"7a4c2e",darkwood:"4a2c1c",oldwood:"6a5440",paintwood:"6c8874",chopwood:"b08858",marble:"b4a992",stone:"6e6a64",brick:"7c4a3a",plaster:"a08e74",velvet:"7a1624",coat0:"34323a",coat1:"6a4c30",coat2:"3a5244",tablecloth:"c8bca2",shirt:"d0c6b2",plush:"9a6a3c",book0:"6a2018",book1:"2c4028",book2:"223050",book3:"7c5a2a"})){const re=new RegExp('(\\{ "'+k+'", T\\("[^"]+", [\\d.]+f, ")[0-9a-f]{6}');if(!re.test(p))throw k;p=p.replace(re,'$1'+v)}
save();
open(D+'GrayTestBuilder.cs');
r('            RenderSettings.skybox = null;',`            // Without this every surface mirrors a pale daylight sky and looks gray.
            var night = new Cubemap(16, TextureFormat.RGBAHalf, false);
            foreach (CubemapFace f in System.Enum.GetValues(typeof(CubemapFace)))
                if (f != CubemapFace.Unknown) night.SetPixels(Enumerable.Repeat(f == CubemapFace.PositiveY ? new Color(0.2f, 0.13f, 0.07f) : f == CubemapFace.NegativeY ? new Color(0.03f, 0.02f, 0.015f) : new Color(0.09f, 0.06f, 0.04f), 256).ToArray(), f);
            night.Apply();
            AssetDatabase.DeleteAsset(Root + "/Prefabs/Night.cubemap");
            AssetDatabase.CreateAsset(night, Root + "/Prefabs/Night.cubemap");
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = night;
            RenderSettings.reflectionIntensity = 1f;
            RenderSettings.skybox = null;`);
r('            var net = new GameObject("Network");',`            var data = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            data.dithering = true;
            Picture();

            var net = new GameObject("Network");`);
r('        /// <summary>Rebuilds the scene and the test game','        /// <summary>The camera look: soft glow around flames, gentle contrast, dark corners, a little grain.</summary>\n        static void Picture()\n        {\n            string path = Root + "/Prefabs/Picture.asset";\n            AssetDatabase.DeleteAsset(path);\n            var p = ScriptableObject.CreateInstance<VolumeProfile>();\n            AssetDatabase.CreateAsset(p, path);\n            T Add<T>() where T : VolumeComponent { var c = p.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); c.SetAllOverridesTo(false); return c; }\n            var tone = Add<Tonemapping>(); tone.mode.Override(TonemappingMode.Neutral);\n            var bloom = Add<Bloom>(); bloom.threshold.Override(1.05f); bloom.intensity.Override(0.55f); bloom.scatter.Override(0.62f); bloom.tint.Override(new Color(1f, 0.86f, 0.7f));\n            var color = Add<ColorAdjustments>(); color.postExposure.Override(0.35f); color.contrast.Override(9f); color.saturation.Override(4f);\n            var edge = Add<Vignette>(); edge.intensity.Override(0.27f); edge.smoothness.Override(0.5f);\n            var grain = Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Thin1); grain.intensity.Override(0.22f); grain.response.Override(0.8f);\n            EditorUtility.SetDirty(p);\n            var v = new GameObject("Picture").AddComponent<Volume>();\n            v.isGlobal = true; v.sharedProfile = p;\n        }\n\n        /// <summary>Rebuilds the scene and the test game');
r('using UnityEngine.Rendering;','using UnityEngine.Rendering;\nusing UnityEngine.Rendering.Universal;');
p=p.replace('new Color(0.16f, 0.13f, 0.12f)','new Color(0.27f, 0.215f, 0.18f)');save();
open('proj/Assets/MonsterSuit/Scripts/GameDirector.cs');r('new Color(0.16f, 0.13f, 0.12f)','new Color(0.27f, 0.215f, 0.18f)');save();
open(D+'Palace.cs');r('l.intensity *= 1.45f;','l.intensity *= 2.1f;');save();
open(D+'PalaceArt.cs');r('float scale = grand ? 3.2f','float scale = grand ? 4.6f');save();
