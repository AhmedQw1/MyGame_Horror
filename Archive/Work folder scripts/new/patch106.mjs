import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Scripts/Woods.cs',[['            along = float.NaN;\n        }\n',`            along = float.NaN;
            // Plants are drawn without an object of their own, so the loader of pictures never learns that someone looks at them and keeps the coarse ones. Ask for the sharp ones by name.
            foreach (var k in kinds) foreach (var m in k.skins) if (m != null) foreach (int id in m.GetTexturePropertyNameIDs()) if (m.GetTexture(id) is Texture2D t && t.streamingMipmaps) t.requestedMipmapLevel = 0;
        }
`]]);
ed(E+'Editor/Factory.cs',[['        public static bool HasBounce()',`        /// <summary>Tells every mesh made by code how large its picture lies on it. Without that the loader takes one meter for every picture and leaves walls, floors and signs a step too coarse.</summary>
        public static void Sharp()
        {
            int all = 0, changed = 0; var by = new List<float>(); void One(Mesh m, bool asset) { if (m == null || !m.isReadable || m.uv.Length == 0) return; all++; float old = m.GetUVDistributionMetric(0); m.RecalculateUVDistributionMetrics(); float now = m.GetUVDistributionMetric(0); by.Add(now); if (Mathf.Abs(now - old) <= 0.01f * Mathf.Abs(old)) return; changed++; if (asset) EditorUtility.SetDirty(m); }
            foreach (var path in AssetDatabase.FindAssets("t:Mesh", new[] { Art.Root + "/Prefabs", Art.Root + "/Resources" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().Where(p => p.EndsWith(".asset"))) foreach (var m in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>()) One(m, true);
            int loose = 0; foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include)) if (f.sharedMesh != null && !AssetDatabase.Contains(f.sharedMesh)) { loose++; One(f.sharedMesh, false); }
            AssetDatabase.SaveAssets(); by.Sort(); Debug.Log("[MonsterSuit] sharp pictures: " + all + " meshes, " + changed + " told anew, " + loose + " only in the scene" + (by.Count > 0 ? ", size of a picture low " + by[by.Count / 10].ToString("0.00") + " middle " + by[by.Count / 2].ToString("0.00") + " high " + by[by.Count * 9 / 10].ToString("0.00") : ""));
        }
        public static bool HasBounce()`]]);
ed(E+'Editor/Interface.cs',[['No game was made."); return; }\n','No game was made."); return; }\n            Factory.Sharp();\n']]);
