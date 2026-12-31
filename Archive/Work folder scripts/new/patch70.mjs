// the map knows its bounced light again, and nothing can go out without it
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Factory.cs',[
[`Works.Build(); Works.Sights(pieces); Say("doors, items and people");`,`Works.Build(); Works.Sights(pieces); Say("doors, items and people"); if (!Link(scene)) Debug.LogWarning("[MonsterSuit] no bounced light yet, bake it");`],
[`        /// <summary>Only the light again, on the map as it is`,`        /// <summary>Tells the map where its bounced light is. The editor does this by itself only while it bakes. A map that was built again afterwards did not know its light: it was packed with the game, but nobody ever loaded it, and every wall away from a lamp stayed flat dark blue (all of 0.3.0).</summary>
        public static bool Link(UnityEngine.SceneManagement.Scene scene)
        {
            var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"); if (set == null) return false; var d = Object.FindObjectsByType<ProbeVolumePerSceneData>(FindObjectsInactive.Include).FirstOrDefault(); if (d == null) { var g = new GameObject("ProbeVolumePerSceneData"); UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(g, scene); d = g.AddComponent<ProbeVolumePerSceneData>(); }
            var s = new SerializedObject(d); s.FindProperty("serializedBakingSet").objectReferenceValue = set; s.FindProperty("sceneGUID").stringValue = AssetDatabase.AssetPathToGUID(ScenePath); s.ApplyModifiedPropertiesWithoutUndo(); return HasBounce();
        }
        /// <summary>Is the open map linked with bounced light for both power states?</summary>
        public static bool HasBounce() { var d = Object.FindObjectsByType<ProbeVolumePerSceneData>(FindObjectsInactive.Include).FirstOrDefault(); var set = d != null ? d.bakingSet : null; return set != null && new SerializedObject(d).FindProperty("sceneGUID").stringValue == AssetDatabase.AssetPathToGUID(ScenePath) && set.HasBakedData(PowerOff) && set.HasBakedData(PowerOn); }

        /// <summary>Only the light again, on the map as it is`],
[`ProbeReferenceVolume.instance.lightingScenario = PowerOff; EditorUtility.SetDirty(set); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);`,`ProbeReferenceVolume.instance.lightingScenario = PowerOff; EditorUtility.SetDirty(set); if (!Link(scene)) Debug.LogError("[MonsterSuit] the map has no bounced light"); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);`],
[`pv.transform.position = new Vector3(2, 3f, 14); pv.size = new Vector3(50, 13f, 72);`,`pv.transform.position = new Vector3(2, 2.25f, 14); pv.size = new Vector3(50, 14.5f, 72);`]]);
ed('Editor/Interface.cs',[[`{ Debug.LogError("[MonsterSuit] scene is missing: " + s); return; }`,`{ Debug.LogError("[MonsterSuit] scene is missing: " + s); return; }
            EditorSceneManager.OpenScene(Factory.ScenePath); if (!Factory.HasBounce()) { Debug.LogError("[MonsterSuit] error: the map does not know its bounced light. No game was made."); return; }`]]);
ed('Editor/Check.cs',[[`                Head("is made of a look nobody has described");`,`                Head("has no light"); if (!Factory.HasBounce()) Found("LIGHT", "the map does not know its bounced light, every wall away from a lamp would stay dark");
                Head("is made of a look nobody has described");`]]);
ed('Editor/Art.cs',[[`                r.lightProbeUsage = LightProbeUsage.BlendProbes; r.reflectionProbeUsage`,`                // Under the sky the light comes from the sky. The points of bounced light stand in the building, and those just outside of its walls are dark.
                r.lightProbeUsage = Map.rooms.FirstOrDefault(q => q.index == b.room) is { open: false } ? LightProbeUsage.BlendProbes : LightProbeUsage.Off; r.reflectionProbeUsage`]]);
ed('Scripts/Sight.cs',[[`if (m != want) t.r.renderingLayerMask = want; } }`,`if (m != want) t.r.renderingLayerMask = want; } var probes = (t.where & 1) != 0 ? UnityEngine.Rendering.LightProbeUsage.Off : UnityEngine.Rendering.LightProbeUsage.BlendProbes; if (t.r.lightProbeUsage != probes) t.r.lightProbeUsage = probes; }`]]);
ed('Scripts/AutoTest.cs',[[`"open lan cap " + want + "; wait players "`,`"open lan cap " + want + (Arg("-mslevel") != null ? " level " + Arg("-mslevel") : "") + "; wait players "`]]);
ed('Scripts/AutoTest.Scout.cs',[[`            if (Arg("-msbounce") is { } bounce)`,`            { var v = ProbeReferenceVolume.instance; Log("BOUNCE " + (v.DataHasBeenLoaded() ? "loaded, " : "MISSING, ") + v.lightingScenario); }
            if (Arg("-msbounce") is { } bounce)`]]);
