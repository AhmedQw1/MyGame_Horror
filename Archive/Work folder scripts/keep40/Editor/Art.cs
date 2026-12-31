using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>Models and materials by name, and one joined mesh per room and material so the factory draws fast.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Art
    {
        public const string Root = "Assets/MonsterSuit", ArtRoot = Root + "/Art/";
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static readonly Dictionary<string, Color> averages = new Dictionary<string, Color>();
        public static Transform level;

        /// <summary>How big the pieces are that get joined. Outside they are bigger, because you see farther.</summary>
        public static float cell = 13f;

        class Look { public string tex; public Color tint = Color.white; public float size = 1f, smooth = 1f, metal, bump = 1f, alpha = 1f; public Color? glow; public bool raw, both; }
        static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
        /// <summary>A photographed surface. With a color it is dyed to look like that color, without one it stays as photographed.</summary>
        static Look T(string tex, float size, string tint = null, float smooth = 1f, float bump = 1f) => new Look { tex = tex, size = size, tint = tint == null ? Color.white : Hex(tint), raw = tint == null, smooth = smooth, bump = bump };
        static Look C(string color, float smooth = 0.15f, float metal = 0f) => new Look { tint = Hex(color), smooth = smooth, metal = metal };
        static Look G(string color, string glow, float power) => new Look { tint = Hex(color), smooth = 0.2f, glow = Hex(glow) * power };

        static readonly Dictionary<string, Look> looks = new Dictionary<string, Look>
        {
            // Floors
            { "floor hall", T("hangar_concrete_floor", 4f, "6a655c") }, { "floor painted", T("hangar_concrete_floor", 3f, "48554f") }, { "floor lino", T("old_linoleum_flooring_01", 2.6f, "7c705a") }, { "floor tiles", T("worn_tile_floor", 2f, "8f9088") }, { "floor wash", T("dirty_tiles", 2f, "8c948e") },
            { "floor worn", T("concrete_floor_worn_001", 3.4f, "5c5850") }, { "floor wood", T("wood_floor_worn", 2.4f, "6a4e36") }, { "floor grid", T("metal_grate_rusty", 1.2f) }, { "floor dock", T("asphalt_04", 3.4f, "3d3c3b") }, { "floor plate", T("metal_plate", 1.6f, "54534f") },
            // Walls
            { "wall brick", T("factory_brick", 3f, "6d4234") }, { "wall painted brick", T("painted_brick", 2.6f, "8d8a78") }, { "wall old brick", T("worn_brick_wall", 3f, "5f4438") }, { "wall factory", T("factory_wall", 3.4f, "7e7a6c") }, { "wall concrete", T("concrete_wall_008", 3.4f, "6e6b64") },
            { "wall slab", T("concrete_slab_wall", 3.6f, "5f5e5a") }, { "wall peeling", T("peeling_painted_wall", 3f, "6f8276") }, { "wall plaster", T("damaged_plaster", 3.2f, "9a9080") }, { "wall tile", T("long_white_tiles", 1.8f, "a4aba2") }, { "wall square", T("square_tiled_wall", 1.6f, "7f968e") },
            { "wall sheet", T("box_profile_metal_sheet", 3f, "4d5a58") }, { "wall corrugated", T("corrugated_iron_02", 2.6f) }, { "wall ply", T("plywood", 2.4f, "8a6c48") }, { "band green", T("green_metal_rust", 2.4f, "34483e", 0.8f) }, { "band blue", T("blue_metal_plate", 2.4f, "2c4250", 0.8f) }, { "band red", T("rusty_painted_metal", 2.4f, "5a2a22", 0.8f) },
            { "ceiling", T("ceiling_interior", 3f, "7e786c", 0.6f, 0.3f) }, { "ceiling concrete", T("rebar_reinforced_concrete", 3.6f, "55524d") }, { "ceiling sheet", T("box_profile_metal_sheet", 3f, "3a3f3f") },
            { "wall green brick", T("painted_brick", 2.6f, "3d5348") }, { "wall wood", T("wood_peeling_paint_weathered", 2.2f, "5a4a38") }, { "wall red", T("painted_brick", 2.6f, "582a26") }, { "wall yellow", T("concrete_wall_008", 3.4f, "86703a") },
            // Parts
            { "iron", T("rusty_metal_04", 1.5f, "3b3330", 0.9f) }, { "vat", T("rusty_metal_04", 1.6f, "4a5450", 0.8f) }, { "rust", T("rusty_metal_02", 1.5f, "5c3826") }, { "steel", T("metal_plate", 1.2f, "6d6e6c", 0.9f) }, { "girder", T("green_metal_rust", 1.6f, "3c5248", 0.8f) }, { "yellow", T("rusty_painted_metal", 1.6f, "9a7420", 0.8f) }, { "redpaint", T("rusty_painted_metal", 1.6f, "7a231c", 0.8f) },
            { "pipe", T("green_metal_rust", 1.5f, "5d625c", 0.8f) }, { "shutter", T("painted_metal_shutter", 2.4f, "5a665e") }, { "wood", T("wood_peeling_paint_weathered", 1.6f, "6a5238") }, { "bench", T("wood_floor_worn", 1.6f, "7a5a3c") }, { "ply", T("plywood", 1.8f, "9a7a50") }, { "tile", T("long_white_tiles", 1.8f, "a4aba2") },
            { "rubber", T("rubber_tiles", 0.8f, "1d1d1e") }, { "strip", T("rubber_tiles", 1.1f, "2c2620", 0.8f) }, { "leather", T("fabric_leather_02", 0.7f, "3e2618") }, { "hessian", T("hessian_230", 0.8f, "8a7450") }, { "hessian dark", T("hessian_380", 0.8f, "54452f") },
            { "cloth red", T("velour_velvet", 0.8f, "5e1820") }, { "cloth blue", T("denim_fabric_03", 0.6f, "2f4258") }, { "cloth green", T("ribbed_corduroy", 0.6f, "3a4a32") }, { "cloth white", T("rough_linen", 0.7f, "b3a88f") }, { "cloth black", T("velour_velvet", 0.8f, "17161a") }, { "merry", T("curly_teddy_natural", 0.9f, "b07a26") }, { "felt pink", T("curly_teddy_natural", 0.9f, "b0706e") }, { "felt yellow", T("curly_teddy_natural", 0.9f, "c49a26") }, { "felt blue", T("curly_teddy_natural", 0.9f, "3f6c86") }, { "felt green", T("curly_teddy_natural", 0.9f, "4c7446") }, { "felt white", T("curly_teddy_natural", 0.9f, "b9b2a4") }, { "merry light", T("curly_teddy_natural", 0.9f, "c9b48a") }, { "cloth gray", T("poly_wool_herringbone", 0.5f, "4e4b48") },
            { "fur brown", T("curly_teddy_natural", 0.35f, "5a3c28") }, { "fur gray", T("curly_teddy_natural", 0.35f, "6e675c") }, { "fur black", T("curly_teddy_natural", 0.35f, "2e2a28") },
            // These came without a picture of their own, because they are glass.
            { "wall_clock_1", new Look { tint = Hex("c4d0d0"), smooth = 0.8f, alpha = 0.07f } }, { "hanging_picture_frame_03_2", new Look { tint = Hex("c4d0d0"), smooth = 0.8f, alpha = 0.07f } }, { "hanging_industrial_lamp_1", new Look { tint = Hex("c4d0d0"), smooth = 0.8f, alpha = 0.22f } }, 
            { "PersonTag", T("denim_fabric_03", 0.3f, "a8761e", 0.6f) }, { "PersonTag blue", T("denim_fabric_03", 0.3f, "2c6f8c", 0.6f) }, { "PersonTag green", T("denim_fabric_03", 0.3f, "4d7a2c", 0.6f) }, { "PersonTag red", T("denim_fabric_03", 0.3f, "8f2f28", 0.6f) },
            { "HushApron", T("fabric_leather_02", 0.6f, "2e1c12") }, { "HushTape", C("a08838", 0.2f) }, { "HushMouth", C("1a0305", 0.24f) }, { "HushThread", C("1a1210", 0.2f) }, { "torch body", C("1b1c1e", 0.42f) }, { "torch glass", G("fff4dc", "ffe0b0", 5f) },
            { "black", T("rusty_painted_metal", 1.1f, "131316", 0.8f) }, { "paper", T("damaged_plaster", 0.7f, "b8a980", 0.3f, 0.25f) }, { "chrome", T("metal_plate", 0.9f, "8a8c8e") }, { "brass", T("rusty_metal_04", 1.1f, "8a6428") }, { "mirror", C("c4cbc8", 0.94f, 1f) }, { "bone", T("damaged_plaster", 0.8f, "b9ab8c", 0.8f, 0.4f) }, { "claw red", C("7c1412", 0.35f) }, { "cable", T("rubber_tiles", 0.5f, "121213", 0.7f) }, { "foam", T("rough_linen", 0.5f, "a08a52", 0.3f) }, { "whitepaint", T("rusty_painted_metal", 1.3f, "a8a695", 0.7f) },
            { "sign gold", T("wood_peeling_paint_weathered", 1.3f, "b8842a") }, { "sign cream", T("wood_peeling_paint_weathered", 2.2f, "c9bd98") }, { "sign blue", T("wood_peeling_paint_weathered", 1.3f, "3a6c8c") }, { "sign green", T("wood_peeling_paint_weathered", 1.3f, "4f7a3c") }, { "lit pane", G("c8a060", "ffb36b", 1.3f) }, { "dye red", C("3e0607", 0.93f) }, { "dye blue", C("071a42", 0.93f) }, { "dye yellow", C("4e3404", 0.93f) }, { "dye green", C("06240f", 0.93f) }, { "water", C("0a0d0c", 0.96f) }, { "river", new Look { tex = "river_water", size = 5f, tint = Hex("0b1113"), smooth = 0.82f, bump = 1f } },
            { "glass", new Look { tint = Hex("9fb4b4"), smooth = 0.92f, alpha = 0.12f, both = true } }, { "glass dirty", new Look { tex = "damaged_plaster", size = 3f, tint = Hex("5d6a66"), smooth = 0.7f, alpha = 0.42f, both = true } },
            { "hazard red", T("rusty_painted_metal", 1.3f, "9a1d12", 0.8f) },
            // Outside and the car.
            { "pole", T("wood_peeling_paint_weathered", 1.4f, "3a3026", 0.4f) }, { "board", T("wood_floor_worn", 1.6f, "5a4a38", 0.5f) }, { "insulator", C("5a3a26", 0.5f) }, { "reflector", G("e8c89a", "ff9a40", 0.35f) }, { "rail", T("metal_plate", 1.3f, "6a6c6a", 0.6f) }, { "roof felt", T("rubber_tiles", 1.6f, "1c1d1e", 0.3f) }, { "night glass", new Look { tex = "damaged_plaster", size = 2.6f, tint = Hex("141a1c"), smooth = 1.1f, bump = 0.2f } }, { "sign back", T("plywood", 1.8f, "1d1916", 0.6f) },
            { "VanGlass", new Look { tint = Hex("93a6a4"), smooth = 0.6f, alpha = 0.10f, both = true } }, { "VanHead", G("d8d2c0", "fff0cc", 3f) }, { "VanTail", G("4a0806", "ff1c10", 0.8f) }, { "panel", T("metal_plate", 1.4f, "5c665e", 0.5f) }, { "rope", T("hessian_230", 0.2f, "6f5534", 0.3f) }, { "coal", T("rebar_reinforced_concrete", 0.6f, "111113", 1.2f) }, { "soot", C("0d0a08", 0.05f) }, { "sky", G("05070c", "24405e", 0.5f) }, { "lamp on", G("fff2d8", "ffd9a0", 9f) }, { "lamp cold", G("eef6ff", "cfe6ff", 8f) }, { "lamp red", G("5a0c08", "ff2a14", 6f) }, { "ember", G("3a1206", "ff5a14", 1.6f) }, { "screen", G("081008", "3cff86", 1.6f) },
        };

        public static void Fresh() { mats.Clear(); batches.Clear(); }

        public static Texture2D Tex(string path)
        {
            foreach (var ext in new[] { ".jpg", ".png" })
                if (File.Exists(ArtRoot + path + ext)) return AssetDatabase.LoadAssetAtPath<Texture2D>(ArtRoot + path + ext);
            return null;
        }

        public static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string up = Path.GetDirectoryName(path).Replace('\\', '/'); Folder(up); AssetDatabase.CreateFolder(up, Path.GetFileName(path));
        }

        public static Material Saved(string key, string shader)
        {
            Folder(Root + "/Materials");
            string path = Root + "/Materials/" + key + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path); var s = Shader.Find(shader);
            if (s == null) throw new System.Exception("no shader called " + shader);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, path); } else if (m.shader != s) m.shader = s;
            return m;
        }

        /// <summary>A material by name: one of the looks above, a prop's own pictures, a sign or a character.</summary>
        public static Material Mat(string key)
        {
            int dot = key.IndexOf('.'); if (dot > 0) key = key.Substring(0, dot);
            if (mats.TryGetValue(key, out var m) && m != null) return m;
            m = Saved(key, "Universal Render Pipeline/Lit");
            bool thin = key.EndsWith(" thin"); looks.TryGetValue(thin ? key.Substring(0, key.Length - 5) : key, out var look);
            bool Is(string folder) => File.Exists(ArtRoot + folder + key + "_color.jpg") || File.Exists(ArtRoot + folder + key + "_color.png");
            string set = look != null ? "Surfaces/" + look.tex : Is("Signs/") ? "Signs/" + key : Is("Characters/") ? "Characters/" + key : "Props/" + key;
            bool pic = look == null || look.tex != null;
            Texture2D color = pic ? Tex(set + "_color") : null, normal = pic ? Tex(set + "_normal") : null, mask = pic ? Tex(set + (look != null ? "_arm" : "_mask")) : null;
            var tint = look != null ? look.tint : color != null ? Color.white : Hex("8a8072");
            if (look != null && color != null && !look.raw) tint = Balance(set, look.tint);
            tint = Styles.Dye(key, tint);
            m.SetTexture("_BaseMap", color); m.SetTexture("_BumpMap", normal); m.SetTexture("_MetallicGlossMap", mask); m.SetTexture("_OcclusionMap", mask);
            Key(m, "_NORMALMAP", normal != null); Key(m, "_METALLICSPECGLOSSMAP", mask != null); Key(m, "_OCCLUSIONMAP", mask != null);
            m.SetTextureScale("_BaseMap", look != null && look.tex != null ? Vector2.one / look.size : Vector2.one);
            m.SetFloat("_Smoothness", mask != null ? (look != null ? look.smooth : 1f) : look != null ? Mathf.Min(look.smooth, 0.96f) : set.StartsWith("Characters/") ? 0.22f : 0.15f);
            if (key.StartsWith("wall ")) m.SetFloat("_Smoothness", m.GetFloat("_Smoothness") * 0.5f);
            m.SetFloat("_Metallic", look != null ? look.metal : 0f); m.SetFloat("_BumpScale", look != null ? look.bump : 1f); m.SetFloat("_OcclusionStrength", 1f);
            m.SetFloat("_Smoothness", m.GetFloat("_Smoothness") * Styles.Shine(key, look != null ? look.alpha : 1f));
            if (key == "Chainlink") m.SetTextureScale("_BaseMap", Vector2.one * 2.2f);
            if (key == "VanGauge") { m.SetTexture("_EmissionMap", color); }
            tint.a = look != null ? look.alpha : 1f;
            if (key.StartsWith("Road_")) tint = new Color(0.42f, 0.42f, 0.42f); m.SetColor("_BaseColor", tint);
            Color? glow = look != null ? look.glow : key == "VanGauge" ? new Color(0.9f, 0.75f, 0.5f) * 0.5f : null;
            Key(m, "_EMISSION", glow.HasValue);
            // Without this flag Unity turns the glow off as soon as somebody selects the material in the editor and saves.
            m.globalIlluminationFlags = glow.HasValue ? MaterialGlobalIlluminationFlags.RealtimeDirectEmission : MaterialGlobalIlluminationFlags.None; m.SetColor("_EmissionColor", glow ?? Color.black);
            if (tint.a < 1f) SeeThrough(m, key == "VanGlass");
            bool cut = look == null && !set.StartsWith("Signs/") && File.Exists(ArtRoot + set + "_color.png");
            m.SetFloat("_AlphaClip", cut ? 1f : 0f); m.SetFloat("_Cutoff", 0.4f); Key(m, "_ALPHATEST_ON", cut);
            m.SetFloat("_Cull", thin || cut || look != null && look.both || key == "HushApron" || key == "HushTape" ? 0f : 2f);
            m.enableInstancing = true; EditorUtility.SetDirty(m);
            return mats[key] = m;
        }

        /// <summary>The tint that makes a photographed surface look like the wanted color from a few meters away.</summary>
        static Color Balance(string set, Color want)
        {
            if (!averages.TryGetValue(set, out var mean))
            {
                var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(ArtRoot + set + "_color.jpg"));
                var px = t.GetPixels32(); mean = Color.black; int n = 0;
                for (int i = 0; i < px.Length; i += 37) { mean += ((Color)px[i]).linear; n++; }
                mean /= n; averages[set] = mean; Object.DestroyImmediate(t);
            }
            var w = want.linear;
            float F(float a, float b) => Mathf.Clamp(a / Mathf.Max(b, 0.004f), 0f, 5f);
            var c = new Color(F(w.r, mean.r), F(w.g, mean.g), F(w.b, mean.b)).gamma; c.a = 1f; return c;
        }

        static void Key(Material m, string k, bool on) { if (on) m.EnableKeyword(k); else m.DisableKeyword(k); }

        /// <summary>Blending the way Unity's own material window sets it, so that nothing changes when somebody selects the material. A faint pane keeps its reflections weak too.</summary>
        static void SeeThrough(Material m, bool faint)
        {
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_BlendModePreserveSpecular", faint ? 0f : 1f); Key(m, "_ALPHAPREMULTIPLY_ON", !faint);
            m.SetFloat("_SrcBlend", (float)(faint ? BlendMode.SrcAlpha : BlendMode.One)); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (faint) { var c = m.GetColor("_BaseColor"); var thin = (c.linear * c.a).gamma; thin.a = c.a; m.SetColor("_BaseColor", thin); }
            m.SetFloat("_SrcBlendAlpha", 1f); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
        }

        public static GameObject Asset(string name)
        {
            foreach (var f in new[] { "Props/", "Characters/" })
            {
                var g = AssetDatabase.LoadAssetAtPath<GameObject>(ArtRoot + f + name + ".fbx");
                if (g != null) return g;
            }
            throw new System.Exception("no model called " + name);
        }

        public static Transform Body(string name, Transform parent) { var t = new GameObject(name).transform; t.SetParent(parent, false); return t; }

        public enum At { Floor, Back, Top, Origin }

        /// <summary>Where a model's own zero point has to go. Downloaded models have it in all sorts of places.</summary>
        static Vector3 Center(GameObject asset, At at)
        {
            if (at == At.Origin) return Vector3.zero;
            var b = Box(asset);
            return new Vector3(-b.center.x, at == At.Floor ? -b.min.y : at == At.Top ? -b.max.y : -b.center.y, at == At.Back ? -b.min.z : -b.center.z);
        }

        public static Bounds Box(GameObject asset)
        {
            bool first = true; var b = new Bounds();
            foreach (var f in asset.GetComponentsInChildren<MeshFilter>())
            {
                var m = f.transform.localToWorldMatrix; var s = f.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var p = m.MultiplyPoint3x4(s.center + Vector3.Scale(s.extents, new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2) * 2 - 1)));
                    if (first) { b = new Bounds(p, Vector3.zero); first = false; } else b.Encapsulate(p);
                }
            }
            return b;
        }

        /// <summary>Puts a model under something that moves or can be switched off.</summary>
        public static Transform Model(string name, Transform parent, Vector3 at, float yaw = 0f, float scale = 1f, bool shadows = true, At anchor = At.Floor) => Model(name, parent, at, Quaternion.Euler(0, yaw, 0), scale, shadows, anchor);
        public static Transform Model(string name, Transform parent, Vector3 at, Quaternion turn, float scale, bool shadows = true, At anchor = At.Floor)
        {
            var asset = Asset(name);
            var holder = Body(name, parent); holder.localPosition = at; holder.localRotation = turn; holder.localScale = Vector3.one * scale;
            var g = Object.Instantiate(asset, holder); g.name = name; g.transform.localPosition += Center(asset, anchor);
            foreach (var a in g.GetComponentsInChildren<Animator>()) Object.DestroyImmediate(a);
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = r.sharedMaterials.Select(m => Mat(m != null ? m.name : name)).ToArray();
                if (!shadows) r.shadowCastingMode = ShadowCastingMode.Off;
            }
            return holder;
        }

        // ---------- one mesh per room and material ----------

        class Batch { public List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); public List<Vector4> t = new List<Vector4>(); public List<Vector2> uv = new List<Vector2>(); public List<int> tri = new List<int>(); public int room; public uint layers; }
        static readonly Dictionary<(Material, string, int), Batch> batches = new Dictionary<(Material, string, int), Batch>();

        // ---------- for the check that nothing floats or cuts into something else ----------

        public class Piece { public string name; public List<Vector3> v = new List<Vector3>(); public List<int> tri = new List<int>(); public Bounds box; public bool shell; public Vector3 room; }
        /// <summary>Filled only while the map is being checked.</summary>
        public static List<Piece> pieces; public static bool shellNow; static int deep; static readonly Dictionary<Batch, int> seen = new Dictionary<Batch, int>();
        sealed class Tracker : System.IDisposable
        {
            public string name;
            public void Dispose()
            {
                if (--deep > 0) return; var p = new Piece { name = name, shell = shellNow };
                foreach (var b in batches.Values) { seen.TryGetValue(b, out int from); if (from == b.tri.Count) continue; var map = new Dictionary<int, int>(); for (int i = from; i < b.tri.Count; i++) { int j = b.tri[i]; if (!map.TryGetValue(j, out int k)) { map[j] = k = p.v.Count; p.v.Add(b.v[j]); } p.tri.Add(k); } seen[b] = b.tri.Count; }
                if (p.v.Count == 0) return; p.box = new Bounds(p.v[0], Vector3.zero); foreach (var q in p.v) p.box.Encapsulate(q); pieces.Add(p);
            }
        }
        /// <summary>Everything drawn until this is closed counts as one thing.</summary>
        public static System.IDisposable Track(string name) { if (pieces == null) return null; deep++; return new Tracker { name = name }; }

        /// <summary>While this is set, everything drawn stands in an opening between two rooms: the lamps of both light it.</summary>
        public static (int a, int b)? between;
        /// <summary>The layers of light for something in this room. Under the sky the lamps of the grounds count too.</summary>
        static uint Layers(int room) { var r = room > 0 ? Map.rooms.FirstOrDefault(q => q.index == room) : null; return r == null ? 1u : r.open ? Map.Layer(room) | Map.Outdoors : Map.Layer(room); }
        /// <summary>Shadows: 0 none, 1 normal, 2 from both sides (walls and roofs, so no light leaks in).</summary>
        static Batch In(Material m, Vector3 at, int shadows)
        {
            var r = Map.At(at); string where = (between is { } two ? "between " + two.a + "-" + two.b : r != null ? r.name : "outside") + " " + Mathf.FloorToInt((at.x + 40f) / cell) + (cell > 13f ? " " : "") + Mathf.FloorToInt((at.z + 40f) / cell);
            if (!batches.TryGetValue((m, where, shadows), out var b)) batches[(m, where, shadows)] = b = new Batch { room = between?.a ?? (r != null ? r.index : 0), layers = between is { } q ? Layers(q.a) | Layers(q.b) : Map.Layer(r != null ? r.index : 0) };
            return b;
        }

        /// <summary>Joins a model into the room it stands in. It never moves again.</summary>
        public static Bounds Put(string name, Vector3 at, float yaw = 0f, float scale = 1f, bool shadows = true, At anchor = At.Floor) => Put(name, at, Quaternion.Euler(0, yaw, 0), Vector3.one * scale, shadows, anchor);
        public static Bounds Put(string name, Vector3 at, Quaternion turn, Vector3 scale, bool shadows = true, At anchor = At.Floor, string skin = null)
        { using var track_ = Track(name + "|" + anchor);
            var asset = Asset(name); var place = Matrix4x4.TRS(at, turn, scale) * Matrix4x4.Translate(Center(asset, anchor)); Bounds? box = null;
            foreach (var f in asset.GetComponentsInChildren<MeshFilter>())
            {
                var own = f.GetComponent<MeshRenderer>().sharedMaterials;
                Join(f.sharedMesh, place * f.transform.localToWorldMatrix, s => Mat(skin ?? own[Mathf.Min(s, own.Length - 1)].name), at, shadows ? 1 : 0, ref box);
            }
            return box ?? new Bounds(at, Vector3.zero);
        }

        /// <summary>The highest thing drawn below these points, between two heights. This is how things stand on shelves and tables without floating or sinking in.</summary>
        public static float? Under(IReadOnlyList<Vector2> at, float top, float bottom) => Level(at, bottom, top, true);
        /// <summary>The lowest thing drawn above a point: the ceiling, a beam or a pipe.</summary>
        public static float? Over(float x, float z, float from, float to) => Level(new[] { new Vector2(x, z) }, from, to, false);
        static float? Level(IReadOnlyList<Vector2> at, float low, float high, bool highest)
        {
            Vector2 a0 = at[0], a1 = at[0]; foreach (var p in at) { a0 = Vector2.Min(a0, p); a1 = Vector2.Max(a1, p); } float? best = null;
            foreach (var b in batches.Values) for (int i = 0; i < b.tri.Count; i += 3)
            {
                Vector3 A = b.v[b.tri[i]], B = b.v[b.tri[i + 1]], C = b.v[b.tri[i + 2]];
                if (A.x < a0.x && B.x < a0.x && C.x < a0.x || A.x > a1.x && B.x > a1.x && C.x > a1.x || A.z < a0.y && B.z < a0.y && C.z < a0.y || A.z > a1.y && B.z > a1.y && C.z > a1.y || A.y > high && B.y > high && C.y > high || A.y < low && B.y < low && C.y < low) continue;
                float d = (B.z - C.z) * (A.x - C.x) + (C.x - B.x) * (A.z - C.z); if (Mathf.Abs(d) < 1e-9f) continue;
                foreach (var p in at) { float u = ((B.z - C.z) * (p.x - C.x) + (C.x - B.x) * (p.y - C.z)) / d, w = ((C.z - A.z) * (p.x - C.x) + (A.x - C.x) * (p.y - C.z)) / d; if (u < 0 || w < 0 || u + w > 1) continue; float y = u * A.y + w * B.y + (1 - u - w) * C.y; if (y < low || y > high) continue; if (best == null || (highest ? y > best : y < best)) best = y; }
            }
            return best;
        }
        /// <summary>The height at which a model rests on what is already there, close to the wanted height.</summary>
        public static float Rest(string name, Vector3 at, float yaw, float scale, float down = 0.5f)
        {
            var asset = Asset(name); var m = Matrix4x4.TRS(at, Quaternion.Euler(0, yaw, 0), Vector3.one * scale) * Matrix4x4.Translate(Center(asset, At.Floor)); var feet = new Dictionary<Vector2Int, Vector3>();
            foreach (var f in asset.GetComponentsInChildren<MeshFilter>()) { var w = m * f.transform.localToWorldMatrix; foreach (var v in f.sharedMesh.vertices) { var p = w.MultiplyPoint3x4(v); if (p.y > at.y + 0.2f) continue; var k = new Vector2Int(Mathf.RoundToInt(p.x * 40), Mathf.RoundToInt(p.z * 40)); if (!feet.TryGetValue(k, out var q) || p.y < q.y) feet[k] = p; } }
            var low = feet.Values.Where(p => p.y < at.y + 0.03f).Select(p => new Vector2(p.x, p.z)).ToList(); if (low.Count == 0) return at.y; float best = Under(low, at.y + 0.11f, at.y - down) ?? at.y;
            // A chin or a foot that hangs lower than what is under it would sink in, so the thing goes up by that much.
            var rest = feet.Values.Where(p => p.y >= at.y + 0.03f).ToList(); if (rest.Count == 0) return best; float most = best; foreach (var g in rest.GroupBy(p => Mathf.FloorToInt((p.y - at.y) / 0.02f))) { float h = g.Key * 0.02f; var y = Under(g.Select(p => new Vector2(p.x, p.z)).ToList(), best + h + 0.03f, best + h - 0.01f); if (y != null) most = Mathf.Max(most, y.Value - h); } return Mathf.Min(most, best + 0.05f);
        }

        public static void Join(Mesh mesh, Matrix4x4 to, System.Func<int, Material> mat, Vector3 room, int shadows, ref Bounds? box)
        {
            var flat = to.inverse.transpose; bool flip = to.determinant < 0;
            var v = mesh.vertices; var n = mesh.normals; var t = mesh.tangents; var uv = mesh.uv;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var b = In(mat(s), room, shadows); var map = new Dictionary<int, int>(); var idx = mesh.GetTriangles(s);
                for (int i = 0; i < idx.Length; i += 3)
                    for (int k = 0; k < 3; k++)
                    {
                        int j = idx[i + (flip && k > 0 ? 3 - k : k)];
                        if (!map.TryGetValue(j, out int at2))
                        {
                            map[j] = at2 = b.v.Count; var p = to.MultiplyPoint3x4(v[j]);
                            if (box == null) box = new Bounds(p, Vector3.zero); else { var q = box.Value; q.Encapsulate(p); box = q; }
                            b.v.Add(p); b.n.Add(flat.MultiplyVector(n[j]).normalized);
                            var tan = t.Length > j ? t[j] : new Vector4(1, 0, 0, 1); var d = to.MultiplyVector(tan).normalized;
                            b.t.Add(new Vector4(d.x, d.y, d.z, flip ? -tan.w : tan.w)); b.uv.Add(uv.Length > j ? uv[j] : Vector2.zero);
                        }
                        b.tri.Add(at2);
                    }
            }
        }

        /// <summary>A flat four-sided face. Its picture is measured in meters, so it never stretches. With fit the picture fills the face once.</summary>
        public static void Face(Material m, Vector3 center, Vector3 right, Vector3 up, Vector3 room, int shadows = 1, bool fit = false)
        { using var track_ = Track("face " + m.name);
            var b = In(m, room, shadows); var normal = Vector3.Cross(up, right).normalized; Vector3 r = right.normalized, u = up.normalized; int n = b.v.Count;
            foreach (var (cx, cy) in new[] { (-1, -1), (-1, 1), (1, 1), (1, -1) })
            {
                var p = center + right * 0.5f * cx + up * 0.5f * cy; b.v.Add(p); b.n.Add(normal); b.t.Add(new Vector4(r.x, r.y, r.z, -1));
                b.uv.Add(fit ? new Vector2(cx * 0.5f + 0.5f, cy * 0.5f + 0.5f) : new Vector2(Vector3.Dot(p, r), Vector3.Dot(p, u)));
            }
            b.tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
        }

        /// <summary>A plain beam. Give it a turn and its picture still fits.</summary>
        public static void Beam(string look, Vector3 at, Vector3 size, Quaternion? turn = null, int shadows = 1, Vector3? room = null)
        { using var track_ = Track("beam " + look);
            var m = Mat(look); var q = turn ?? Quaternion.identity; var where = room ?? at; var h = size / 2; float thin = Mathf.Min(size.x, Mathf.Min(size.y, size.z)), cut = shadows == 3 || thin < 0.012f ? 0f : Mathf.Clamp(thin * 0.2f, 0.003f, 0.014f);
            // Nothing real has edges like a knife. Every edge is cut and shaded round, so it catches a thin line of light.
            var b = In(m, where, shadows); var corner = new int[3, 8]; var side = new (Vector3 r, Vector3 u)[6];
            for (int ax = 0; ax < 3; ax++)
                foreach (var s in new[] { -1, 1 })
                {
                    Vector3 n = Vector3.zero, r, u; n[ax] = s;
                    if (ax == 1) { r = Vector3.right; u = Vector3.forward * s; }
                    else if (ax == 0) { r = Vector3.forward * s; u = Vector3.up; }
                    else { r = Vector3.left * s; u = Vector3.up; }
                    var qr = q * r; var qu = q * u; var qn = q * n; side[ax * 2 + (s + 1) / 2] = (qr, qu); int first = b.v.Count;
                    foreach (var (cx, cy) in new[] { (-1, -1), (-1, 1), (1, 1), (1, -1) })
                    {
                        var to = n + r * cx + u * cy; var p = Vector3.Scale(to, h); for (int k = 0; k < 3; k++) if (k != ax) p[k] -= to[k] * cut; p = at + q * p;
                        corner[ax, (to.x > 0 ? 1 : 0) | (to.y > 0 ? 2 : 0) | (to.z > 0 ? 4 : 0)] = b.v.Count; b.v.Add(p); b.n.Add(qn); b.t.Add(new Vector4(qr.x, qr.y, qr.z, -1)); b.uv.Add(new Vector2(Vector3.Dot(p, qr), Vector3.Dot(p, qu)));
                    }
                    b.tri.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                }
            if (cut <= 0f) return;
            // The strips between two sides carry the picture of the first side on, so nothing is stretched.
            int Turned(int ax, int from, int c) { var (r, u) = side[from * 2 + (c >> from & 1)]; int k = corner[ax, c]; b.v.Add(b.v[k]); b.n.Add(b.n[k]); b.t.Add(new Vector4(r.x, r.y, r.z, -1)); b.uv.Add(new Vector2(Vector3.Dot(b.v[k], r), Vector3.Dot(b.v[k], u))); return b.v.Count - 1; }
            void Tri(int i, int j, int k) { var n = b.n[i] + b.n[j] + b.n[k]; bool ok = Vector3.Dot(Vector3.Cross(b.v[j] - b.v[i], b.v[k] - b.v[i]), n) > 0; b.tri.Add(i); b.tri.Add(ok ? j : k); b.tri.Add(ok ? k : j); }
            var next = new int[3, 8]; foreach (var (one, two) in new[] { (0, 1), (0, 2), (1, 2) }) { int along = 3 - one - two; for (int c = 0; c < 8; c++) { if ((c >> along & 1) != 0) continue; int e = c | 1 << along, p = Turned(two, one, c), o = Turned(two, one, e); if (one == 0) { next[two, c] = p; next[two, e] = o; } Tri(corner[one, c], corner[one, e], p); Tri(corner[one, e], o, p); } }
            for (int c = 0; c < 8; c++) Tri(corner[0, c], next[1, c], next[2, c]);
        }

        /// <summary>An I-shaped steel beam between two points.</summary>
        public static void Girder(string look, Vector3 a, Vector3 b, float h = 0.3f, float w = 0.18f, Vector3? up = null)
        { using var track_ = Track("girder");
            var d = b - a; var q = Quaternion.LookRotation(d, up ?? (Mathf.Abs(d.normalized.y) > 0.9f ? Vector3.forward : Vector3.up)); var c = (a + b) / 2; float L = d.magnitude, t = h * 0.08f;
            Beam(look, c + q * new Vector3(0, h / 2 - t / 2, 0), new Vector3(w, t, L), q); Beam(look, c - q * new Vector3(0, h / 2 - t / 2, 0), new Vector3(w, t, L), q); Beam(look, c, new Vector3(t, h - t * 2, L), q);
        }

        /// <summary>A round pipe or cable through a row of points, with soft bends.</summary>
        public static void Tube(string look, IList<Vector3> pts, float radius, int sides = 10, float bend = 0.18f, int shadows = 1, bool rings = false)
        { using var track_ = Track("tube " + look);
            var path = new List<Vector3> { pts[0] };
            for (int i = 1; i < pts.Count - 1; i++)
            {
                Vector3 a = pts[i - 1], p = pts[i], c = pts[i + 1]; float r = Mathf.Min(bend, (p - a).magnitude * 0.45f, (c - p).magnitude * 0.45f);
                Vector3 s = p + (a - p).normalized * r, e = p + (c - p).normalized * r; int n = r < 0.02f ? 1 : 5;
                for (int k = 0; k <= n; k++) { float t = k / (float)n; path.Add(Vector3.Lerp(Vector3.Lerp(s, p, t), Vector3.Lerp(p, e, t), t)); }
            }
            path.Add(pts[pts.Count - 1]);
            var b = In(Mat(look), (pts[0] + pts[pts.Count - 1]) / 2, shadows); int start = b.v.Count; float L = 0; Vector3 side = Vector3.zero;
            for (int i = 0; i < path.Count; i++)
            {
                var d = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized;
                side = side == Vector3.zero ? Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.right : Vector3.up).normalized : (side - d * Vector3.Dot(side, d)).normalized;
                var up = Vector3.Cross(side, d); if (i > 0) L += (path[i] - path[i - 1]).magnitude;
                for (int k = 0; k <= sides; k++) { float a = k * Mathf.PI * 2 / sides; var n = side * Mathf.Cos(a) + up * Mathf.Sin(a); b.v.Add(path[i] + n * radius); b.n.Add(n); b.t.Add(new Vector4(d.x, d.y, d.z, 1)); b.uv.Add(new Vector2(L, k * radius * 6.283f / sides)); }
            }
            foreach (var end in radius > 0.012f && radius < 0.25f ? new[] { 0, path.Count - 1 } : new int[0])
            {
                var d = (end == 0 ? path[0] - path[1] : path[end] - path[end - 1]).normalized; int c = b.v.Count; b.v.Add(path[end]); b.n.Add(d); b.t.Add(new Vector4(side.x, side.y, side.z, 1)); b.uv.Add(Vector2.zero);
                for (int k = 0; k <= sides; k++) { var p = b.v[start + end * (sides + 1) + k]; float a = k * Mathf.PI * 2 / sides; b.v.Add(p); b.n.Add(d); b.t.Add(new Vector4(side.x, side.y, side.z, 1)); b.uv.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius); }
                for (int k = 0; k < sides; k++) b.tri.AddRange(end == 0 ? new[] { c, c + k + 1, c + k + 2 } : new[] { c, c + k + 2, c + k + 1 });
            }
            int w = sides + 1;
            for (int i = 0; i < path.Count - 1; i++) for (int k = 0; k < sides; k++) { int q = start + i * w + k; b.tri.AddRange(new[] { q, q + w, q + 1, q + 1, q + w, q + w + 1 }); }
            if (!rings) return;
            for (int i = 0; i < pts.Count; i++)
            {
                var d = (i > 0 ? pts[i] - pts[i - 1] : pts[1] - pts[0]).normalized; var o = i == 0 ? d * 0.05f : -d * (i < pts.Count - 1 ? Mathf.Min(bend, 0.3f) + 0.03f : 0.05f);
                Tube(look, new[] { pts[i] + o - d * 0.025f, pts[i] + o + d * 0.025f }, radius * 1.45f, sides, 0, shadows);
            }
        }

        /// <summary>A round part, turned around an axis like on a lathe. Each point of the outline is (how far along, radius). Corners sharper than 40 degrees stay sharp.</summary>
        public static void Lathe(string look, Vector3 at, Vector3 axis, IList<Vector2> line, int sides = 24, int shadows = 1, Vector3? room = null)
        { using var track_ = Track("lathe " + look);
            var b = In(Mat(look), room ?? at, shadows); axis = axis.normalized; var side = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized; var up = Vector3.Cross(side, axis); float L = 0, wide = line.Max(p => p.y); int w = sides + 1;
            Vector2 Out(int i) { var d = (line[i + 1] - line[i]).normalized; return new Vector2(-d.y, d.x); }
            for (int i = 0; i < line.Count - 1; i++)
            {
                if ((line[i + 1] - line[i]).sqrMagnitude < 1e-10f) continue; var here = Out(i); var n0 = i > 0 && Vector2.Dot(Out(i - 1), here) > 0.77f ? (Out(i - 1) + here).normalized : here; var n1 = i < line.Count - 2 && Vector2.Dot(Out(i + 1), here) > 0.77f ? (Out(i + 1) + here).normalized : here; int s = b.v.Count; float L1 = L + (line[i + 1] - line[i]).magnitude;
                foreach (var (p, n, l) in new[] { (line[i], n0, L), (line[i + 1], n1, L1) })
                    for (int k = 0; k <= sides; k++) { float a = k * Mathf.PI * 2 / sides; var r = side * Mathf.Cos(a) + up * Mathf.Sin(a); b.v.Add(at + axis * p.x + r * p.y); b.n.Add((axis * n.x + r * n.y).normalized); var t = (axis * here.y - r * here.x).normalized; b.t.Add(new Vector4(t.x, t.y, t.z, 1)); b.uv.Add(new Vector2(l, k * wide * 6.283f / sides)); }
                for (int k = 0; k < sides; k++) { int q = s + k; b.tri.AddRange(new[] { q, q + w, q + 1, q + 1, q + w, q + w + 1 }); } L = L1;
            }
        }

        public static Vector2[] Line(params float[] n) => Enumerable.Range(0, n.Length / 2).Select(i => new Vector2(n[i * 2], n[i * 2 + 1])).ToArray();

        /// <summary>A round flat plate with a round hole that does not have to be in the middle.</summary>
        public static void Holed(string look, Vector3 at, Vector3 front, float radius, Vector3 hole, float holeRadius, int sides = 40)
        { using var track_ = Track("holed");
            var b = In(Mat(look), at, 1); front = front.normalized; var side = Vector3.Cross(front, Vector3.up).normalized; var up = Vector3.Cross(side, front); int s = b.v.Count;
            for (int k = 0; k <= sides; k++) { float a = k * Mathf.PI * 2 / sides; var r = side * Mathf.Cos(a) + up * Mathf.Sin(a); foreach (var p in new[] { at + r * radius, hole + r * holeRadius }) { b.v.Add(p); b.n.Add(front); b.t.Add(new Vector4(side.x, side.y, side.z, 1)); b.uv.Add(new Vector2(Vector3.Dot(p, side), Vector3.Dot(p, up))); } }
            for (int k = 0; k < sides; k++) { int q = s + k * 2; bool turn = Vector3.Dot(Vector3.Cross(b.v[q + 1] - b.v[q], b.v[q + 2] - b.v[q]), front) > 0; b.tri.AddRange(turn ? new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 } : new[] { q, q + 2, q + 1, q + 2, q + 3, q + 1 }); }
        }

        /// <summary>Rivet heads in a ring.</summary>
        public static void Rivets(string look, Vector3 center, Vector3 axis, Vector3 outward, float radius, int count, float size, bool flat)
        { using var track_ = Track("rivets");
            axis = axis.normalized; var side = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized; var up = Vector3.Cross(side, axis);
            for (int k = 0; k < count; k++) { float a = (k + 0.5f) * Mathf.PI * 2 / count; var r = side * Mathf.Cos(a) + up * Mathf.Sin(a); Lathe(look, center + r * radius, flat ? outward : r, Line(0, size, size * 0.55f, size * 0.72f, size * 0.8f, 0), 6, 0, center); }
        }

        /// <summary>A heap of broken pieces, such as coal.</summary>
        public static void Heap(string look, Vector3 at, float radius, float height, int count, float size, int seed)
        { using var track_ = Track("heap");
            var b = In(Mat(look), at, 1); var rnd = new System.Random(seed); float R() => (float)rnd.NextDouble(); float g = 1.618f;
            var ico = new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) };
            var f = new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
            for (int i = 0; i < count; i++)
            {
                float q = Mathf.Sqrt(R()) * 1.1f, a = R() * 6.283f, sz = size * (0.55f + R() * 0.9f) * (q > 0.95f ? 0.7f : 1f); var c = at + new Vector3(Mathf.Cos(a) * q * radius, Mathf.Max(0, height * (1 - q * q)) * (0.8f + 0.25f * R()) + sz * 0.25f, Mathf.Sin(a) * q * radius); var turn = Quaternion.Euler(R() * 360, R() * 360, R() * 360); var pts = ico.Select(p => c + turn * Vector3.Scale(p.normalized, new Vector3(1, 0.7f, 0.85f)) * sz * (0.72f + R() * 0.5f)).ToArray();
                for (int k = 0; k < f.Length; k += 3) { Vector3 x = pts[f[k]], y = pts[f[k + 1]], z = pts[f[k + 2]]; var n = Vector3.Cross(y - x, z - x).normalized; bool ok = Vector3.Dot(n, (x + y + z) / 3 - c) > 0; if (!ok) n = -n; int s = b.v.Count; foreach (var p in ok ? new[] { x, y, z } : new[] { x, z, y }) { b.v.Add(p); b.n.Add(n); b.t.Add(new Vector4(1, 0, 0, 1)); b.uv.Add(new Vector2(p.x, p.z)); } b.tri.AddRange(new[] { s, s + 1, s + 2 }); }
            }
        }

        public static void Corner(Material m, Vector3 a, Vector3 b, Vector3 c, Vector3 n, Vector3 room)
        { using var track_ = Track("corner");
            var q = In(m, room, 1); int s = q.v.Count; var r = Vector3.Cross(Vector3.up, n).normalized; foreach (var p in new[] { a, b, c }) { q.v.Add(p); q.n.Add(n); q.t.Add(new Vector4(r.x, r.y, r.z, -1)); q.uv.Add(new Vector2(Vector3.Dot(p, r), p.y)); } q.tri.AddRange(new[] { s, s + 1, s + 2 });
        }

        public static void Disc(string look, Vector3 at, float radius, int sides = 24, int shadows = 1)
        { using var track_ = Track("disc " + look);
            var b = In(Mat(look), at, shadows); int s = b.v.Count; b.v.Add(at); b.n.Add(Vector3.up); b.t.Add(new Vector4(1, 0, 0, -1)); b.uv.Add(new Vector2(at.x, at.z));
            for (int i = 0; i <= sides; i++) { float a = i * Mathf.PI * 2 / sides; var p = at + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * radius; b.v.Add(p); b.n.Add(Vector3.up); b.t.Add(new Vector4(1, 0, 0, -1)); b.uv.Add(new Vector2(p.x, p.z)); }
            for (int i = 0; i < sides; i++) b.tri.AddRange(new[] { s, s + i + 2, s + i + 1 });
        }

        /// <summary>What the last map was joined into: every piece and its room.</summary>
        public static readonly List<(MeshRenderer draw, int room)> saved = new List<(MeshRenderer, int)>();
        public static void Save(string name, Transform parent, bool light = true)
        {
            Folder(Root + "/Prefabs"); string path = Root + "/Prefabs/" + name + ".asset";
            AssetDatabase.DeleteAsset(path); var holder = new Mesh { name = name }; AssetDatabase.CreateAsset(holder, path);
            var root = Body(name, parent); int tris = 0, count = 0;
            foreach (var p in batches.OrderBy(q => q.Key.Item2 + q.Key.Item1.name + q.Key.Item3))
            {
                var b = p.Value; if (b.tri.Count == 0) continue;
                var mesh = new Mesh { name = p.Key.Item2 + " " + p.Key.Item1.name + " " + p.Key.Item3, indexFormat = b.v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertices(b.v); mesh.SetNormals(b.n); mesh.SetTangents(b.t); mesh.SetUVs(0, b.uv); mesh.SetTriangles(b.tri, 0); mesh.RecalculateBounds();
                AssetDatabase.AddObjectToAsset(mesh, path);
                var g = Body(mesh.name, root).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = p.Key.Item1;
                bool solid = p.Key.Item1.renderQueue < 2900, wall = p.Key.Item3 == 2;
                // The shade of a lamp hangs two fingers from its own light and is millions of times brighter than the room. In the bake a few rays that hit it made single points of light glow. The curtains closed off the corners behind them.
                bool bounces = !new[] { "hanging_industrial_lamp", "desk_lamp", "industrial_wall_lamp", "cloth red" }.Any(n => p.Key.Item1.name.StartsWith(n));
                r.shadowCastingMode = !solid || p.Key.Item3 == 0 ? ShadowCastingMode.Off : p.Key.Item3 == 3 ? ShadowCastingMode.ShadowsOnly : wall ? ShadowCastingMode.TwoSided : ShadowCastingMode.On;
                r.lightProbeUsage = LightProbeUsage.BlendProbes; r.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
                if (p.Key.Item3 != 3) saved.Add((r, b.room)); r.renderingLayerMask = b.layers; r.receiveGI = ReceiveGI.LightProbes;
                GameObjectUtility.SetStaticEditorFlags(g, (light && solid && bounces ? StaticEditorFlags.ContributeGI : 0) | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic | (wall ? StaticEditorFlags.OccluderStatic : 0));
                tris += b.tri.Count / 3; count++;
            }
            Debug.Log("[MonsterSuit] " + name + ": " + count + " meshes, " + tris + " triangles"); batches.Clear();
        }

        /// <summary>Only the shape people bump into. What you see is a model.</summary>
        public static BoxCollider Solid(string name, Vector3 at, Vector3 size, Quaternion? turn = null)
        {
            var t = Body(name, level); t.localPosition = at; t.localRotation = turn ?? Quaternion.identity;
            var c = t.gameObject.AddComponent<BoxCollider>(); c.size = size; return c;
        }

        /// <summary>Dirt pressed onto a surface. Into is the direction it is pressed in. Wet ones shine.</summary>
        public static void Decal(string name, Vector3 at, Vector3 into, float w, float h, float spin = 0f, float fade = 1f)
        {
            if (!mats.TryGetValue("decal " + name, out var m) || m == null)
            {
                bool wet = name.StartsWith("Puddle") || name.StartsWith("Dye");
                m = Saved("decal " + name, wet ? "Shader Graphs/WetDecal" : "Shader Graphs/Decal"); var c = Tex("Decals/" + name + "_color");
                if (c == null) throw new System.Exception("no decal " + name);
                m.SetTexture("Base_Map", c); m.SetFloat("Normal_Blend", wet ? 1f : 0f); EditorUtility.SetDirty(m); mats["decal " + name] = m;
            }
            bool flat = into.y < -0.9f; if (flat) at.y -= 0.19f; // thin, so that a puddle does not climb up the furniture
            var t = Body("Decal " + name, level); t.SetPositionAndRotation(at, Quaternion.LookRotation(into, Mathf.Abs(into.y) > 0.9f ? Vector3.forward : Vector3.up) * Quaternion.Euler(0, 0, spin));
            var d = t.gameObject.AddComponent<DecalProjector>(); d.material = m; d.size = new Vector3(w, h, flat ? 0.12f : 0.5f); d.pivot = Vector3.zero; d.fadeFactor = fade; d.drawDistance = 26f; d.fadeScale = 0.8f; d.startAngleFade = 60f; d.endAngleFade = 85f;
        }
    }
}
