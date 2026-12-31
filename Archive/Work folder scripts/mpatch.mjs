let s=(await import('fs')).readFileSync('proj/Assets/MonsterSuit/Editor/Mats.cs','utf8'); const fs=(await import('fs')).default;
const a=s.indexOf('                if (m.HasProperty("_BlendModePreserveSpecular") && m.GetFloat("_Surface") == 1f'), b=s.indexOf(' if (d) { EditorUtility.SetDirty(m);');
s=s.slice(0,a)+`                if (m.name == "VanGlass" && m.GetFloat("_BlendModePreserveSpecular") != 0f) { var old = new Material(m); var k = m.GetColor("_BaseColor"); var thin = (k.linear * k.a).gamma; thin.a = k.a; m.SetColor("_BaseColor", thin); m.SetFloat("_BlendModePreserveSpecular", 0f); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.DisableKeyword("_ALPHAPREMULTIPLY_ON"); d = true; var auto = new Material(old); auto.SetFloat("_SrcBlend", 1f); Compare(old, m, auto); }`+s.slice(b);
s=s.replace('    public static void Run()',`    static void Compare(params Material[] mats)
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene); RenderSettings.ambientLight = new Color(0.1f, 0.1f, 0.12f); RenderSettings.ambientMode = AmbientMode.Flat;
        var l = new GameObject("l").AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 2f; l.transform.rotation = Quaternion.Euler(20, 15, 0);
        var c = new GameObject("c").AddComponent<Camera>(); c.backgroundColor = new Color(0.2f, 0.2f, 0.2f); c.clearFlags = CameraClearFlags.SolidColor; c.transform.position = new Vector3(0, 0, -2); var rt = new RenderTexture(128, 128, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear); c.targetTexture = rt;
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.transform.localScale = Vector3.one * 6; 
        foreach (var angle in new[] { 0f, 35f, 60f }) foreach (var m in mats) { q.transform.rotation = Quaternion.Euler(angle, 0, 0); q.GetComponent<Renderer>().sharedMaterial = m; c.Render(); RenderTexture.active = rt; var t = new Texture2D(128, 128, TextureFormat.RGBAFloat, false, true); t.ReadPixels(new Rect(0, 0, 128, 128), 0, 0); t.Apply(); var px = t.GetPixels(); var s = Vector3.zero; float top = 0; foreach (var p in px) { s += new Vector3(p.r, p.g, p.b); top = Mathf.Max(top, p.g); } s /= px.Length; Debug.Log("[Mats] angle " + angle + " " + (m == mats[0] ? "before" : m == mats[1] ? "fixed " : "unity's own") + " mean " + s.ToString("F4") + " brightest " + top.ToString("F4")); }
    }
    public static void Run()`);
fs.writeFileSync('proj/Assets/MonsterSuit/Editor/Mats.cs',s);
