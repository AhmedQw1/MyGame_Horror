import fs from 'fs'; const f='proj/Assets/MonsterSuit/Editor/Mats.cs'; let s=fs.readFileSync(f,'utf8');
s=s.replace('UnityEditor.SceneManagement.EditorSceneManager.NewScene(','ShaderUtil.allowAsyncCompilation = false; UnityEditor.SceneManagement.EditorSceneManager.NewScene(');
s=s.replace('foreach (var angle in new[] { 0f, 35f, 60f })','foreach (var m in mats) { q.GetComponent<Renderer>().sharedMaterial = m; c.Render(); c.Render(); }\n        foreach (var angle in new[] { 0f, 35f, 60f })');
s=s.replace('    public static void Run()',`    public static void Look()
    {
        var now = AssetDatabase.LoadAssetAtPath<Material>("Assets/MonsterSuit/Materials/VanGlass.mat"); var old = new Material(now); var c = new Color(0.5764706f, 0.6509804f, 0.6431373f, 0.1f); old.SetColor("_BaseColor", c); old.SetFloat("_BlendModePreserveSpecular", 1f); old.EnableKeyword("_ALPHAPREMULTIPLY_ON"); old.SetFloat("_SrcBlend", 5f); var auto = new Material(old); auto.SetFloat("_SrcBlend", 1f); Compare(old, now, auto);
    }
    public static void Run()`); fs.writeFileSync(f,s);
