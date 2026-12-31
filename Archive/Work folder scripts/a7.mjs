import fs from 'fs';const D='proj/Assets/MonsterSuit/Editor/';let p=fs.readFileSync(D+'ArtImport.cs','utf8');
const r=(x,y)=>{if(!p.includes(x))throw 'miss '+x;p=p.replace(x,()=>y)};
r('        void OnPreprocessModel()',`        public override uint GetVersion() => 3;

        /// <summary>Fabrics and papers that get their color from the room. The color of the photo would only fight it.</summary>
        static readonly string[] Dyed = { "quatrefoil_jacquard_fabric", "floral_jacquard", "dirty_carpet", "velour_velvet", "faux_fur_geometric", "rough_linen", "fabric_leather_02", "wood_cabinet_worn_long", "decrepit_wallpaper", "painted_plaster_wall", "poly_wool_herringbone" };
        public static bool IsDyed(string path) => System.Array.Exists(Dyed, d => path.EndsWith("/" + d + "_color.jpg") || path.EndsWith("/" + d));

        void OnPreprocessModel()`);
r('            if (!Mine || !System','            if (Mine && IsDyed(assetPath))\n            {\n                var d = t.GetPixels32();\n                for (int i = 0; i < d.Length; i++) { byte g = (byte)(d[i].r * 0.35f + d[i].g * 0.5f + d[i].b * 0.15f); d[i] = Color32.Lerp(d[i], new Color32(g, g, g, d[i].a), 0.88f); }\n                t.SetPixels32(d);\n                t.Apply(true);\n                return;\n            }\n            if (!Mine || !System');
fs.writeFileSync(D+'ArtImport.cs',p);
p=fs.readFileSync(D+'Art.cs','utf8');
r('mean += ((Color)px[i]).linear; n++;','Color c0 = px[i]; if (ArtImport.IsDyed(set)) { float g = c0.r * 0.35f + c0.g * 0.5f + c0.b * 0.15f; c0 = Color.Lerp(c0, new Color(g, g, g), 0.88f); } mean += c0.linear; n++;');
for(const [k,v] of Object.entries({"paper crimson":"6e2c28","paper gold":"8c7446","paper green":"4a5e48","paper blue":"44566c","paper plum":"5e465a","carpet":"6c2428","carpet blue":"34445c","carpet green":"344e3a","floor marble":"968c7e","tile wall":"7e9490","wainscot pale":"9c947e","paintwood":"64786a","velvet":"6c1a24","floor parquet":"70503a"})){const re=new RegExp('(\\{ "'+k+'", T\\("[^"]+", [\\d.]+f, ")[0-9a-f]{6}');if(!re.test(p))throw k;p=p.replace(re,'$1'+v)}
fs.writeFileSync(D+'Art.cs',p);
p=fs.readFileSync(D+'GrayTestBuilder.cs','utf8');r('color.saturation.Override(4f)','color.saturation.Override(-6f)');fs.writeFileSync(D+'GrayTestBuilder.cs',p);
