using System;
using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Round and soft shapes that are not on any lathe: heads, pipes seen from inside.</summary>
    public static partial class Art
    {
        /// <summary>The strip between two rings of a pipe, seen from inside.</summary>
        static internal void Skin(string look, Vector3[] a, Vector3[] an, Vector3[] b, Vector3[] bn, float la, float lb, Vector3 along, Vector3 room)
        {
            var q = In(Mat(look), room, 1); int w = a.Length, s = q.v.Count; float wide = (a[1] - a[0]).magnitude;
            for (int r = 0; r < 2; r++) for (int k = 0; k < w; k++) { q.v.Add(r == 0 ? a[k] : b[k]); q.n.Add(r == 0 ? an[k] : bn[k]); q.t.Add(new Vector4(along.x, along.y, along.z, 1)); q.uv.Add(new Vector2(r == 0 ? la : lb, k * wide)); }
            for (int k = 0; k < w - 1; k++) { int i = s + k; q.tri.AddRange(new[] { i, i + 1, i + w, i + 1, i + w + 1, i + w }); }
        }

        /// <summary>A flat piece with four free corners, in order around it.</summary>
        public static void Quad(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 front, int shadows = 1)
        { using var track_ = Track("quad " + look);
            var q = In(Mat(look), (a + c) / 2, shadows); int s = q.v.Count; var n = Vector3.Cross(b - a, d - a).normalized; bool flip = Vector3.Dot(n, front) < 0; if (flip) n = -n; var r = (b - a).normalized; float w = (b - a).magnitude, h = (d - a).magnitude; foreach (var (p, uv) in new[] { (a, new Vector2(0, h)), (b, new Vector2(w, h)), (c, new Vector2(w, 0)), (d, Vector2.zero) }) { q.v.Add(p); q.n.Add(n); q.t.Add(new Vector4(r.x, r.y, r.z, -1)); q.uv.Add(uv); } q.tri.AddRange(flip ? new[] { s, s + 2, s + 1, s, s + 3, s + 2 } : new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
        }

        /// <summary>The shape of a ball to bump into, with the same holes.</summary>
        public static void SolidBall(string name, Vector3 at, Vector3 size, int sides, int rows, Func<Vector3, bool> cut, Quaternion turn)
        {
            Vector3 Unit(int i, int k) { float u = k * Mathf.PI * 2 / sides, v = i * Mathf.PI / rows; return new Vector3(Mathf.Sin(v) * Mathf.Sin(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Cos(u)); } var p = new List<Vector3>(); var t = new List<int>(); int w = sides + 1;
            for (int i = 0; i <= rows; i++) for (int k = 0; k <= sides; k++) p.Add(Vector3.Scale(Unit(i, k), size / 2)); for (int i = 0; i < rows; i++) for (int k = 0; k < sides; k++) if (cut == null || !cut(((Unit(i, k) + Unit(i + 1, k + 1)) / 2).normalized)) { int q = i * w + k; t.AddRange(new[] { q, q + w, q + 1, q + 1, q + w, q + w + 1 }); }
            var m = new Mesh { name = name + " solid" }; m.SetVertices(p); m.SetTriangles(t, 0); m.RecalculateBounds(); var g = Body(name, level); g.localPosition = at; g.localRotation = turn; g.gameObject.AddComponent<MeshCollider>().sharedMesh = m;
        }

        /// <summary>A round body with three sizes. Cut leaves out the parts it says yes to, for a mouth or eye holes. Shape can push every point in or out.</summary>
        public static void Ball(string look, Vector3 at, Vector3 size, int sides = 32, int rows = 20, Func<Vector3, bool> cut = null, Quaternion? turn = null, bool inside = false, int shadows = 1, Func<Vector3, float> shape = null, Vector3? room = null)
        { using var track_ = Track("ball " + look);
            var b = In(Mat(look), room ?? at, shadows); var q = turn ?? Quaternion.identity; int s = b.v.Count; float around = Mathf.PI * (size.x + size.z) / 2;
            Vector3 Unit(int i, int k) { float u = k * Mathf.PI * 2 / sides, v = i * Mathf.PI / rows; return new Vector3(Mathf.Sin(v) * Mathf.Sin(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Cos(u)); }
            Vector3 Point(Vector3 u) => Vector3.Scale(u, size / 2) * (shape != null ? shape(u) : 1f);
            for (int i = 0; i <= rows; i++) for (int k = 0; k <= sides; k++)
            {
                var u = Unit(i, k); var n = new Vector3(u.x / size.x, u.y / size.y, u.z / size.z).normalized; if (shape != null && i > 0 && i < rows) { var dx = Point(Unit(i, k) + Vector3.Cross(Vector3.up, u).normalized * 0.02f) - Point(Unit(i, k) - Vector3.Cross(Vector3.up, u).normalized * 0.02f); var ty = Vector3.Cross(u, Vector3.Cross(Vector3.up, u)).normalized * 0.02f; var dy = Point(u + ty) - Point(u - ty); var m = Vector3.Cross(dy, dx).normalized; n = Vector3.Dot(m, u) < 0 ? -m : m; }
                float a = k * Mathf.PI * 2 / sides; var t = q * new Vector3(Mathf.Cos(a), 0, -Mathf.Sin(a)); b.v.Add(at + q * Point(u)); b.n.Add(q * (inside ? -n : n)); b.t.Add(new Vector4(t.x, t.y, t.z, -1)); b.uv.Add(new Vector2(k * around / sides, -i * Mathf.PI * size.y / 2 / rows));
            }
            int w = sides + 1; for (int i = 0; i < rows; i++) for (int k = 0; k < sides; k++) { if (cut != null && cut(((Unit(i, k) + Unit(i + 1, k + 1)) / 2).normalized)) continue; int p = s + i * w + k; b.tri.AddRange(inside ? new[] { p, p + 1, p + w, p + 1, p + w + 1, p + w } : new[] { p, p + w, p + 1, p + 1, p + w, p + w + 1 }); }
        }
    }
}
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
            // Things as big as a car would look like plastic from close by, so the weave of the cloth is laid over their own picture.
            bool cloth = key == "Merry" || key.StartsWith("Float_"); Key(m, "_DETAIL_MULX2", cloth);
            if (cloth) { m.SetTexture("_DetailAlbedoMap", Tex("Surfaces/velour_velvet_detail")); m.SetTexture("_DetailNormalMap", Tex("Surfaces/velour_velvet_normal")); m.SetTextureScale("_DetailAlbedoMap", Vector2.one * (key == "Merry" ? 26 : 18)); m.SetFloat("_DetailAlbedoMapScale", 1f); m.SetFloat("_DetailNormalMapScale", 0.6f); }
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

        /// <summary>How far the lowest point of a model lies from its own zero point, turned and scaled like this. This is how heads of every shape stand on a shelf.</summary>
        public static float Lowest(string name, Quaternion turn, float scale, Vector3? up = null)
        {
            var n = up ?? Vector3.up; float low = float.MaxValue; var place = Matrix4x4.TRS(Vector3.zero, turn, Vector3.one * scale); foreach (var f in Asset(name).GetComponentsInChildren<MeshFilter>()) { var m = place * f.transform.localToWorldMatrix; foreach (var v in f.sharedMesh.vertices) low = Mathf.Min(low, Vector3.Dot(n, m.MultiplyPoint3x4(v))); } return low;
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
using UnityEditor;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Import settings for everything in the Art folder, so nobody has to set them by hand.</summary>
    class ArtImport : AssetPostprocessor
    {
        const string Root = "Assets/MonsterSuit/Art/";
        bool Mine => assetPath.StartsWith(Root);
        string Name => System.IO.Path.GetFileNameWithoutExtension(assetPath);

        public override uint GetVersion() => 13;

        void OnPreprocessModel()
        {
            if (!Mine) return;
            var m = (ModelImporter)assetImporter;
            bool person = assetPath.Contains("/Characters/") && !Name.StartsWith("Mannequin");
            m.importCameras = m.importLights = m.addCollider = false;
            m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            m.meshCompression = ModelImporterMeshCompression.Off;
            m.isReadable = true; // The builder joins the things of a room into one mesh, so it has to read them.
            m.importAnimation = Name == "Moves";
            if (!person) { m.animationType = ModelImporterAnimationType.None; return; }
            if (Name == "Arms") { m.animationType = ModelImporterAnimationType.Generic; m.avatarSetup = ModelImporterAvatarSetup.NoAvatar; return; }
            // One human skeleton for everybody, so every character can use every movement.
            m.animationType = ModelImporterAnimationType.Human;
            m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            m.humanDescription = Human(m.humanDescription);
            m.optimizeGameObjects = false;
            m.animationCompression = ModelImporterAnimationCompression.Optimal;
        }

        static HumanDescription Human(HumanDescription d)
        {
            var list = new System.Collections.Generic.List<HumanBone>();
            void B(string human, string bone) => list.Add(new HumanBone { humanName = human, boneName = bone, limit = new HumanLimit { useDefaultValues = true } });
            B("Hips", "pelvis"); B("Spine", "spine_01"); B("Chest", "spine_02"); B("UpperChest", "spine_03"); B("Neck", "neck_01"); B("Head", "head");
            foreach (var (h, s) in new[] { ("Left", "l"), ("Right", "r") })
            {
                B(h + "Shoulder", "clavicle_" + s); B(h + "UpperArm", "upperarm_" + s); B(h + "LowerArm", "lowerarm_" + s); B(h + "Hand", "hand_" + s);
                B(h + "UpperLeg", "thigh_" + s); B(h + "LowerLeg", "calf_" + s); B(h + "Foot", "foot_" + s); B(h + "Toes", "ball_" + s);
            }
            d.human = list.ToArray(); d.skeleton = new SkeletonBone[0];
            d.upperArmTwist = d.lowerArmTwist = d.upperLegTwist = d.lowerLegTwist = 0.5f; d.armStretch = d.legStretch = 0.05f; d.hasTranslationDoF = false;
            return d;
        }

        void OnPreprocessAnimation()
        {
            if (!Mine || Name != "Moves") return;
            var m = (ModelImporter)assetImporter;
            var clips = m.defaultClipAnimations;
            foreach (var c in clips)
            {
                c.name = c.takeName.Substring(c.takeName.LastIndexOf('|') + 1);
                string n = c.name;
                bool once = n.StartsWith("turn") || n == "interact" || n == "pick-up" || n == "open-door" || n.StartsWith("hit") || n == "zombie-yell" || n == "zombie-rise" || n == "laytoidle" || n == "kneel" || n == "zombie-scratch" || n.StartsWith("jump");
                c.loopTime = c.loopPose = !once;
                // The game moves the characters, the movements only move the limbs.
                c.lockRootRotation = c.lockRootHeightY = c.lockRootPositionXZ = true;
                c.keepOriginalOrientation = c.keepOriginalPositionY = c.keepOriginalPositionXZ = true;
            }
            m.clipAnimations = clips;
        }

        void OnPreprocessTexture()
        {
            if (!Mine) return;
            var t = (TextureImporter)assetImporter;
            bool data = Name.EndsWith("_mask") || Name.EndsWith("_detail") || Name.EndsWith("_arm") || Name.EndsWith("_height") || Name.EndsWith("_fur");
            if (Name.EndsWith("_normal")) t.textureType = TextureImporterType.NormalMap;
            else if (data) t.sRGBTexture = false;
            else if (assetPath.EndsWith(".png")) t.alphaIsTransparency = true;
            // A roughness picture has no see-through part, but Unity keeps smoothness there, so ask for one.
            if (Name.EndsWith("_arm")) t.alphaSource = TextureImporterAlphaSource.FromGrayScale;
            bool big = assetPath.Contains("/Surfaces/") || assetPath.Contains("/Characters/") || assetPath.Contains("/Signs/");
            bool sheet = Name.StartsWith("Mascots_"), half = Name.StartsWith("Merry_") || Name.StartsWith("Containers_"); // eight heads share the first one
            t.maxTextureSize = sheet ? data ? 2048 : 4096 : data ? 1024 : big || half ? 2048 : 1024;
            if (Name.EndsWith("_height")) t.maxTextureSize = 512;
            t.anisoLevel = assetPath.Contains("/Surfaces/") ? 8 : 4;
            t.mipmapEnabled = true; t.streamingMipmaps = true;
            if (assetPath.Contains("/Decals/") || assetPath.Contains("/Signs/")) t.wrapMode = TextureWrapMode.Clamp;
        }

        /// <summary>Pictures that were made for this game. They are right as they are.</summary>
        static bool Own(string name) => name.StartsWith("Mascots_") || name.StartsWith("Merry_") || name.StartsWith("Containers_") || name.StartsWith("Float_");

        /// <summary>Unity wants metal in red, shade in green and smoothness in alpha. A worn factory is not a car showroom, so shine is held back.</summary>
        void OnPostprocessTexture(Texture2D t)
        {
            if (!Mine) return;
            if (Name.EndsWith("_arm"))
            {
                var c = t.GetPixels32();
                for (int i = 0; i < c.Length; i++) c[i] = new Color32((byte)(c[i].b * 0.75f), c[i].r, 0, (byte)((255 - c[i].g) * 0.85f));
                t.SetPixels32(c); t.Apply(true);
            }
            else if (Name.EndsWith("_mask") && !assetPath.Contains("/Decals/") && !Own(Name))
            {
                var c = t.GetPixels32();
                // Some packs only have the roughness in here. Read as metal and shade it turns wood into steel and cloth into soot.
                long metal = 0, shade = 0, apart = 0; int n = 0;
                for (int i = 0; i < c.Length; i += 31) { metal += c[i].r; shade += c[i].g; apart += Mathf.Abs(c[i].r - c[i].g); n++; }
                bool gray = apart < n * 3 && metal > n * 8, noShade = gray || shade < n * 20;
                for (int i = 0; i < c.Length; i++) { c[i].r = gray ? (byte)0 : (byte)(c[i].r * 0.7f); if (noShade) c[i].g = 255; c[i].a = (byte)(c[i].a * 0.72f); }
                t.SetPixels32(c); t.Apply(true);
            }
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Bounced light is stored in a grid of points. A point that happens to sit right beside a lamp is many times brighter than all points around it,
    /// and paints a bright square with hard edges on the next wall or ceiling. This finds such points and marks them, so the next bake fills them from their neighbours.
    /// </summary>
    public static class Calm
    {
        const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

        public static List<Vector3> Find(ProbeVolumeBakingSet set)
        {
            var found = new List<Vector3>(); var descs = (System.Collections.IDictionary)typeof(ProbeVolumeBakingSet).GetField("cellDescs", Any).GetValue(set); var ids = descs.Keys.Cast<int>().ToList(); if (ids.Count == 0) return found;
            typeof(ProbeVolumeBakingSet).GetMethod("ResolveCellData", Any).Invoke(set, new object[] { ids }); var get = typeof(ProbeVolumeBakingSet).GetMethod("GetCellData", Any);
            foreach (var name in set.lightingScenarios)
            {
                var at = new List<Vector3>(); var lit = new List<float>();
                foreach (var id in ids)
                {
                    var d = get.Invoke(set, new object[] { id }); if (d == null) continue; var all = (System.Collections.IDictionary)d.GetType().GetField("scenarios", Any).GetValue(d); if (!all.Contains(name)) continue;
                    var pos = (NativeArray<Vector3>)d.GetType().GetProperty("probePositions", Any).GetValue(d); var one = all[name]; var sh = (NativeArray<ushort>)one.GetType().GetField("shL0L1RxData", Any).GetValue(one);
                    for (int i = 0; i < pos.Length && i * 4 + 2 < sh.Length; i++) { at.Add(pos[i]); lit.Add(Mathf.HalfToFloat(sh[i * 4]) * 0.3f + Mathf.HalfToFloat(sh[i * 4 + 1]) * 0.6f + Mathf.HalfToFloat(sh[i * 4 + 2]) * 0.1f); }
                }
                const float reach = 1.6f; var grid = new Dictionary<Vector3Int, List<int>>(); for (int i = 0; i < at.Count; i++) { var c = Vector3Int.FloorToInt(at[i] / reach); if (!grid.TryGetValue(c, out var l)) grid[c] = l = new List<int>(); l.Add(i); }
                for (int i = 0; i < at.Count; i++)
                {
                    if (lit[i] < 0.12f) continue; var near = new List<float>(); var c = Vector3Int.FloorToInt(at[i] / reach);
                    for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if (grid.TryGetValue(c + new Vector3Int(x, y, z), out var l)) foreach (var j in l) { float d = (at[j] - at[i]).magnitude; if (d > 0.05f && d < reach) near.Add(lit[j]); }
                    if (near.Count < 3) continue; near.Sort(); if (lit[i] > near[near.Count * 4 / 5] * 3f && !found.Any(f => (f - at[i]).sqrMagnitude < 0.01f)) found.Add(at[i]);
                }
            }
            return found;
        }

        /// <summary>Marks the points in the open scene. Returns how many are new.</summary>
        public static int Mark(ProbeVolumeBakingSet set)
        {
            var home = GameObject.Find("Calm light"); if (home == null) home = new GameObject("Calm light"); int count = 0;
            foreach (var p in Find(set)) { if (home.transform.Cast<Transform>().Any(t => (t.position - p).sqrMagnitude < 0.01f)) continue; var v = new GameObject("Point").AddComponent<ProbeAdjustmentVolume>(); v.transform.SetParent(home.transform); v.transform.position = p; v.shape = ProbeAdjustmentVolume.Shape.Sphere; v.radius = 0.3f; v.mode = ProbeAdjustmentVolume.Mode.InvalidateProbes; count++; }
            return count;
        }
    }
}
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Goes over every single thing in the Costume Works and lists what floats, sinks in, cuts into something else, hangs on nothing, hides behind something,
    /// has the wrong size, can be walked through or cannot be reached. It draws the map once more on the side to know which piece is which, and changes nothing.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Check
    {
        class P { public string name, anchor = ""; public Vector3[] v; public int[] tri; public Bounds box; public bool shell, prop, moving, outside; public MeshCollider col; public List<Vector3> dots = new List<Vector3>(); public int up; public Vector3 front; }
        static List<P> all; static Dictionary<Collider, P> of; static StringBuilder log; static int bad; static List<string> kinds;
        const int Ours = 1 << 5;
        static string N(Vector3 p) => p.ToString("0.00");

        /// <summary>Found, looked at, and meant to be like that. The reason is part of the entry.</summary>
        static readonly (string what, string why)[] fine =
        {
            ("^FLOAT .* lost float", "it hangs in the trees, that is the joke"), ("^CUT .*Works/Blinking head/Lid", "eyelids lie on their head"), ("^CUT .*Works/Doors/.*iron 1 in beam girder", "hinges sit in the frame"), ("^WALL .*Works/Stage lift/", "the lift goes through the stage floor"), ("^HIDDEN .*industrial_wall_lamp at .-11.78, 6.20", "on the balcony, seen from up there"), ("^FLOAT .*Stage lift/Deck", "the deck has a hand of air around it"), ("^CUT .*SuitGoat_Hung in beam board at \\(-38", "Gerald hangs on his cross"), ("^SIZE Sheet_1 .*47.40", "a large cloth over a parade float"), ("^(CUT|WALL) .*Gate place/Gate/", "the shutter runs in its rails"), ("^CUT .*(Dye pipes|Valve wheel).*(Dye pipes|Valve wheel)", "the valves sit on their pipes"), ("^CUT .*Fuse/.*Power panel|^CUT .*Power panel.*Fuse/", "the fuses sit in their clips"), ("^CUT .*Order safe.*Safe plate", "the plate is part of the safe"),
            ("^CUT .*Order face/.*(cloth red|merry|Tongue|Tooth)", "teeth, tongue and gums of one face"), ("^CUT .*Audience/Guest", "they sit in their seats"), ("^(CUT|FLOAT) .*Confetti cannon/.*Confetti cannon/", "a barrel lies in its wagon"), ("^WALL .*Foam floor", "foam lies on the floor and goes a little into it"), ("^(CUT|REST|FLOAT) .*(Gerald's arm)", "his arm comes out of his sleeve"), ("^CUT .*(Order spin/Drum inside|Order float/Cake panel)", "built into it"), ("^FLOAT .*Works/Coat 0/", "coats hang on hooks when the night begins"), ("^(CUT|SOLID|FLOAT|REST|HIDDEN|WALL) .*(On the belt|/Loose |Side seat|Lost crew|Passenger|Birthday hat|Parade|Head of a friend|Toy |Wear )", "moves or is only there sometimes"), ("^(CUT|FLOAT) .*Barrels .*Barrel|^(CUT|FLOAT) .*Boxes .*Box", "a pile"),
            ("^WALL .*Time clock body", "let into the wall"), ("^REST gap .*_Hung", "hangs from its hook"), ("^REST .*Sheet_", "cloth over something tall"), ("^REST .*bench_vice", "bolted to the bench"), ("^REST .*drawer_cabinet", "stands in an iron frame"), ("^REST .*cardboard_box_01", "an open box stands on the rim of the box below"), ("^REST .*plastic_broom", "leans against the wall"), ("^SOLID (plastic_broom|desk_lamp)", "too light to stop anybody"),
        };

        static void Head(string s) => log.AppendLine("\n== " + s);
        static void Found(string kind, string s)
        {
            string line = kind + " " + s; foreach (var (what, why) in fine) if (System.Text.RegularExpressions.Regex.IsMatch(line, what)) { log.AppendLine("ok   " + line + "   (" + why + ")"); return; }
            bad++; kinds.Add(kind); log.AppendLine(line);
        }

        [MenuItem("Monster Suit/Check the Costume Works")]
        public static void Run()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string before = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path; var args = System.Environment.GetCommandLineArgs().ToList(); int o = args.IndexOf("-out"); string file = o >= 0 ? args[o + 1] : "Library/Check of the Costume Works.txt";
            all = new List<P>(); of = new Dictionary<Collider, P>(); log = new StringBuilder(); kinds = new List<string>(); bad = 0; var watch = System.Diagnostics.Stopwatch.StartNew(); bool back = Physics.queriesHitBackfaces;
            try
            {
                EditorSceneManager.OpenScene(Factory.ScenePath); var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene(); foreach (var r in scene.GetRootGameObjects()) if (r.GetComponent<OpenAir>() != null) r.SetActive(true); Physics.SyncTransforms(); var roots = scene.GetRootGameObjects();
                Scripts_(scene); Reach(); Ways(); Collect(roots); Solids();
                foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include)) c.enabled = false;
                var holder = new GameObject("Check").transform; foreach (var p in all) { var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(p.v); m.SetTriangles(p.tri, 0); p.col = new GameObject(p.name).AddComponent<MeshCollider>(); p.col.transform.SetParent(holder); p.col.gameObject.layer = 5; p.col.sharedMesh = m; of[p.col] = p; if (!p.shell) Dots(p); }
                Physics.SyncTransforms(); Physics.queriesHitBackfaces = true;
                Floating(); Resting(); Cutting(); Walls(); Hanging(); Hidden(); Sizes();
            }
            finally { Physics.queriesHitBackfaces = back; Art.pieces = null; Art.Fresh(); if (before.Length > 0) EditorSceneManager.OpenScene(before); }
            string sum = all.Count + " pieces, " + all.Count(p => p.prop) + " props, " + all.Count(p => p.moving) + " moving. " + (bad == 0 ? "Nothing wrong." : bad + " to look at: " + string.Join(", ", kinds.GroupBy(k => k).Select(k => k.Key + " " + k.Count()))); File.WriteAllText(file, sum + "\n" + log);
            sum = "[MonsterSuit] check of the Costume Works, " + (watch.ElapsedMilliseconds / 1000) + " s: " + sum + " The list is in " + file; if (bad == 0) Debug.Log(sum); else Debug.LogWarning(sum); all = null; of = null;
        }

        /// <summary>A component whose file has another name works in the editor, but the built game can not load the map with it.</summary>
        static void Scripts_(UnityEngine.SceneManagement.Scene scene)
        {
            var seen = new HashSet<System.Type>(); foreach (var r in scene.GetRootGameObjects()) foreach (var m in r.GetComponentsInChildren<MonoBehaviour>(true)) { if (m == null) { Found("SCRIPT", "a component without its script under " + r.name); continue; } if (seen.Add(m.GetType()) && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(m)))) Found("SCRIPT", m.GetType().Name + " needs a file with its own name, the built game can not load it"); }
        }
        static void Collect(GameObject[] roots)
        {
            var side = new GameObject("Drawn for the check").transform; var level = Art.level; Art.Fresh(); Art.pieces = new List<Art.Piece>(); Art.level = side; Shell.lamps = Art.Body("Lamps", side);
            Art.shellNow = true; Shell.Build(); Art.shellNow = false; Furnish.Build(); int inside = Art.pieces.Count; Outside.Draw(side); var rec = Art.pieces; Art.pieces = null; Art.level = level; Object.DestroyImmediate(side.gameObject);
            for (int i = 0; i < rec.Count; i++) { var q = rec[i]; var cut = q.name.Split('|'); bool wall = q.name.StartsWith("house") || q.name.StartsWith("backdrop"); all.Add(new P { name = cut[0], anchor = cut.Length > 1 ? cut[1] : "", prop = cut.Length > 1, v = q.v.ToArray(), tri = q.tri.ToArray(), box = q.box, outside = i >= inside, shell = q.shell && q.box.size.magnitude > 1.6f || wall }); }
            foreach (var r in roots) { if (r.name == "Level") continue; if (r.GetComponent<OpenAir>() != null) { var g = r.transform.Find("Ground"); if (g != null) foreach (var f in g.GetComponentsInChildren<MeshFilter>()) Add("ground", f.sharedMesh, f.transform.localToWorldMatrix, false).shell = true; continue; } Moving(r.transform); }
        }
        /// <summary>The road and what lies beside it, which is checked by other means.</summary>
        static bool Outer(Vector3 p) => p.z < -38;
        static P Add(string name, Mesh m, Matrix4x4 w, bool moving) { var v = m.vertices.Select(x => w.MultiplyPoint3x4(x)).ToArray(); var b = new Bounds(v[0], Vector3.zero); foreach (var x in v) b.Encapsulate(x); var p = new P { name = name, v = v, tri = Enumerable.Range(0, m.subMeshCount).SelectMany(i => m.GetTriangles(i)).ToArray(), box = b, moving = moving }; all.Add(p); return p; }

        static void Moving(Transform t)
        {
            foreach (var r in t.GetComponentsInChildren<Renderer>(false))
            {
                Mesh m = null; if (r is SkinnedMeshRenderer s) { m = new Mesh(); s.BakeMesh(m, true); } else if (r.TryGetComponent<MeshFilter>(out var f)) m = f.sharedMesh; if (m == null || m.vertexCount == 0 || Outer(r.bounds.center) || r.bounds.center.magnitude < 0.7f) continue;
                string path = r.name; var q = r.transform; for (int i = 0; i < 5 && q.parent != null; i++) { q = q.parent; path = q.name + "/" + path; }
                if (path.Contains("/Rail suits/")) continue; var p = Add(path, m, r.transform.localToWorldMatrix, true);
                // Things somebody has to look at from the front.
                foreach (var name in new[] { "Time clock body", "Power panel", "Safe plate", "Main line box" }) if (path.Contains(name)) { var h = r.transform; while (h != null && h.name != name) h = h.parent; if (h != null) p.front = h.forward; }
            }
        }

        /// <summary>Points all over the surface, about three centimetres apart, plus the corners.</summary>
        static void Dots(P p)
        {
            var rnd = new System.Random(5); var grid = new HashSet<Vector3Int>(); void Put(Vector3 x) { if (grid.Add(Vector3Int.RoundToInt(x / 0.028f))) p.dots.Add(x); }
            foreach (var x in p.v) Put(x);
            for (int i = 0; i < p.tri.Length; i += 3) { Vector3 a = p.v[p.tri[i]], b = p.v[p.tri[i + 1]], c = p.v[p.tri[i + 2]]; int n = Mathf.Min(400, Mathf.CeilToInt(Vector3.Cross(b - a, c - a).magnitude / 2 / 0.0008f)); for (int k = 0; k < n; k++) { float u = (float)rnd.NextDouble(), w = (float)rnd.NextDouble(); if (u + w > 1) { u = 1 - u; w = 1 - w; } Put(a + (b - a) * u + (c - a) * w); } }
            if (p.dots.Count > 5000) p.dots = p.dots.OrderBy(_ => rnd.Next()).Take(5000).ToList();
        }

        static int Top(int i) { while (all[i].up != i) i = all[i].up = all[all[i].up].up; return i; }

        /// <summary>Everything has to hang together, down to a floor, a wall or a ceiling.</summary>
        static void Floating()
        {
            Head("touches nothing that stands or hangs"); var id = new Dictionary<P, int>(); for (int i = 0; i < all.Count; i++) { all[i].up = i; id[all[i]] = i; } int ground = -1; for (int i = 0; i < all.Count; i++) if (all[i].shell) { if (ground < 0) ground = i; all[i].up = ground; } var hit = new Collider[64];
            for (int i = 0; i < all.Count; i++) { if (all[i].shell) continue; foreach (var d in all[i].dots) { int n = Physics.OverlapSphereNonAlloc(d, 0.012f, hit, Ours); for (int k = 0; k < n; k++) { var o = of[hit[k]]; if (o == all[i]) continue; int a = Top(i), b = Top(id[o]); if (a == b) continue; if (b == Top(ground)) all[a].up = b; else all[b].up = a; } } }
            int g = Top(ground);
            foreach (var grp in Enumerable.Range(0, all.Count).Where(i => Top(i) != g).GroupBy(Top)) { var list = grp.Select(i => all[i]).ToList(); var b = list[0].box; foreach (var p in list) b.Encapsulate(p.box); float gap = 99; foreach (var p in list) foreach (var d in p.dots) foreach (var way in new[] { Vector3.down, Vector3.up, Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) foreach (var h in Physics.RaycastAll(d, way, 1.5f, Ours)) if (!list.Contains(of[h.collider])) gap = Mathf.Min(gap, h.distance); Found("FLOAT", "gap " + gap.ToString("0.000") + " at " + N(b.center) + " size " + N(b.size) + " : " + string.Join(", ", list.Take(4).Select(p => p.name)) + (list.Count > 4 ? " +" + (list.Count - 4) : "")); }
        }

        /// <summary>Props that stand need something under their lowest points, and their middle must not hang in the air.</summary>
        static void Resting()
        {
            Head("does not rest properly");
            foreach (var p in all.Where(p => p.prop && p.anchor == "Floor" && !p.name.Contains("tree_")))
            {
                float low = p.box.min.y; var feet = p.dots.Where(d => d.y < low + 0.025f).ToList(); if (feet.Count == 0) continue; float best = 99; var held = new List<Vector3>();
                foreach (var f in feet) { float gap = 99; foreach (var h in Physics.RaycastAll(f + Vector3.up * 0.15f, Vector3.down, 1.6f, Ours)) { if (h.collider == p.col) continue; float g = h.distance - 0.15f + (low - f.y); if (Mathf.Abs(g) < Mathf.Abs(gap)) gap = g; } if (Mathf.Abs(gap) < Mathf.Abs(best)) best = gap; if (Mathf.Abs(gap) < 0.02f) held.Add(f); }
                string s = ""; if (best > 0.012f) s += " gap " + best.ToString("0.000"); if (best < -0.012f) s += " sunk " + best.ToString("0.000");
                if (held.Count > 0) { var c = p.box.center; float x0 = held.Min(h => h.x), x1 = held.Max(h => h.x), z0 = held.Min(h => h.z), z1 = held.Max(h => h.z); if (c.x < x0 - 0.02f || c.x > x1 + 0.02f || c.z < z0 - 0.02f || c.z > z1 + 0.02f) s += " falls over"; float share = held.Count / (float)feet.Count; if (share < 0.5f) s += " carried " + share.ToString("0%"); }
                if (s.Length > 0) Found("REST", s.Trim() + " : " + p.name + " at " + N(p.box.center) + " size " + N(p.box.size));
            }
        }

        static bool Inside(P b, Vector3 d, out float depth)
        {
            depth = 99; int back = 0; foreach (var way in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) { if (!b.col.Raycast(new Ray(d, way), out var h, 6f)) return false; if (Vector3.Dot(h.normal, way) > 0) back++; depth = Mathf.Min(depth, h.distance); } return back >= 5;
        }

        static void Cutting()
        {
            Head("cuts into something"); var list = new List<(float, string)>();
            foreach (var a in all.Where(p => !p.shell && (p.prop || p.moving))) foreach (var b in all)
            {
                if (a == b || b.name == "ground" || !a.box.Intersects(b.box)) continue; if (a.moving && b.moving && a.name.Split('/')[0] == b.name.Split('/')[0] && a.name.Split('/').Take(3).SequenceEqual(b.name.Split('/').Take(3))) continue;
                float max = 0; int n = 0; var at = Vector3.zero; foreach (var d in a.dots) { if (!b.box.Contains(d)) continue; if (Inside(b, d, out float q)) { n++; if (q > max) { max = q; at = d; } } }
                // A thing and an open one, such as a shelf, have no inside. Then their edges tell: a line of one passes through a face of the other.
                int cross = 0; var both = a.box; both.SetMinMax(Vector3.Max(a.box.min, b.box.min), Vector3.Min(a.box.max, b.box.max)); if (max <= 0.015f && (b.prop || b.moving) && both.size.x > 0.02f && both.size.y > 0.02f && both.size.z > 0.02f) for (int i = 0; i < a.tri.Length; i += 3) for (int k = 0; k < 3; k++) { Vector3 u = a.v[a.tri[i + k]], w = a.v[a.tri[i + (k + 1) % 3]]; float len = (w - u).magnitude; if (len < 0.03f || !both.Intersects(new Bounds((u + w) / 2, new Vector3(Mathf.Abs(u.x - w.x), Mathf.Abs(u.y - w.y), Mathf.Abs(u.z - w.z))))) continue; if (b.col.Raycast(new Ray(u, (w - u) / len), out var h, len) && h.distance > 0.012f && h.distance < len - 0.012f) { cross++; at = h.point; } }
                if (max > 0.015f) list.Add((max, max.ToString("0.000") + " (" + n + ") " + a.name + " in " + b.name + " at " + N(at) + " | " + N(a.box.center) + " / " + N(b.box.center))); else if (cross > 3) list.Add((0.01f, "edges " + cross + " " + a.name + " through " + b.name + " at " + N(at) + " | " + N(a.box.center) + " / " + N(b.box.center)));
            }
            foreach (var l in list.OrderByDescending(l => l.Item1)) Found("CUT", l.Item2);
        }

        /// <summary>Nothing may stick out of its room.</summary>
        static void Walls()
        {
            Head("goes through a wall or a floor"); foreach (var p in all.Where(p => !p.shell && !p.outside && (p.prop || p.moving))) { if (p.name.Contains("Door") || p.name.Contains("Rail") || p.name.Contains("Van/")) continue; var r = Map.At(p.box.center); if (r == null) { Found("WALL", "no room: " + p.name + " at " + N(p.box.center)); continue; } if (r.name == "Yard") continue; float h = 0.15f; float o = Mathf.Max(r.x0 + h - p.box.min.x, p.box.max.x - r.x1 + h, r.z0 + h - p.box.min.z, p.box.max.z - r.z1 + h, r.y - p.box.min.y); if (o > 0.012f) Found("WALL", o.ToString("0.000") + " " + r.name + ": " + p.name + " at " + N(p.box.center) + " size " + N(p.box.size)); }
        }

        /// <summary>A sign, a poster or anything else that hangs flat on a wall, and the way it looks.</summary>
        static bool Flat(P p, out Vector3 front)
        {
            front = p.front; if (front != Vector3.zero) return true; bool sign = p.name.StartsWith("face ") && File.Exists(Art.ArtRoot + "Signs/" + p.name.Substring(5) + "_color.jpg") || p.name.StartsWith("face ") && File.Exists(Art.ArtRoot + "Signs/" + p.name.Substring(5) + "_color.png");
            if (sign) { front = Vector3.Cross(p.v[p.tri[1]] - p.v[p.tri[0]], p.v[p.tri[2]] - p.v[p.tri[0]]).normalized; return Mathf.Abs(front.y) < 0.5f; }
            if (p.anchor != "Back") return false; float best = 9; foreach (var w in new[] { Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) foreach (var h in Physics.RaycastAll(p.box.center, w, 1.5f, Ours)) if (of[h.collider].shell && h.distance < best) { best = h.distance; front = -w; } return front != Vector3.zero;
        }

        static void Hanging()
        {
            Head("has no wall behind it, or looks into the wall");
            foreach (var p in all.Where(p => !p.shell)) { if (!Flat(p, out var f)) continue; if (p.moving) continue; int held = 0, n = 0, turned = 0; var side = Vector3.Cross(Vector3.up, f); float w = Mathf.Abs(Vector3.Dot(p.box.size, side)) * 0.42f, hh = p.box.size.y * 0.42f, deep = Mathf.Abs(Vector3.Dot(p.box.size, f)) / 2; foreach (var x in new[] { -1, 0, 1 }) foreach (var y in new[] { -1, 0, 1 }) { n++; var at = p.box.center + side * w * x + Vector3.up * hh * y; if (Physics.RaycastAll(at + f * (deep + 0.01f), -f, deep * 2 + 0.1f, Ours).Any(h => h.collider != p.col)) held++; if (Physics.RaycastAll(at + f * (deep + 0.004f), f, 0.12f, Ours).Any(h => h.collider != p.col && of[h.collider].shell)) turned++; } if (held < n * 0.7f) Found("HANG", held + " of " + n + " points have a wall: " + p.name + " at " + N(p.box.center) + " looks " + N(f)); if (turned > 3) Found("HANG", "looks into the wall: " + p.name + " at " + N(p.box.center)); }
        }

        /// <summary>Whatever hangs on a wall to be seen must not be behind something for a person who stands in front of it.</summary>
        static void Hidden()
        {
            Head("is hidden behind something");
            foreach (var p in all.Where(p => !p.shell))
            {
                if (!Flat(p, out var f)) continue; var side = Vector3.Cross(Vector3.up, f); float w = Mathf.Abs(Vector3.Dot(p.box.size, side)) * 0.45f, hh = p.box.size.y * 0.45f, deep = Mathf.Abs(Vector3.Dot(p.box.size, f)) / 2; var face = p.box.center + f * (deep + 0.015f); float free = 2.2f; foreach (var h in Physics.RaycastAll(face, f, 2.4f, Ours)) if (of[h.collider].shell) free = Mathf.Min(free, h.distance - 0.3f); if (free < 0.4f) continue;
                var r = Map.At(p.box.center); float floor = p.box.center.z < -36 ? 0 : r != null ? r.y : 0; int n = 0, no = 999; var by = new Dictionary<string, int>(); foreach (var (away, aside) in new[] { (free, 0f), (free * 0.6f, 0f), (free, 0.7f), (free, -0.7f), (free * 2.5f, 0f) }) { var eye = face + f * away + side * aside; eye.y = Mathf.Max(floor + 1.62f, p.box.center.y - 2.6f); int here = 0; n = 0; var who = new Dictionary<string, int>();
                for (int x = -4; x <= 4; x++) for (int y = -4; y <= 4; y++) { var at = face + side * w * x / 4 + Vector3.up * hh * y / 4; n++; var d = eye + side * w * x / 8 - at; bool cut = false; foreach (var h in Physics.RaycastAll(at, d.normalized, d.magnitude, Ours)) { var o = of[h.collider]; if (o == p || h.distance < 0.03f || p.moving && o.moving && o.name.Split('/')[0] == p.name.Split('/')[0] && o.name.Split('/').Take(2).SequenceEqual(p.name.Split('/').Take(2))) continue; if (o.name.Contains("floor grid")) continue; cut = true; who[o.name] = who.TryGetValue(o.name, out int q) ? q + 1 : 1; } if (cut) here++; } if (here < no) { no = here; by = who; } }
                if (no > n * 0.12f) Found("HIDDEN", (no * 100 / n) + "% " + p.name + " at " + N(p.box.center) + " behind " + string.Join(", ", by.OrderByDescending(q => q.Value).Take(3).Select(q => q.Key)));
            }
        }

        /// <summary>How high the real things are, in meters.</summary>
        static readonly Dictionary<string, (float, float)> real = new Dictionary<string, (float, float)>
        {
            { "all_purpose_cleaner", (0.26f, 0.38f) }, { "Barrel_01", (0.72f, 1.04f) }, { "Barrel_02", (0.72f, 1.04f) }, { "barrel_03", (0.76f, 1.10f) }, { "bench_vice_01", (0.24f, 0.34f) },
            { "bleach_bottle", (0.24f, 0.34f) }, { "cardboard_box_01", (0.25f, 0.40f) }, { "CashRegister_01", (0.41f, 0.59f) }, { "cement_bag", (0.15f, 0.21f) }, { "clipboard", (0.02f, 0.05f) },
            { "CoffeeCart_01", (1.27f, 1.83f) }, { "concrete_road_barrier", (0.68f, 0.98f) }, { "concrete_road_barrier_02", (0.90f, 1.30f) }, { "desk_lamp_arm_01", (0.58f, 0.84f) }, { "drawer_cabinet", (1.54f, 2.22f) },
            { "dressform", (1.27f, 1.83f) }, { "drill_press_01", (0.74f, 1.06f) }, { "dustpan", (0.08f, 0.12f) }, { "electric_stove", (0.71f, 1.01f) }, { "filmstrip_projector_8mm", (0.29f, 0.41f) },
            { "fire_alarm", (0.16f, 0.24f) }, { "folding_wooden_stool", (0.36f, 0.52f) }, { "garden_hose_wall_mounted_01", (0.55f, 0.79f) }, { "hand_truck", (1.16f, 1.66f) }, { "hanging_industrial_lamp", (1.12f, 1.60f) },
            { "hanging_picture_frame_02", (0.53f, 0.77f) }, { "hanging_picture_frame_03", (0.54f, 0.78f) }, { "horse_head", (0.34f, 0.50f) }, { "industrial_pastic_container", (0.34f, 0.50f) }, { "industrial_storage_cart", (1.13f, 1.63f) },
            { "industrial_wall_lamp", (0.35f, 0.51f) }, { "korean_fire_extinguisher_01", (0.54f, 0.78f) }, { "ladder_sectioned_01", (2.10f, 3.27f) }, { "locker", (1.60f, 2.30f) }, { "measuring_tape_01", (0.06f, 0.08f) },
            { "medical_box", (0.08f, 0.12f) }, { "metal_jerrycan", (0.37f, 0.53f) }, { "metal_office_desk", (0.65f, 0.93f) }, { "metal_stool_01", (0.72f, 1.04f) }, { "metal_stool_02", (0.38f, 0.54f) },
            { "metal_tool_chest", (0.53f, 0.77f) }, { "modified_thermos", (0.25f, 0.37f) }, { "oil_tin", (0.17f, 0.25f) }, { "old_military_compressor", (0.97f, 1.39f) }, { "old_tyre", (0.49f, 0.78f) },
            { "pipe_wrench", (0.33f, 0.47f) }, { "plastic_broom", (0.98f, 1.42f) }, { "plastic_container", (0.36f, 0.52f) }, { "plastic_crate_01", (0.21f, 0.31f) }, { "plastic_crate_02", (0.20f, 0.29f) },
            { "plastic_jerrycan", (0.20f, 0.38f) }, { "plastic_monobloc_chair_01", (0.72f, 1.04f) }, { "pliers", (0.15f, 0.21f) }, { "portable_generator", (0.48f, 0.68f) }, { "projector_screen", (1.48f, 2.12f) },
            { "propane_tank", (0.45f, 0.65f) }, { "rubber_boots", (0.30f, 0.44f) }, { "russian_food_cans_01", (0.07f, 0.13f) }, { "sewing", (0.94f, 1.36f) }, { "Sheet_0", (1.33f, 1.91f) },
            { "Sheet_1", (1.51f, 2.17f) }, { "Sheet_2", (1.22f, 1.76f) }, { "Shelf_01", (1.71f, 2.45f) }, { "small_lpg_tank", (0.52f, 0.76f) }, { "small_oil_can_01", (0.20f, 0.28f) },
            { "standing_chalkboard_01", (1.24f, 1.78f) }, { "stationery_supplies", (0.13f, 0.19f) }, { "steel_frame_shelves_02", (1.75f, 2.53f) }, { "steel_frame_shelves_03", (1.89f, 2.73f) }, { "SuitGoat_Head", (0.42f, 0.77f) },
            { "SuitGoat_Hung", (1.95f, 2.81f) }, { "SuitGrin_Head", (0.39f, 0.72f) }, { "SuitGrin_Hung", (1.84f, 2.64f) }, { "SuitRabbit_Head", (0.82f, 1.18f) }, { "SuitRabbit_Hung", (2.10f, 3.02f) },
            { "Television_01", (0.38f, 0.54f) }, { "throw_pillows_01", (0.44f, 0.64f) }, { "tool_cart", (0.79f, 1.13f) }, { "trashbag", (0.48f, 0.68f) }, { "utility_box_01", (0.92f, 1.32f) },
            { "utility_box_02", (0.92f, 1.32f) }, { "vintage_electric_kettle", (0.25f, 0.37f) }, { "vintage_flashlight", (0.11f, 0.17f) }, { "vintage_microscope", (0.33f, 0.47f) }, { "vintage_microwave", (0.27f, 0.39f) },
            { "vintage_radio_transceiver", (0.29f, 0.41f) }, { "vintage_stapler", (0.07f, 0.11f) }, { "vintage_telephone_wall_clock", (0.45f, 0.65f) }, { "wall_clock", (0.32f, 0.99f) }, { "Wet_0", (1.40f, 2.02f) },
            { "Wet_1", (1.09f, 1.57f) }, { "Wet_2", (1.64f, 2.36f) }, { "WetFloorSign_01", (0.52f, 0.74f) }, { "wheelchair_01", (0.90f, 1.30f) }, { "wooden_crate_01", (0.29f, 0.41f) },
            { "wooden_crate_02", (0.38f, 0.54f) }, { "wooden_ladder", (1.09f, 1.57f) }, { "wooden_military_crate", (0.38f, 0.54f) }, { "wooden_table_02", (0.75f, 1.09f) }, { "worn_metal_rack", (1.56f, 2.58f) },
        };
        static void Sizes()
        {
            Head("has the wrong size"); var seen = new Dictionary<string, List<P>>(); foreach (var p in all.Where(p => p.prop)) { if (!seen.TryGetValue(p.name, out var l)) seen[p.name] = l = new List<P>(); l.Add(p); }
            foreach (var k in seen.OrderBy(k => k.Key)) { if (!real.TryGetValue(k.Key, out var r)) { log.AppendLine("size " + k.Key + " " + string.Join(" | ", k.Value.Select(p => N(p.box.size)).Distinct().Take(4))); continue; } foreach (var p in k.Value) if (p.box.size.y < r.Item1 || p.box.size.y > r.Item2) Found("SIZE", k.Key + " is " + p.box.size.y.ToString("0.00") + " m high, real ones are " + r.Item1 + " to " + r.Item2 + " at " + N(p.box.center)); }
        }

        /// <summary>Big things nobody may walk through.</summary>
        static void Solids()
        {
            Head("can be walked through"); foreach (var p in all.Where(p => p.prop && p.anchor == "Floor")) { if (Outer(p.box.center) && p.box.center.z < -52) continue; var r = Map.At(p.box.center); float floor = r != null ? r.y : 0; if (p.box.size.y < 0.4f || p.box.min.y > floor + 0.9f || Mathf.Min(p.box.size.x, p.box.size.z) < 0.16f || p.box.size.x * p.box.size.z < 0.05f) continue; var c = p.box.center; if (!Physics.OverlapBox(c, Vector3.Scale(p.box.extents, new Vector3(0.5f, 0.6f, 0.5f)), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore).Any(h => !h.name.StartsWith("Floor") && h.name != "Wall" && h.name != "Walk")) Found("SOLID", p.name + " at " + N(c) + " size " + N(p.box.size)); }
        }

        /// <summary>The ground outside stays outside, and a grown person fits through every doorway.</summary>
        static void Ways()
        {
            Head("is in the way"); foreach (var r in Map.rooms.Where(r => !r.open && r.name != "Throat" && r.y > -0.5f && r.y < 0.5f))
            {
                int wet = 0; Vector3 where = default; for (float x = r.x0 + 0.15f; x < r.x1; x += 0.5f) for (float z = r.z0 + 0.15f; z < r.z1; z += 0.5f) foreach (var h in Physics.RaycastAll(new Vector3(x, 2.6f, z), Vector3.down, 2.57f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name.StartsWith("Floor of the grounds")) { wet++; where = h.point; }
                if (wet > 0) Found("GROUND", "the ground outside comes up in " + r.name + " at " + N(where) + ", " + wet + " places");
            }
            foreach (var g in Shell.gaps.Where(g => g.kind == "door" || g.kind == "staff" || g.kind == "arch" || g.kind == "gate"))
            {
                var over = g.alongX ? Vector3.right : Vector3.forward; var way = g.alongX ? Vector3.forward : Vector3.right; string last = ""; bool free = false; for (float side = 0; side <= g.w / 2 - 0.34f && !free; side += 0.1f) foreach (int s in new[] { 1, -1 })
                {
                    bool ok = true; for (float d = -1f; d <= 1.01f && ok; d += 0.2f) { var at = g.Center + over * side * s + way * d; foreach (var h in Physics.OverlapCapsule(at + Vector3.up * 0.62f, at + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) if (h.GetComponentInParent<Door>() == null && h.GetComponentInParent<Unity.Netcode.NetworkObject>() == null) { ok = false; last = h.name + " at " + N(at); break; } } if (ok) { free = true; break; }
                }
                if (!free) Found("WAY", "nobody fits through the " + g.kind + " at " + N(g.Center) + ", " + last);
            }
        }

        /// <summary>Everything somebody can use has a place to stand from where it is close enough and in plain sight.</summary>
        static void Reach()
        {
            Head("cannot be reached"); var f = Object.FindAnyObjectByType<WalkFloor>(); UnityEngine.AI.NavMesh.RemoveAllNavMeshData(); if (f != null) UnityEngine.AI.NavMesh.AddNavMeshData(f.data); var home = Map.Ground(new Vector3(-8.6f, 0, 0.2f)); int n = 0; var path = new UnityEngine.AI.NavMeshPath();
            foreach (var i in Object.FindObjectsByType<Interactable>(FindObjectsInactive.Include)) { if (i is Item || i is PlayerAvatar || i.transform.root.GetComponentInChildren<Van>() != null && i.GetComponentInParent<Van>() != null) continue; Vector3 at; try { at = i.Point; } catch { continue; } if (at.z < -36.5f || at.magnitude < 0.5f) continue; n++; Try(i.transform.parent != null ? i.transform.parent.name + "/" + i.name : i.name, at, i.Reach, i.transform); }
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include)) if (t.parent != null && t.name.StartsWith(t.parent.name + " ") && t.parent.name.EndsWith("places")) {
                n++; var at = t.position + Vector3.up * 0.06f; int was = bad; Try(t.name, at, Interactable.Range, null); if (bad != was) continue;
                // An item needs room to lie there, and has to be seen from the nearest place to stand.
                foreach (var h in Physics.OverlapSphere(t.position + Vector3.up * 0.17f, 0.11f, 1, QueryTriggerInteraction.Ignore)) { Found("REACH", "no room for an item: " + t.name + " at " + N(at) + ", in " + h.name); break; }
                if (UnityEngine.AI.NavMesh.SamplePosition(Map.Ground(at), out var near, 2f, -1)) { var eye = near.position + Vector3.up * 1.6f; foreach (var h in Physics.RaycastAll(eye, (at - eye).normalized, Vector3.Distance(eye, at) - 0.12f, 1, QueryTriggerInteraction.Ignore)) if (Vector3.Distance(h.point, at) > 0.3f) { Found("REACH", "hidden from the nearest place to stand: " + t.name + " at " + N(at) + ", behind " + h.collider.name); break; } }
            }
            // The whole way a night takes: from the gate and the staff corridor into every room.
            foreach (var (name, at) in Map.rooms.Select(r => (r.name, r.Center)).Concat(new[] { ("the gate", new Vector3(-9, 0, -33)), ("the yard", new Vector3(-14, 0, -26)), ("the staff corridor, south end", new Vector3(-21, 0, -20)), ("the staff corridor, north end", new Vector3(-21, 0, -10)) }))
            {
                n++; if (name == "Throat") continue; bool way = false; foreach (var (x, z) in new[] { (0f, 0f), (1.8f, 0f), (-1.8f, 0f), (0f, 1.8f), (0f, -1.8f) }) { if (way) break; if (UnityEngine.AI.NavMesh.SamplePosition(Map.Ground(at + new Vector3(x, 0, z)), out var g, 2.5f, -1)) { UnityEngine.AI.NavMesh.CalculatePath(g.position, home, -1, path); way = path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete; } } if (way) continue; Found("REACH", "no way from " + name + " to the hall");
            }
            log.AppendLine(n + " things to use");
            void Try(string name, Vector3 at, float reach, Transform own)
            {
                bool near = false, walk = false; for (float r = 0.35f; r < reach; r += 0.25f) for (int a = 0; a < 24; a++)
                {
                    var p = at + Quaternion.Euler(0, a * 15, 0) * Vector3.forward * r; if (!UnityEngine.AI.NavMesh.SamplePosition(new Vector3(p.x, at.y - 0.9f, p.z), out var g, 1.5f, -1)) continue; if (new Vector2(g.position.x - p.x, g.position.z - p.z).magnitude > 0.15f) continue; var eye = g.position + Vector3.up * 1.6f; if (Vector3.Distance(g.position + Vector3.up * 1.2f, at) > reach) continue; near = true;
                    UnityEngine.AI.NavMesh.CalculatePath(g.position, home, -1, path); if (path.status != UnityEngine.AI.NavMeshPathStatus.PathComplete) continue; walk = true;
                    if (Physics.RaycastAll(eye, (at - eye).normalized, Vector3.Distance(eye, at) - 0.12f, 1, QueryTriggerInteraction.Ignore).All(h => own != null && (h.transform.IsChildOf(own) || own.IsChildOf(h.transform)) || Vector3.Distance(h.point, at) < 0.36f)) return;
                }
                Found("REACH", (walk ? "something is in front of it: " : near ? "no way there: " : "no place to stand near: ") + name + " at " + N(at));
            }
        }
    }
}
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>Builds the Costume Works from scratch, so the map can be changed in one place and made again.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Factory
    {
        public const string ScenePath = Art.Root + "/Scenes/Map01_CostumeWorks.unity", LightDir = Art.Root + "/Settings/Light";
        const string PowerOff = "Power off", PowerOn = "Power on";
        static readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
        static void Say(string s) => Debug.Log("[MonsterSuit] " + s + " (" + (clock.ElapsedMilliseconds / 1000f).ToString("0.0") + " s)");

        [MenuItem("Monster Suit/Rebuild the Costume Works")]
        public static void Build()
        {
            clock.Restart(); Setup.Run(); Say("quality levels ready");
            Art.Fresh(); Art.Folder(Art.Root + "/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(scene, ScenePath);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; 
#if !VOLUMETRIC_FOG
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.03f; RenderSettings.fogColor = new Color(0.018f, 0.022f, 0.026f);
#endif
            RenderSettings.skybox = null;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = Dark(); RenderSettings.reflectionIntensity = 1f;
            Art.level = new GameObject("Level").transform; Shell.lamps = Art.Body("Lamps", Art.level);
            Shell.Build(); Furnish.Build(); Say("rooms and furniture"); Art.saved.Clear(); Art.Save("Costume Works", Art.level); var pieces = Art.saved.ToList(); Say("joined");
            Moon(); Fills(); Probes(); Volumes(); Outside.Build(); Say("road, forest and the grounds"); Works.Build(); Works.Sights(pieces); Say("doors, items and people");
            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); Eye(cam); cam.transform.SetPositionAndRotation(new Vector3(-10.8f, 5.6f, 6f), Quaternion.Euler(16, 118, 0));
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene, ScenePath);
            if (!EditorBuildSettings.scenes.Any(s => s.path == ScenePath)) EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets(); Say("map saved"); Interface.Build(); Say("menu and game object");
            Check.Run(); // looks for anything floating, sunken, clipping, hidden or out of scale
        }

        public static void Eye(Camera cam)
        {
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.012f, 0.02f, 0.034f); cam.nearClipPlane = 0.06f; cam.farClipPlane = 80f; cam.fieldOfView = 72f; cam.allowHDR = true;
            var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; d.antialiasingQuality = AntialiasingQuality.High; d.dithering = true; d.stopNaN = true;
        }

        /// <summary>The night sky as a small picture on a cube, for puddles, glass and paint outside. The same colors as in Sky.shader, with the moon as a soft spot.</summary>
        public static Cubemap NightSky()
        {
            string path = Art.Root + "/Prefabs/Night sky.cubemap"; AssetDatabase.DeleteAsset(path); const int n = 64; var c = new Cubemap(n, TextureFormat.RGBAHalf, true) { name = "Night sky" }; var moon = new Vector3(0.334f, 0.454f, 0.826f).normalized;
            foreach (CubemapFace f in System.Enum.GetValues(typeof(CubemapFace)))
            {
                if (f == CubemapFace.Unknown) continue; var px = new Color[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2 - 1, v = 1 - (y + 0.5f) / n * 2; var d = (f switch { CubemapFace.PositiveX => new Vector3(1, v, -u), CubemapFace.NegativeX => new Vector3(-1, v, u), CubemapFace.PositiveY => new Vector3(u, 1, -v), CubemapFace.NegativeY => new Vector3(u, -1, v), CubemapFace.PositiveZ => new Vector3(u, v, 1), _ => new Vector3(-u, v, -1) }).normalized;
                    float up = Mathf.Pow(Mathf.Clamp01(d.y), 0.55f), m = Mathf.Clamp01(Vector3.Dot(d, moon)), cloud = Mathf.PerlinNoise(d.x / (Mathf.Abs(d.y) + 0.3f) * 1.4f + 20, d.z / (Mathf.Abs(d.y) + 0.3f) * 1.4f + 20); var q = Color.Lerp(new Color(0.030f, 0.050f, 0.078f), new Color(0.010f, 0.018f, 0.034f), up) * (0.65f + 0.8f * cloud) + new Color(0.30f, 0.48f, 0.78f) * (Mathf.Pow(m, 60) * 0.35f + Mathf.Pow(m, 8) * 0.05f + Mathf.Pow(m, 900) * 1.6f); if (d.y < 0) q *= Mathf.Lerp(1f, 0.25f, Mathf.Clamp01(-d.y * 4)); q.a = 1; px[y * n + x] = q;
                }
                c.SetPixels(px, f);
            }
            c.SmoothEdges(2); c.Apply(true); c.wrapMode = TextureWrapMode.Clamp; AssetDatabase.CreateAsset(c, path); return c;
        }

        internal static Cubemap Dark()
        {
            string path = Art.Root + "/Prefabs/Dark.cubemap"; Art.Folder(Art.Root + "/Prefabs"); var c = AssetDatabase.LoadAssetAtPath<Cubemap>(path); if (c != null) return c;
            c = new Cubemap(16, TextureFormat.RGBAHalf, false); foreach (CubemapFace f in System.Enum.GetValues(typeof(CubemapFace))) if (f != CubemapFace.Unknown) c.SetPixels(Enumerable.Repeat(f == CubemapFace.PositiveY ? new Color(0.02f, 0.03f, 0.045f) : new Color(0.008f, 0.01f, 0.012f), 256).ToArray(), f);
            c.Apply(); AssetDatabase.CreateAsset(c, path); return c;
        }

        static void Moon()
        {
            var l = new GameObject("Moon").AddComponent<Light>(); l.transform.rotation = Quaternion.Euler(56, 24, 0); l.type = LightType.Directional; l.color = Styles.Moon; l.intensity = 1.35f; l.shadows = LightShadows.Soft; l.lightmapBakeType = LightmapBakeType.Mixed; l.bounceIntensity = 1.6f; l.shadowStrength = 1f; l.shadowBias = 0.25f; l.shadowNormalBias = 0.25f;
            var d = l.gameObject.AddComponent<UniversalAdditionalLightData>(); d.renderingLayers = uint.MaxValue; d.usePipelineSettings = false;
#if VOLUMETRIC_FOG
            d.affectsVolumetricFog = true;
#endif
            RenderSettings.sun = l;
        }

        /// <summary>The soft light between the lamps. It leans to stage blue, so the pools of lamp gold stand out and no wall is ever plain black.</summary>
        static void Fills() { Shell.Fill(false, new Color(0.42f, 0.62f, 0.86f), 0.6f); Shell.Fill(true, new Color(0.6f, 0.74f, 0.92f), 0.55f); }

        /// <summary>Only the light again, on the map as it is: the soft fill, the red lamps, the styles and the bounced light.</summary>
        [MenuItem("Monster Suit/Light the Costume Works again")]
        public static void Relight()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; var scene = EditorSceneManager.OpenScene(ScenePath); foreach (var n in new[] { "Fill power off", "Fill power on" }) { var g = GameObject.Find(n); if (g != null) Object.DestroyImmediate(g); } Fills();
            foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include)) if (l.name == "Emergency lamp") l.bulb.color = Styles.Emergency;
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); Bake(); Shots();
        }

        static void Probes()
        {
            // Bounced light lives in a grid of small probes, finer inside the building.
            var pv = new GameObject("Bounced light").AddComponent<ProbeVolume>(); pv.mode = ProbeVolume.Mode.Local; pv.transform.position = new Vector3(2, 3f, 14); pv.size = new Vector3(50, 13f, 72); pv.fillEmptySpaces = false; pv.overridesSubdivLevels = false;
            foreach (var r in Map.rooms)
            {
                if (r.open && r.name != "Yard" || r.name == "Throat") continue;
                var p = new GameObject("Mirror " + r.name).AddComponent<ReflectionProbe>(); p.transform.position = r.Center + Vector3.up * Mathf.Min(r.h * 0.45f, 2.6f);
                p.mode = ReflectionProbeMode.Custom; p.resolution = 128; p.hdr = true; p.boxProjection = true; p.size = new Vector3(r.x1 - r.x0 + 0.1f, r.h + 0.4f, r.z1 - r.z0 + 0.1f); p.center = r.Center + Vector3.up * r.h / 2 - p.transform.position; p.blendDistance = 0.4f; p.importance = r.index; p.nearClipPlane = 0.1f; p.farClipPlane = 60f; p.clearFlags = ReflectionProbeClearFlags.SolidColor; p.backgroundColor = new Color(0.01f, 0.016f, 0.026f);
                p.gameObject.AddComponent<Mirror>();
            }
        }

        public static void Volumes(bool asTheyAre = false)
        {
            var v = new GameObject("Look").AddComponent<Volume>(); v.isGlobal = true; var looks = Enumerable.Range(0, 4).Select(i => asTheyAre ? Setup.Now(i) : Setup.Look(i)).ToArray(); v.sharedProfile = looks[2]; var book = v.gameObject.AddComponent<LookBook>(); book.profiles = looks; book.style = Styles.Over(v.transform);
        }

        // ---------- baking ----------

        /// <summary>Works out the bounced light twice: with the power off and with the power on. The game fades from one to the other.</summary>
        public static void Bake()
        {
            clock.Restart(); var scene = EditorSceneManager.OpenScene(ScenePath); Art.Folder(LightDir); string guid = AssetDatabase.AssetPathToGUID(ScenePath), path = LightDir + "/Bounce.asset";
            var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(path);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<ProbeVolumeBakingSet>(); typeof(ProbeVolumeBakingSet).GetMethod("SetDefaults", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(set, null); AssetDatabase.CreateAsset(set, path);
                set.TryAddScene(guid); foreach (var old in set.lightingScenarios.ToArray()) if (old != PowerOff) { set.TryAddScenario(PowerOff); set.RemoveScenario(old); } set.TryAddScenario(PowerOn);
            }
            set.minDistanceBetweenProbes = 1f; set.simplificationLevels = 2; EditorUtility.SetDirty(set); AssetDatabase.SaveAssets(); Say("scenarios " + string.Join(", ", set.lightingScenarios) + ", scenes " + set.sceneGUIDs.Count);
            string ls = LightDir + "/Baking.lighting"; var s = AssetDatabase.LoadAssetAtPath<LightingSettings>(ls); if (s == null) { s = new LightingSettings(); AssetDatabase.CreateAsset(s, ls); }
            s.bakedGI = true; s.realtimeGI = false; s.mixedBakeMode = MixedLightingMode.IndirectOnly; s.lightmapper = LightingSettings.Lightmapper.ProgressiveCPU; s.directSampleCount = 16; s.indirectSampleCount = 256; s.environmentSampleCount = 64; s.maxBounces = 4; s.lightProbeSampleCountMultiplier = 2; s.albedoBoost = 1.3f; s.indirectScale = 1f; Lightmapping.lightingSettings = s;
            ProbeReferenceVolume.instance.SetActiveBakingSet(set);
            // Twice: the first time shows which points of light are far too bright, the second time fills them from their neighbours.
            for (int pass = 0; pass < 2; pass++)
            {
                foreach (var on in new[] { false, true })
                {
                    Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff; bool ok = Lightmapping.Bake(); Say("bounced light, power " + (on ? "on" : "off") + ": " + ok + ", has data " + set.HasBakedData(on ? PowerOn : PowerOff));
                }
                int marked = Calm.Mark(set); Say(marked + " points of light too bright"); if (marked == 0) break; EditorSceneManager.MarkSceneDirty(scene);
            }
            foreach (var on in new[] { false, true })
            {
                Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff;
                foreach (var p in Object.FindObjectsByType<ReflectionProbe>(FindObjectsInactive.Exclude))
                {
                    string f = LightDir + "/" + p.name + (on ? " on" : " off") + ".exr"; var mode = p.mode; p.mode = ReflectionProbeMode.Baked; if (!Lightmapping.BakeReflectionProbe(p, f)) Debug.LogWarning("[MonsterSuit] no reflections for " + p.name); p.mode = mode;
                    AssetDatabase.ImportAsset(f); var c = AssetDatabase.LoadAssetAtPath<Cubemap>(f); var m = p.GetComponent<Mirror>(); if (on) m.on = c; else m.off = c; if (!on) p.customBakedTexture = c; EditorUtility.SetDirty(m);
                }
            }
            // Left on "power off", the state a night starts in. It was left on "power on" before, so the editor showed the light of lamps that were off.
            Power(false); ProbeReferenceVolume.instance.lightingScenario = PowerOff; EditorUtility.SetDirty(set); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets(); Say("reflections, saved");
        }

        /// <summary>Shows a power state in the editor, where the lamps do not run.</summary>
        static void Power(bool on)
        {
            foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include))
            {
                bool burns = l.kind == Lamp.Kind.Always || (l.kind == Lamp.Kind.Main) == on; if (l.bulb != null) l.bulb.enabled = burns;
                if (l.glass != null) { var m = l.glass.sharedMaterials; m[l.slot] = burns ? l.on : l.off; l.glass.sharedMaterials = m; }
            }
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) if (l.lightmapBakeType == LightmapBakeType.Baked && l.transform.parent != null && l.transform.parent.name.StartsWith("Fill power")) l.enabled = l.transform.parent.name.EndsWith("on") == on;
            foreach (var p in Object.FindObjectsByType<Mirror>(FindObjectsInactive.Include)) { var c = on ? p.on : p.off; if (c != null) p.GetComponent<ReflectionProbe>().customBakedTexture = c; }
        }

        // ---------- pictures ----------

        static readonly (string, Vector3, Vector3)[] views =
        {
            ("merry", new Vector3(-0.6f, 1.65f, -1.6f), new Vector3(-6, 5, 0)), ("mouth", new Vector3(0.2f, 1.5f, 1.4f), new Vector3(8, 0, 0)), ("foyer", new Vector3(-11.2f, 1.65f, 23.6f), new Vector3(3, 66, 0)), ("theater", new Vector3(-7f, 1.65f, 29.6f), new Vector3(-3, 28, 0)), ("theater_balcony", new Vector3(-8f, 5.65f, 30.6f), new Vector3(12, 32, 0)), ("theater_stage", new Vector3(3f, 2.65f, 47.6f), new Vector3(2, 196, 0)), ("backstage", new Vector3(13.2f, 2.6f, 46.4f), new Vector3(8, 150, 0)), ("backstage_in", new Vector3(16f, 1.65f, 29.7f), new Vector3(3, 20, 0)),
            ("heads", new Vector3(12.9f, 1.7f, 28.2f), new Vector3(5, 140, 0)), ("laundry", new Vector3(-12.8f, 1.65f, 22.4f), new Vector3(4, 282, 0)), ("laundry_lines", new Vector3(-13f, 1.65f, 9.8f), new Vector3(2, 310, 0)), ("film", new Vector3(-13.4f, 5.65f, 10.2f), new Vector3(3, 2, 0)), ("booth", new Vector3(-4.2f, 5.65f, 23.8f), new Vector3(8, 52, 0)), ("cloak", new Vector3(2.8f, 1.65f, 22.4f), new Vector3(3, 104, 0)), ("machines", new Vector3(10.4f, -1.4f, 39f), new Vector3(3, 304, 0)), ("machines_mouth", new Vector3(-2.6f, -1.4f, 42.4f), new Vector3(2, 148, 0)), ("hidden", new Vector3(12.8f, -1.4f, 41f), new Vector3(6, 58, 0)), ("cellar", new Vector3(13f, 1.5f, 31.6f), new Vector3(28, 0, 0)),
            ("out_hill", new Vector3(-23.4f, 1.65f, 16.4f), new Vector3(-6, 306, 0)), ("out_hill2", new Vector3(-28f, 1.65f, 7f), new Vector3(-8, 338, 0)), ("out_lane", new Vector3(-34f, 1.65f, 53.6f), new Vector3(-3, 96, 0)), ("out_cake", new Vector3(28.6f, 1.65f, 24f), new Vector3(-5, 42, 0)), ("out_duck", new Vector3(33f, 1.65f, 20f), new Vector3(-5, 118, 0)), ("out_floats", new Vector3(24f, 1.65f, 45.5f), new Vector3(-3, 128, 0)), ("out_moon", new Vector3(27.6f, 1.65f, 17.5f), new Vector3(-4, 150, 0)), ("out_ravine", new Vector3(-45.6f, 1.65f, 30f), new Vector3(4, 250, 0)), ("out_river", new Vector3(52.6f, 1.65f, 40f), new Vector3(3, 70, 0)), ("out_train", new Vector3(-8f, 1.65f, 52f), new Vector3(-6, 24, 0)), ("out_path_gate", new Vector3(-16f, 1.65f, -42.4f), new Vector3(2, 268, 0)), ("out_path_hole", new Vector3(-30f, 1.65f, -42f), new Vector3(0, 2, 0)), ("out_path", new Vector3(-30f, 3.0f, -16f), new Vector3(0, 0, 0)), ("out_drop", new Vector3(-31f, 3.35f, 0.4f), new Vector3(4, 350, 0)), ("out_wall", new Vector3(-44f, 1.65f, 24f), new Vector3(-6, 92, 0)), ("out_back", new Vector3(20f, 1.65f, 57f), new Vector3(-6, 200, 0)),
            ("hall", new Vector3(-10.4f, 5.7f, 7.6f), new Vector3(24, 128, 0)), ("hall_floor", new Vector3(-9.6f, 1.65f, 1f), new Vector3(2, 96, 0)), ("break", new Vector3(-21.2f, 1.65f, -1.6f), new Vector3(6, 128, 0)), ("clock", new Vector3(-21.4f, 1.65f, 1.4f), new Vector3(3, 92, 0)),
            ("wash", new Vector3(-12.8f, 1.65f, 4.6f), new Vector3(6, 292, 0)), ("store", new Vector3(-7f, 1.65f, 10f), new Vector3(2, 28, 0)), ("fitting", new Vector3(11.2f, 1.65f, 10f), new Vector3(3, 318, 0)), ("dye", new Vector3(13f, 1.7f, -1.8f), new Vector3(4, 36, 0)),
            ("sewing", new Vector3(4.1f, 1.75f, 11.5f), new Vector3(38, 272, 0)), ("sewtop", new Vector3(3.2f, 2.5f, 11.6f), new Vector3(85, 270, 0)), ("boiler", new Vector3(13.2f, 1.65f, -4.4f), new Vector3(4, 138, 0)), ("pattern", new Vector3(3.2f, 1.65f, -9.8f), new Vector3(6, 148, 0)), ("dock", new Vector3(0.6f, 1.65f, -9.8f), new Vector3(2, 226, 0)), ("office", new Vector3(-12.8f, 5.65f, -0.8f), new Vector3(8, 226, 0)),
        };

        static string Arg(string name) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        static float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        public static void Shots()
        {
            clock.Restart(); Setup.Layers(); EditorSceneManager.OpenScene(ScenePath); string dir = Arg("-shotdir") ?? "Shots", only = Arg("-only"); int level = int.Parse(Arg("-level") ?? "2"); Directory.CreateDirectory(dir);
            QualitySettings.SetQualityLevel(System.Array.IndexOf(QualitySettings.names, Setup.names[level]), true); var book = Object.FindAnyObjectByType<LookBook>(); book.GetComponent<Volume>().sharedProfile = book.profiles[level];
            if (only != null && only.Contains("sew")) { var sew = Object.FindAnyObjectByType<SewOrder>(); foreach (var i in new[] { 1, 3, 8 }) sew.onTable[i].SetActive(true); } var cam = Camera.main; var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32); var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false); cam.targetTexture = rt;
            foreach (var on in (Arg("-power") ?? "off,on").Split(',').Select(q => q == "on"))
            {
                Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff; bool settle = true, open = false; var air = Object.FindAnyObjectByType<OpenAir>(FindObjectsInactive.Include); var sun = RenderSettings.sun; float bright = sun.intensity; var high = sun.transform.rotation; if (air != null) air.gameObject.SetActive(false);
                void Sky(bool show) { if (air == null) return; air.gameObject.SetActive(show); RenderSettings.skybox = show ? air.sky : null; OpenAir.Air(show, 0); sun.intensity = show ? OpenAir.moonlight : bright; sun.transform.rotation = show ? OpenAir.moonTurn : high; }
                foreach (var (name, at, turn) in Arg("-look") == null ? views : Arg("-look").Split(';').Select(q => q.Split(',')).Select(q => (q[0], new Vector3(F(q[1]), F(q[2]), F(q[3])), new Vector3(F(q[4]), F(q[5]), 0))).ToArray())
                {
                    if (only != null && !only.Split(',').Contains(name)) continue;
                    bool wide = name.StartsWith("out"); if (wide != open) { open = wide; settle = true; Sky(open); OpenAir.Set(cam, open); } cam.transform.SetPositionAndRotation(at, Quaternion.Euler(turn)); for (int i = 0; i < (open ? settle ? 20 : 5 : settle ? 90 : 14); i++) { if (open && air != null) air.woods.Draw(cam); cam.Render(); } settle = false;
                    RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply(); File.WriteAllBytes(dir + "/" + name + (on ? "_on" : "_off") + ".jpg", tex.EncodeToJPG(90));
                }
            }
            Say("pictures");
        }

        public static void All() { Build(); Bake(); Shots(); }
        public static void Compile() => Say("compiled");
    }
}
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What people wrote before they were gone: complaints, notes to each other, name tags.</summary>
    public static partial class Furnish
    {
        static void Notes()
        {
            using var track_ = Track("note");
            void Note(string name, float x, float y, float z, float yaw, float w = 0.36f, float h = 0.36f, float tilt = 0)
            {
                var q = Quaternion.Euler(0, yaw, tilt); var p = V(x, y, z) - q * Vector3.forward * 0.004f; Beam("paper", p, V(w, h, 0.006f), q, 0); Face(Mat(name), p + q * Vector3.forward * 0.0042f, q * Vector3.left * w, q * Vector3.up * h, p + q * Vector3.forward, 0, true); Ball("hazard red", p + q * V(0, h * 0.44f, 0.008f), V(0.022f, 0.022f, 0.014f), 8, 6, null, q, false, 0);
            }
            Note("Note_Gerald", -21.85f, 1.7f, -3.1f, 90, 0.36f, 0.36f, 3); Note("Note_Count", -20.8f, 1.65f, 2.85f, 180, 0.38f, 0.38f, -2); Note("Note_Schedule", -15.7f, 1.8f, 2.85f, 180, 0.46f, 0.46f, 1); Note("Note_Laugh", -12.15f, 1.65f, 22.6f, 270, 0.38f, 0.38f, -3);
            Note("Note_Refund", -16.6f, 5.7f, -0.15f, 180, 0.38f, 0.38f, 2); Note("Note_Rabbit", -16.05f, 5.62f, -0.15f, 180, 0.38f, 0.38f, -3); Note("Note_Bear", -15.5f, 5.72f, -0.15f, 180, 0.38f, 0.38f, 1); Note("Note_Cast", 21.85f, 1.7f, 38.7f, 270, 0.4f, 0.4f, 2);
            int k = 0; foreach (var n in new[] { "Tag_Gerald", "Tag_Trainee", "Tag_Someone", "Tag_Merry" }) { Note(n, 2.15f, 1.52f - (k % 2) * 0.2f, 20.55f + k * 0.27f, 90, 0.24f, 0.135f, (k * 5) % 7 - 3); k++; }
            Sign("Sign_Things", 3.9f, 1.25f, 28.45f, 90, 0.62f, 0.62f);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;
using static MonsterSuit.EditorTools.Shell;

namespace MonsterSuit.EditorTools
{
    /// <summary>What stands in the rooms where the show was made, and the head everybody meets at.</summary>
    public static partial class Furnish
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Quaternion Turn(float y) => Quaternion.Euler(0, y, 0);

        /// <summary>A stage lamp in a black can, aimed at a point.</summary>
        static Lamp Beamer(Vector3 at, Vector3 aim, Color c, float power, float angle, bool shadow = true, Lamp.Kind kind = Lamp.Kind.Main, float up = 0.24f)
        {
            var d = (aim - at).normalized; up = (Art.Over(at.x, at.z, at.y + 0.15f, at.y + 3f) ?? at.y + up) - at.y + 0.02f; Lathe("black", at - d * 0.26f, d, Line(0, 0.02f, 0, 0.1f, 0.05f, 0.12f, 0.3f, 0.13f, 0.32f, 0.15f, 0.36f, 0.15f), 16); Lathe("black", at + d * 0.1f, -d, Line(0, 0.148f, 0.33f, 0.115f), 16, 0); Tube("iron", new[] { at - d * 0.05f, V(at.x, at.y + up, at.z) }, 0.012f, 6, 0, 0);
            var l = Make("Stage light", at, d, kind, c, power, 13f, angle, shadow, 0, Vector3.zero, new Vector3(0.2f, 0.2f, 0.02f), "lamp on"); l.transform.rotation = Quaternion.LookRotation(d); l.bulb.transform.rotation = l.transform.rotation; l.bulb.transform.position = at + d * 0.14f; return l;
        }

        // ---------- the head in the sewing hall ----------

        /// <summary>Big Merry. Five meters tall, no eyes yet, and his mouth is the way down.</summary>
        static void Merry()
        {
            var c = V(0, 2f, 5f); var size = V(5f, 6f, 3.6f); var q = Turn(180);
            bool Mouth(Vector3 u) => u.z > 0 && Sq(u.x / 0.4f) + Sq((u.y + 0.25f) / 0.25f) < 1; bool Eye(Vector3 u) => u.z > 0 && Sq((Mathf.Abs(u.x) - 0.36f) / 0.17f) + Sq((u.y - 0.42f) / 0.165f) < 1; bool Cut(Vector3 u) => Mouth(u) || Eye(u) || u.y < -0.72f; float Sq(float x) => x * x;
            // Sewn from teddy, see ArtSource/Costume Works/big.py. One unit of it is five meters. His eyes, his nose and his teeth belong to the first order.
            Put("Merry", c, q, Vector3.one * 5f, true, At.Origin);
            // What you see through his mouth: a dark belly, behind the eye sockets and around the way down.
            var belly = c + V(0, -0.6f, 0); var half = V(2.2f, 1.5f, 1.68f); Ball("black", belly, half * 2, 48, 36, u => u.z > 0 && Sq(u.x * half.x / 1.03f) + Sq((u.y * half.y + 0.15f) / 0.78f) < 1, q, true, 0);
            Solid("Merrys sign", V(-2.55f, 0.95f, 3.15f), V(1.4f, 1.9f, 0.14f), Quaternion.Euler(0, 12, 0));
            SolidBall("Merry", c, size, 28, 20, Cut, q); Solid("Rail", V(0, 1.2f, 3.6f), V(1.9f, 1.7f, 0.1f)).gameObject.layer = 2;
            Beamer(V(-3.1f, 5.7f, -0.2f), V(-0.2f, 2.7f, 3.8f), Styles.Lamp, 95, 62, true, Lamp.Kind.Main, 1.2f); Beamer(V(3.3f, 5.7f, -0.1f), V(0.4f, 2.3f, 3.8f), Styles.Lamp, 55, 62, false, Lamp.Kind.Main, 1.2f); Beamer(V(0, 5.9f, 1.1f), V(0, 1.6f, 3.4f), Styles.Emergency, 34, 74, false, Lamp.Kind.Emergency, 1f);
            Glow("Throat glow", V(0, 1.15f, 4.3f), new Color(1f, 0.13f, 0.08f), 1.5f, 4.4f, Lamp.Kind.Always);
        }

        // ---------- the theater ----------

        public static IEnumerable<Vector3> Seats() { foreach (var z in new[] { 32.55f, 33.85f, 35.15f, 36.45f, 37.75f }) foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 6; i++) yield return V(s * (1.45f + i * 0.86f), 0, z); }
        /// <summary>Loose chairs next to the side aisles.</summary>
        public static IEnumerable<Vector3> SideSeats() { foreach (var z in new[] { 32.8f, 34.1f, 35.4f, 36.7f, 38f }) foreach (var s in new[] { -1, 1 }) yield return V(s * 9.6f, 0, z); }
        static void Theater()
        {
            foreach (var p in Seats())
            {
                using (Track("seat")) { foreach (var s in new[] { -1, 1 }) { Beam("bench", p + V(s * 0.4f, 0.32f, -0.02f), V(0.05f, 0.64f, 0.46f)); Beam("bench", p + V(s * 0.4f, 0.66f, 0f), V(0.08f, 0.045f, 0.5f)); } Beam("cloth red", p + V(0, 0.42f, 0.05f), V(0.72f, 0.13f, 0.48f)); Beam("cloth red", p + V(0, 0.78f, -0.2f), V(0.72f, 0.66f, 0.11f), Quaternion.Euler(-9, 0, 0)); Beam("bench", p + V(0, 0.76f, -0.27f), V(0.76f, 0.72f, 0.03f), Quaternion.Euler(-9, 0, 0)); }
            }
            foreach (var z in new[] { 32.55f, 33.85f, 35.15f, 36.45f, 37.75f }) foreach (var s in new[] { -1, 1 }) Solid("Seats", V(s * 3.6f, 0.5f, z - 0.04f), V(5.1f, 1f, 0.55f));
            Beam("cloth red", V(0, 0.006f, 34.9f), V(1.5f, 0.012f, 11.2f), null, 0); foreach (var s in new[] { -1, 1 }) Beam("cloth red", V(s * 7.75f, 0.006f, 34.2f), V(1.9f, 0.012f, 9.8f), null, 0);
            foreach (var x in new[] { -4.4f, 4.4f }) Hang(x, 35.4f, 8f, 3.6f, 30, true, x > 0 ? 0.3f : 0); foreach (var x in new[] { -2.4f, 2.4f }) Hang(x, 30.6f, 3.85f, 1.36f, 8, false, x > 0 ? 0.6f : 0);
            Red(-11.85f, 3.2f, 38.4f, 90, 9); Red(11.35f, 4.4f, 40.85f, 180, 9); Red(-2.2f, 2.9f, 29.15f, 0, 7); Sign("Sign_Exit", -11.83f, 2.62f, 35f, 90, 0.9f, 0.34f);
            foreach (var (n, x, z, yaw) in new[] { ("Poster_Still", -11.84f, 32.9f, 90f), ("Poster_Family", -11.84f, 37f, 90f) }) Sign(n, x, 1.75f, z, yaw, 0.85f, 1.2f);
            foreach (var p in SideSeats()) { P("plastic_monobloc_chair_01", p.x, p.z, p.x < 0 ? 12 : -12); }
            // The balcony, where nobody has sat for a long time.
            foreach (var x in new[] { -8.6f, -7.4f, 3.2f, 4.4f, 5.6f, 7.4f }) P("plastic_monobloc_chair_01", x, 31.1f, x * 7 % 24, 4); P("cardboard_box_01", 8.9f, 29.7f, 20, 4); P("projector_screen", -10.6f, 29.9f, 20, 4); Tubes(6.5f, 6.4f, 30.2f, false, 6, false, 0.5f, Lamp.Kind.Main, 8f); Red(-11.85f, 6.2f, 29.6f, 90, 6);
        }

        static void Stage()
        {
            foreach (var (x, tx) in new[] { (-5f, -2f), (5f, 2f) }) Beamer(V(x, 7.36f, 43.6f), V(tx, 1f, 45.2f), Styles.Lamp, 60, 52); Beamer(V(0, 7.36f, 47.2f), V(0, 1f, 44.4f), new Color(0.42f, 0.6f, 1f), 46, 60, false); Red(-11.85f, 4.4f, 45.4f, 90, 9); Red(11.85f, 4.9f, 45.5f, 270, 6);
            // The stand of the host, in the middle of the front.
            Lathe("iron", V(0, 1, 42f), Vector3.up, Line(0, 0.19f, 0.03f, 0.19f, 0.05f, 0.03f), 20); Tube("chrome", new[] { V(0, 1, 42f), V(0, 2.5f, 42f), V(0, 2.56f, 41.86f) }, 0.012f, 8, 0.04f); Lathe("black", V(0, 2.56f, 41.86f), V(0, 0.5f, -1), Line(0, 0.016f, 0.06f, 0.026f, 0.1f, 0.034f, 0.14f, 0.03f, 0.16f, 0f), 14);
            P("wooden_ladder", 10.6f, 47.95f, 10, 1); P("wooden_crate_01", -10.6f, 48f, 6, 1); P("cardboard_box_01", -9.7f, 48f, 30, 1); P("wooden_military_crate", -10.8f, 44.9f, 88, 1); P("portable_searchlight", -10.8f, 44.9f, 40, 1.47f, 1.6f, false);
        }

        static void Backstage()
        {
            // Dressing tables with lamps around the mirrors.
            foreach (var z in new[] { 31.4f, 33.5f, 35.6f }) { Table(21.42f, z, 1.7f, 0.6f, 0.76f, "wood", false, 90); Beam("wood", V(21.82f, 1.62f, z), V(0.05f, 1.2f, 1.4f)); Face(Mat("mirror"), V(21.79f, 1.62f, z), Vector3.back * 1.16f, Vector3.up * 0.98f, V(21, 1.6f, z), 0); for (int k = 0; k < 4; k++) foreach (var s in new[] { -1, 1 }) Ball("bone", V(21.77f, 1.2f + k * 0.28f, z + s * 0.64f), V(0.07f, 0.07f, 0.07f), 10, 7); P("metal_stool_02", 20.6f, z + 0.1f, z * 40); }
            Head(1, 21.4f, 0.8f, 31.2f, 262); Pile(21.4f, 0.76f, 35.3f, 3, 90, 0.34f); Small("spray_paint_bottles_02", 21.35f, 0.76f, 33.2f, 80); Small("vintage_microwave", 21.4f, 0.76f, 36f, 270, 0.6f);
            // A rail of costumes on wheels.
            foreach (var z in new[] { 38.9f, 41.6f }) { Tube("iron", new[] { V(16.1f, 0.06f, z), V(16.1f, 2.95f, z), V(20.5f, 2.95f, z), V(20.5f, 0.06f, z) }, 0.025f, 8, 0.1f); foreach (var x in new[] { 16.1f, 20.5f }) Beam("iron", V(x, 0.03f, z), V(0.06f, 0.06f, 0.9f)); for (int k = 0; k < 4; k++) Suit(k + (z > 40 ? 1 : 0), 16.8f + k * 1.02f, 0.42f, z, (z > 40 ? 0 : 180) + D(-12, 12), 2.95f); }
            P("wooden_military_crate", 18.6f, 48.2f, 0); P("wooden_crate_01", 17.2f, 48.3f, 8); P("wooden_crate_02", 15.6f, 48f, 85); P("cardboard_box_01", 17.2f, 48.3f, 40, 0.35f); P("ladder_sectioned_01", 12.36f, 39.2f, 90, 0, 1.2f); P("standing_chalkboard_01", 18.9f, 30.2f, 200); P("trashbag", 21.4f, 29.7f, 20); P("tool_cart", 15.1f, 34.8f, 96); P("dressform", 15.2f, 37f, 60);
            Hang(17f, 33.6f, 6f, 2.8f, 22, true); Hang(18.4f, 40.3f, 6f, 2.2f, 16, true, 0.5f); Hang(17f, 45.8f, 6f, 2.8f, 22, true); Red(21.85f, 3.4f, 37.6f, 270, 9); Red(12.15f, 4.4f, 42.2f, 90, 7);
        }

        // ---------- between the old rooms and the theater ----------

        static void Foyer()
        {
            // The ticket counter, a machine that sells nonsense, and popcorn.
            Beam("wall wood", V(0, 0.52f, 26.4f), V(3.4f, 1.04f, 0.7f)); Beam("wood", V(0, 1.07f, 26.4f), V(3.6f, 0.06f, 0.86f)); Solid("Counter", V(0, 0.55f, 26.4f), V(3.5f, 1.1f, 0.8f)); P("CashRegister_01", -0.9f, 26.4f, 180, 1.1f, 0.9f); Small("vintage_telephone_wall_clock", 1.2f, 1.1f, 26.5f, 200); foreach (var x in new[] { -1.72f, 1.72f }) Tube("brass", new[] { V(x, 1.1f, 26.1f), V(x, 2.5f, 26.1f) }, 0.025f, 8); Beam("wood", V(0, 2.6f, 26.1f), V(3.6f, 0.34f, 0.08f));
            using (Track("vending machine")) { Beam("redpaint", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f)); Beam("black", V(3.4f, 1.18f, 28.08f), V(0.78f, 1.1f, 0.03f)); Beam("merry light", V(3.4f, 1.82f, 28.08f), V(0.8f, 0.2f, 0.04f)); Beam("black", V(3.4f, 0.36f, 28.08f), V(0.6f, 0.22f, 0.03f)); for (int r = 0; r < 3; r++) for (int k = 0; k < 4; k++) Beam(new[] { "dye red", "merry light", "dye blue", "bone" }[(r + k) % 4], V(3.13f + k * 0.18f, 0.82f + r * 0.32f, 28.06f), V(0.1f, 0.18f, 0.03f), null, 0); } Solid("Vending machine", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f));
            using (Track("popcorn machine")) { Beam("redpaint", V(-3.4f, 0.45f, 28.4f), V(0.8f, 0.7f, 0.6f)); foreach (var s in new[] { -1, 1 }) foreach (var u in new[] { -1, 1 }) Beam("redpaint", V(-3.4f + s * 0.37f, 1.15f, 28.4f + u * 0.27f), V(0.05f, 0.74f, 0.05f)); Beam("redpaint", V(-3.4f, 1.6f, 28.4f), V(0.86f, 0.2f, 0.66f)); Beam("glass", V(-3.4f, 1.16f, 28.12f), V(0.7f, 0.68f, 0.01f), null, 0); Heap("bone", V(-3.4f, 0.8f, 28.4f), 0.28f, 0.16f, 60, 0.045f, 3); Lathe("steel", V(-3.4f, 1.24f, 28.4f), Vector3.up, Line(0, 0, 0, 0.12f, 0.2f, 0.16f, 0.2f, 0), 16); foreach (var s in new[] { -1, 1 }) { Lathe("iron", V(-3.4f + s * 0.45f, 0.24f, 28.4f), Vector3.right, Line(-0.02f, 0, -0.02f, 0.24f, 0.02f, 0.24f, 0.02f, 0), 20); Beam("iron", V(-3.4f + s * 0.34f, 0.06f, 28.2f), V(0.06f, 0.12f, 0.06f)); } } Solid("Popcorn machine", V(-3.4f, 0.85f, 28.4f), V(0.95f, 1.7f, 0.66f));
            foreach (var x in new[] { -10.4f, -3.6f, 3.6f, 10.3f }) Table(x, 23.5f, 1.8f, 0.42f, 0.46f, "bench", false); foreach (var x in new[] { -7f, 7f }) Beam("cloth red", V(x, 0.006f, 26f), V(1.9f, 0.012f, 5.6f), null, 0);
            foreach (var x in new[] { -1.9f, 1.9f }) { foreach (var z in new[] { 24.2f, 25.6f }) { Lathe("brass", V(x, 0, z), Vector3.up, Line(0, 0.15f, 0.03f, 0.15f, 0.05f, 0.02f, 0.94f, 0.02f, 0.96f, 0.045f, 1.02f, 0f), 16); } var rope = new List<Vector3>(); for (int i = 0; i <= 8; i++) { float u = i / 8f; rope.Add(V(x, 0.92f - 0.22f * Mathf.Sin(u * Mathf.PI), Mathf.Lerp(24.2f, 25.6f, u))); } Tube("cloth red", rope, 0.022f, 7, 0.05f); }
            OnWall("korean_public_payphone_01", -11.84f, 1.4f, 27.6f, 90); foreach (var (n, x, z, yaw) in new[] { ("Poster_Sunday", -9.9f, 28.84f, 180f), ("Poster_Smile", 9.9f, 28.84f, 180f), ("Poster_Still", 10.3f, 23.16f, 0f), ("Poster_Noise", -10.4f, 23.16f, 0f) }) Sign(n, x, 1.95f, z, yaw, 0.85f, 1.2f);
            foreach (var x in new[] { -9.6f, 0f, 9.6f }) Hang(x, x == 0 ? 24.9f : 25.9f, 3.6f, 1.36f, x == 0 ? 11 : 9, x == 0, x > 0 ? 0.5f : 0); Red(-1.2f, 2.9f, 23.15f, 0, 7); Red(11.85f, 2.9f, 27.8f, 270, 6);
        }

        static void Cloak()
        {
            // Coats nobody came back for. The rail with the suits runs right through.
            foreach (var (x, z) in new[] { (3.7f, 19.9f), (3.7f, 21.9f), (10.2f, 21.9f) }) { Tube("iron", new[] { V(x - 1.35f, 0, z), V(x - 1.35f, 1.82f, z), V(x + 1.35f, 1.82f, z), V(x + 1.35f, 0, z) }, 0.02f, 8, 0.08f); for (int k = 0; k < 9; k++) if (z < 21 && (k * 7 + (int)(x + z)) % 5 != 0) Coat(cloths[(k * 3 + (int)z) % 5], V(x - 1.1f + k * 0.27f, 1.8f, z), 90 + D(-12, 12), D(0.85f, 1.15f)); foreach (var s in new[] { -1.35f, 1.35f }) Solid("Rack", V(x + s, 0.9f, z), V(0.08f, 1.8f, 0.3f)); Solid("Coats", V(x, 1.15f, z), V(2.4f, 1.2f, z > 21 ? 0.1f : 0.4f)); }
            Table(10.3f, 19.9f, 2.2f, 0.6f, 0.95f, "wood", true); Small("office_notepads", 10.1f, 0.95f, 19.9f, 4, 0.7f); Pile(10.9f, 0.95f, 19.9f, 2, 0, 0.34f); P("rubber_boots", 4.4f, 21f, 40); P("folding_wooden_stool", 11.42f, 20.8f, 84);
            Hang(4.2f, 20.9f, 4.6f, 1.8f, 11, true); Hang(9.8f, 20.9f, 4.6f, 1.8f, 11, true, 0.7f); Red(11.85f, 3.1f, 21f, 270, 6);
        }
        /// <summary>A coat on a hanger.</summary>
        public static void Coat(string look, Vector3 hook, float yaw, float len)
        { using var track_ = Track("coat");
            var q = Turn(yaw); Tube("iron", new[] { hook + V(0, 0.04f, 0), hook + V(0, -0.1f, 0) }, 0.004f, 5, 0, 0); var top = hook + V(0, -0.12f, 0); Vector3 P(float x, float y, float z) => top + q * V(x, y, z);
            foreach (var s in new[] { -1, 1 }) { var line = new[] { P(0.02f, 0.02f, s * 0.03f), P(0.21f, -0.05f, s * 0.05f), P(0.24f, -len * 0.5f, s * 0.07f), P(0.27f, -len, s * 0.09f) }; var other = new[] { P(-0.02f, 0.02f, s * 0.03f), P(-0.21f, -0.05f, s * 0.05f), P(-0.24f, -len * 0.5f, s * 0.07f), P(-0.27f, -len, s * 0.09f) }; for (int i = 0; i < 3; i++) Quad(look, other[i], line[i], line[i + 1], other[i + 1], q * V(0, 0, s)); foreach (var e in new[] { -1, 1 }) Tube(look, new[] { P(e * 0.2f, -0.06f, 0), P(e * 0.3f, -0.34f, 0.02f), P(e * 0.31f, -0.62f, 0.05f) }, 0.05f, 8, 0.05f); }
        }

        static void Heads()
        {
            foreach (var z in new[] { 17.6f, 21.4f }) { Table(17.6f, z, 3.2f, 1.1f, 0.86f, "wood", true); for (int k = 0; k < 3; k++) Head(k + (z > 20 ? 1 : 0), 16.5f + k * 1.05f, 0.92f, z + D(-0.1f, 0.1f), D(0, 360)); P("metal_stool_01", 16.8f, z - 0.95f, 0); P("metal_stool_03", 18.4f, z + 0.95f, 50); }
            // A whole wall of heads that look at whoever comes in.
            foreach (var y in new[] { 0.3f, 1.3f, 2.3f }) { Beam("wood", V(12.52f, y, 19.1f), V(0.7f, 0.05f, 10f)); for (int k = 0; k < 10; k++) if ((k * 5 + (int)(y * 3)) % 7 != 2) Head(k + (int)y, 12.56f, y + 0.12f, 14.6f + k, 90 + D(-14, 14), 0.88f); } foreach (var z in new[] { 14.12f, 17.1f, 20.1f, 22.1f, 24.08f }) foreach (var x in new[] { 12.2f, 12.84f }) Beam("wood", V(x, 1.5f, z), V(0.07f, 3f, 0.07f)); Solid("Shelf", V(12.52f, 1.5f, 19.1f), V(0.72f, 3f, 10f));
            // A belt that carries heads past the wall and out of sight.
            for (int k = 0; k < 8; k++) { float z = 19.8f + k * 1.1f; Tube("steel", new[] { V(24.44f, 0.72f, z), V(25.36f, 0.72f, z) }, 0.06f, 12, 0); foreach (var x in new[] { 24.44f, 25.36f }) if (k % 2 == 0) { Beam("iron", V(x, 0.36f, z), V(0.06f, 0.72f, 0.06f)); } } Beam("strip", V(24.9f, 0.79f, 23.65f), V(0.74f, 0.02f, 8.1f)); Beam("strip", V(24.9f, 0.655f, 23.65f), V(0.74f, 0.012f, 8.1f)); foreach (var x in new[] { 24.44f, 25.36f }) Beam("yellow", V(x, 0.74f, 23.65f), V(0.05f, 0.16f, 8.2f)); Solid("Belt", V(24.9f, 0.4f, 23.65f), V(1f, 0.8f, 8.2f)); foreach (var z in new[] { 19.72f, 27.58f }) Chute(V(24.9f, 0, z), z < 23 ? 0 : 180, 0.8f);
            // A second one, behind the window to the dye works. Whoever works there sees them pass.
            for (int k = 0; k < 7; k++) { float x = 13.9f + k * 1.13f; Tube("steel", new[] { V(x, 1.245f, 13.32f), V(x, 1.245f, 14.12f) }, 0.055f, 12, 0); if (k % 2 == 0) foreach (var z in new[] { 13.32f, 14.12f }) Beam("iron", V(x, 0.62f, z), V(0.06f, 1.24f, 0.06f)); } Beam("strip", V(17.3f, 1.31f, 13.72f), V(7.6f, 0.02f, 0.62f)); Beam("strip", V(17.3f, 1.185f, 13.72f), V(7.6f, 0.012f, 0.62f)); foreach (var z in new[] { 13.32f, 14.12f }) Beam("yellow", V(17.3f, 1.26f, z), V(7.7f, 0.15f, 0.05f)); Solid("Belt", V(17.3f, 0.68f, 13.72f), V(8.1f, 1.36f, 0.9f)); Tubes(19.75f, 2.95f, 14.3f, false, 3.4f, false, 0.06f, Lamp.Kind.Main, 5.5f); foreach (var x in new[] { 13.46f, 21.14f }) Chute(V(x, 0, 13.72f), x < 17 ? 90 : 270, 1.32f);
            P("drill_press_01", 20.8f, 28f, 180); P("old_drill_press", 21.8f, 28.2f, 170); P("metal_tool_chest", 22.9f, 28.4f, 180); P("Barrel_02", 25.4f, 13.7f, 0); P("barrel_03", 24.7f, 13.8f, 60); P("industrial_storage_cart", 20.6f, 24.6f, 80); Pile(20.4f, 1.3f, 24.6f, 3, 80); foreach (var (x, y, z, s) in new[] { (13.6f, 0.25f, 24f, 0.5f), (13.5f, 0.72f, 24.02f, 0.44f), (14.1f, 0.2f, 24.5f, 0.4f) }) Beam("foam", V(x, y, z), V(s * 1.3f, s, s), Turn(x * 90)); Solid("Foam", V(13.7f, 0.5f, 24.2f), V(1.1f, 1f, 0.9f));
            Hang(17.6f, 19.4f, 5.5f, 2.5f, 24, true); Hang(17f, 25.6f, 5.5f, 2.5f, 20, true, 0.3f); Hang(22.8f, 16.4f, 5.5f, 2.5f, 18, true); Hang(23.3f, 24f, 5.5f, 2.5f, 18, true, 0.8f); Red(25.85f, 3.4f, 15.2f, 270, 9); Red(19f, 3.4f, 28.85f, 180, 8); Sign("Sign_Exit", 25.83f, 2.62f, 17.5f, 270, 0.9f, 0.34f); Sign("Poster_Head", 25.84f, 2.1f, 21.4f, 270, 0.85f, 1.2f);
        }

        /// <summary>The box in which a belt ends. Rubber strips hang in front of it, and nobody has looked behind them.</summary>
        static void Chute(Vector3 at, float yaw, float top) { var q = Turn(yaw); foreach (var s in new[] { -1, 1 }) Beam("panel", at + q * V(s * 0.45f, top + 0.42f, -0.1f), V(0.05f, 0.9f, 0.62f), q); Beam("panel", at + q * V(0, top + 0.88f, -0.1f), V(0.95f, 0.05f, 0.62f), q); Beam("panel", at + q * V(0, top + 0.42f, -0.42f), V(0.95f, 0.95f, 0.04f), q); for (int i = 0; i < 6; i++) Beam("strip", at + q * V(-0.36f + i * 0.144f, top + 0.52f, 0.19f), V(0.13f, 0.68f, 0.008f), q); foreach (var s in new[] { -1, 1 }) Beam("iron", at + q * V(s * 0.45f, top / 2, -0.38f), V(0.06f, top, 0.06f), q); Solid("Chute", at + q * V(0, top + 0.42f, -0.1f), V(0.96f, 0.96f, 0.64f), q); }

        static void Laundry()
        {
            // Three drums, big enough for a costume or for somebody in one.
            foreach (var x in new[] { -20.4f, -17.9f, -15.4f }) using (Track("drum")) { Beam("vat", V(x, 1.15f, 26.15f), V(2.1f, 2.3f, 1.3f)); Beam("iron", V(x, 0.06f, 26.15f), V(2.2f, 0.12f, 1.4f)); Lathe("steel", V(x, 1.15f, 25.46f), Vector3.back, Line(0, 0.86f, 0.06f, 0.86f, 0.1f, 0.8f, 0.1f, 0.66f, 0.05f, 0.62f), 30); Beam("black", V(x + 0.7f, 2.1f, 25.48f), V(0.5f, 0.2f, 0.03f)); Tube("pipe", new[] { V(x - 0.6f, 2.3f, 26.3f), V(x - 0.6f, 3.6f, 26.3f) }, 0.07f, 10, 0); } foreach (var x in new[] { -20.4f, -17.9f, -15.4f }) Solid("Drum", V(x, 1.15f, 26.15f), V(2.1f, 2.3f, 1.4f));
            Table(-17.2f, 19.4f, 3.4f, 1.2f, 0.9f, "wood", true); for (int k = 0; k < 4; k++) Pile(-18.4f + k * 0.8f, 0.9f, 19.4f, 2 + k % 3, D(-8, 8)); P("industrial_storage_cart", -20.6f, 13.2f, 90); Pile(-20.6f, 1.3f, 13.2f, 4, 90); P("industrial_storage_cart", -13.4f, 21.6f, 4); P("plastic_container", -14.1f, 13.4f, 80); Pile(-14.1f, 0.4f, 13.4f, 3, 80, 0.4f); P("all_purpose_cleaner", -19.4f, 25.1f, 0, 0, 1, false); P("WetFloorSign_01", -16.6f, 16.2f, 20); P("cement_bag", -21.3f, 10f, 70); P("cement_bag", -21.3f, 10f, 100, 0.2f);
            // Washing on lines across the south half.
            for (int k = 0; k < 3; k++) { float z = 11.6f + k * 1.7f; Tube("cable", new[] { V(-21.9f, 2.95f, z), V(-15.05f, 2.95f, z) }, 0.007f, 4, 0, 0); for (int j = 0; j < 2; j++) Put("Wet_" + (k + j) % 2, V(-19.2f + j * 2.2f + D(-0.2f, 0.2f), 2.96f, z), Turn(dice.Next(2) * 180), Vector3.one, true, At.Top, cloths[(k * 2 + j) % 5] + " thin"); }
            Tubes(-17.4f, 3.46f, 13.6f, false, 6.5f, true, 0.2f, Lamp.Kind.Main, 3.6f); Hang(-17.2f, 20.6f, 3.6f, 1.36f, 11, true); Tubes(-13.6f, 3.46f, 24.4f, true, 5.5f, false, 0.9f, Lamp.Kind.Main, 3.6f); Red(-21.85f, 2.9f, 21.6f, 90, 7); Red(-14.7f, 2.9f, 9.15f, 0, 5); Sign("Sign_Exit", -21.83f, 2.62f, 16.5f, 90, 0.9f, 0.34f);
        }

        static void Film()
        {
            const float y = 4; foreach (var z in new[] { 14f, 21f }) { P("Shelf_01", -14.7f, z, 90, y); foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, 0f), (1.4f, -0.25f) }) Reel(V(-14.7f, y + h, z + o), 0.15f, Quaternion.Euler(90, 0, 0)); } P("cardboard_box_01", -14.55f, 17.6f, 80, y); P("folding_wooden_stool", -12.5f, 24.4f, 10, y);
            foreach (var (n, z) in new[] { ("Poster_Family", 12.4f), ("Poster_Still", 17.4f), ("Poster_Suit", 22.6f) }) Sign(n, -12.16f, y + 1.75f, z, 270, 0.75f, 1.05f); foreach (var z in new[] { 13f, 21f, 29f }) Tubes(-13.5f, y + 2.8f, z, true, 4.6f, z == 21f, z > 28 ? 0.8f : 0.1f); Red(-14.85f, y + 2.3f, 25.6f, 90, 5);
        }
        /// <summary>A film reel, lying or standing.</summary>
        static void Reel(Vector3 at, float r, Quaternion turn)
        { using var track_ = Track("reel"); var up = turn * Vector3.forward; Lathe("steel", at, up, Line(0, 0.02f, 0, r, 0.004f, r, 0.004f, 0.02f), 22); Lathe("steel", at + up * 0.026f, up, Line(0, 0.02f, 0, r, 0.004f, r, 0.004f, 0.02f), 22); Lathe("black", at, up, Line(0.004f, r * 0.8f, 0.026f, r * 0.8f), 22, 0); }

        static void Booth()
        {
            const float y = 4; Table(0, 27.7f, 1f, 1.1f, 0.86f, "iron", true, 0, y); P("filmstrip_projector_8mm", 0, 27.75f, 0, y + 0.86f, 1.1f, false); foreach (var (x, h) in new[] { (-0.32f, 0.86f), (0.36f, 0.86f) }) Reel(V(x, y + h + 0.002f, 27.35f), 0.17f, Quaternion.Euler(-90, 0, 0));
            P("Shelf_01", 4.7f, 25.2f, 270, y); foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, -0.2f), (0.95f, 0.22f), (1.4f, 0f) }) Reel(V(4.7f, y + h, 25.2f + o), 0.15f, Quaternion.Euler(90, 0, 0)); Table(-3.9f, 24f, 1.7f, 0.7f, 0.76f, "wood", false, 0, y); P("cassette_player", -4.2f, 24f, 170, y + 0.76f, 1, false); P("plastic_monobloc_chair_01", -3.4f, 25.1f, 190, y); P("vintage_radio_transceiver", -3.5f, 24f, 180, y + 0.76f, 0.9f, false); P("wooden_crate_01", 3.9f, 23.5f, 0, y);
            Hang(0.2f, 25.4f, y + 3f, 1.36f, 9, true, 0.2f); Red(4.85f, y + 2.4f, 27.6f, 270, 5); Sign("Poster_Sunday", -4.84f, y + 1.75f, 26.6f, 90, 0.75f, 1.05f);
        }

        // ---------- below ----------

        static void Machines()
        {
            const float y = -3; P("old_military_compressor", 10.6f, 47.6f, 90, y); P("portable_generator", 6.6f, 48.2f, 0, y); P("Barrel_01", -7.3f, 48.4f, 0, y); P("Barrel_02", -6.6f, 48.5f, 40, y); P("wooden_military_crate", -7.6f, 40.2f, 90, y); P("wooden_crate_02", -7.4f, 42.4f, 6, y); P("utility_box_02", 3.4f, 48.6f, 180, y); P("ladder_sectioned_01", -7.72f, 45.4f, 90, y, 1.05f);
            // The wheels that once turned the scenery.
            foreach (var (x, h, r) in new[] { (-3.4f, 1.3f, 0.95f), (-1.75f, 0.9f, 0.6f) }) { var c = V(x, y + h, 48.6f); Lathe("rust", c, Vector3.back, Line(0, 0, 0, r, 0.12f, r, 0.12f, 0), 34); for (int i = 0; i < (int)(r * 26); i++) { var q = Quaternion.Euler(0, 0, i * 360f / (int)(r * 26)); Beam("rust", c + V(0, 0, -0.06f) + q * V(0, r + 0.04f, 0), V(0.1f, 0.1f, 0.11f), q); } Lathe("iron", c, Vector3.back, Line(0, 0, 0, 0.1f, 0.2f, 0.1f, 0.2f, 0), 16); Beam("iron", c + V(0, 0, 0.14f), V(0.16f, 0.16f, 0.32f)); } Solid("Wheels", V(-2.9f, -1.9f, 48.6f), V(3.2f, 2.2f, 0.5f));
            foreach (var (x, z) in new[] { (-4.6f, 43.5f), (3.6f, 43.4f), (8.6f, 43.5f) }) Tubes(x, -0.52f, z, x > 0, 6, x == 3.6f, x > 8 ? 0.9f : 0.2f, Lamp.Kind.Main, -0.3f); Red(-7.85f, -0.95f, 43.8f, 90, 6); Red(11.85f, -0.95f, 41.4f, 270, 6); Red(-2.4f, -0.95f, 38.15f, 0, 5);
            Head(0, 6.2f, y, 39.2f, 200); Head(1, 6.9f, y, 39f, 160); Head(2, 6.6f, y, 39.9f, 220);
            Tubes(13f, -0.5f, 38.95f, false, 4, false, 0.6f, Lamp.Kind.Main, -0.3f); Red(13f, -0.95f, 39.85f, 180, 5);
        }
        static void Hidden()
        {
            const float y = -3; Table(16.2f, 43.6f, 1.7f, 1f, 0.76f, "wood", false, 0, y); P("folding_wooden_stool", 15.9f, 42.6f, 5, y); P("folding_wooden_stool", 16.5f, 44.7f, 185, y); Head(0, 15.9f, y + 0.8f, 43.6f, 170, 0.8f); Cabinet(19.59f, 42f, 270, y); P("Shelf_01", 19.7f, 45f, 270, y); P("throw_pillows_01", 18.6f, 46.4f, 0, y, 1.2f); P("throw_pillows_01", 17.4f, 46.5f, 10, y, 1.2f);
            foreach (var (x, h) in new[] { (14f, 1.7f), (15.1f, 1.8f), (16.3f, 1.65f) }) Sign("Paper_Pattern", x, y + h, 40.15f, 0, 0.8f, 0.6f, false); Hang(16.2f, 43.6f, -0.3f, 1.36f, 5f, true, 0.1f, Lamp.Kind.Always);
        }
        static void Throat() { for (int i = 0; i < 6; i++) Glow("Throat light", Slide.At(5.5f + i * 6.1f, out _) + Vector3.up * 1.2f, i % 2 == 0 ? new Color(1f, 0.2f, 0.12f) : new Color(1f, 0.62f, 0.25f), 1.6f, 5f, Lamp.Kind.Always); }

        static void NewSigns()
        {
            void S(string room, float x, float z, float yaw, float y) => Sign("Room_" + room, x, y, z, yaw, 1.05f, 0.35f);
            S("Foyer", -5.2f, 22.85f, 180, 2.7f); S("Store", -5.2f, 23.15f, 0, 2.7f); S("Theater", -5.2f, 28.85f, 180, 2.7f); S("Foyer", -5.2f, 29.15f, 0, 2.7f); S("Theater", 5.2f, 28.85f, 180, 2.7f); S("Foyer", 5.2f, 29.15f, 0, 2.7f); S("Cloak", 5.2f, 23.15f, 0, 2.7f); S("Foyer", 5.2f, 22.85f, 180, 2.7f); S("Cloak", 5.1f, 18.85f, 180, 2.7f); S("Fitting", 5.1f, 19.15f, 0, 2.7f);
            S("Laundry", -13.4f, 8.85f, 180, 2.6f); S("Wash", -13.4f, 9.15f, 0, 2.6f); S("Foyer", -12.15f, 25f, 270, 2.6f); S("Laundry", -11.85f, 25f, 90, 2.6f); S("Heads", 20.9f, 12.85f, 180, 2.5f); S("Dye", 20.9f, 13.15f, 0, 2.5f); S("Backstage", 14f, 28.85f, 180, 2.6f); S("Heads", 14f, 29.15f, 0, 2.6f); S("Heads", 11.85f, 26f, 270, 2.6f); S("Foyer", 12.15f, 26f, 90, 2.6f);
            S("Stage", 12.15f, 43.6f, 90, 3.2f); S("Backstage", 11.85f, 43.2f, 270, 3.4f); S("Booth", -13.5f, 8.85f, 180, 6.5f); S("Records", -13.5f, 9.15f, 0, 6.5f); S("Booth", -3.5f, 29.15f, 0, 6.5f); S("Machines", 12.15f, 34.4f, 90, 2.1f);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;
using static MonsterSuit.EditorTools.Shell;

namespace MonsterSuit.EditorTools
{
    /// <summary>What stands, hangs and lies in every room. Nothing in here can be picked up; the working parts come from Works.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Furnish
    {
        static System.Random dice;
        static float D(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());
        static string Any(params string[] q) => q[dice.Next(q.Length)];
        static readonly string[] suits = { "SuitGrin", "SuitRabbit", "SuitGoat" };

        /// <summary>A thing on the floor or on a table, with a box to bump into.</summary>
        static Bounds P(string name, float x, float z, float yaw = 0, float y = 0, float scale = 1, bool solid = true, bool shadow = true)
        {
            if (y != 0 && y != 4 && y != 1 && y != -3) y = Rest(name, new Vector3(x, y, z), yaw, scale);
            var b = Put(name, new Vector3(x, y, z), yaw, scale, shadow);
            if (solid) Solid(name, b.center, Vector3.Scale(b.size, new Vector3(0.94f, 1, 0.94f)));
            return b;
        }
        /// <summary>Drawers in an iron frame. The model came without legs that anybody could see.</summary>
        static void Cabinet(float x, float z, float yaw, float y) { P("drawer_cabinet", x, z, yaw, y); var q = Quaternion.Euler(0, yaw, 0); foreach (var a in new[] { -0.545f, 0.545f }) foreach (var b in new[] { -0.21f, 0.21f }) Beam("iron", new Vector3(x, y + 0.93f, z) + q * new Vector3(a, 0, b), new Vector3(0.03f, 1.86f, 0.03f), q); }
        static void Small(string name, float x, float y, float z, float yaw = 0, float scale = 1) => P(name, x, z, yaw, y, scale, false, false);
        static void OnWall(string name, float x, float y, float z, float yaw, float scale = 1) => Put(name, new Vector3(x, y, z), yaw, scale, false, At.Back);

        /// <summary>A printed sign or poster. It looks towards yaw.</summary>
        static void Sign(string name, float x, float y, float z, float yaw, float w, float h, bool board = true)
        {
            var q = Quaternion.Euler(0, yaw, 0); var p = new Vector3(x, y, z); if (board) Beam("iron", p - q * Vector3.forward * 0.008f, new Vector3(w + 0.03f, h + 0.03f, 0.06f), q, 0);
            Face(Mat(name), p + q * Vector3.forward * (board ? 0.026f : 0.008f), q * Vector3.left * w, Vector3.up * h, p + q * Vector3.forward * 0.3f, 0, true);
        }

        static void Table(float x, float z, float w, float d, float h, string top, bool shelf, float yaw = 0, float floor = 0)
        {
            var q = Quaternion.Euler(0, yaw, 0); var c = new Vector3(x, floor, z); Beam(top, c + Vector3.up * (h - 0.03f), new Vector3(w, 0.06f, d), q); Beam("iron", c + Vector3.up * (h - 0.1f), new Vector3(w - 0.12f, 0.08f, d - 0.12f), q);
            foreach (var sx in new[] { -1, 1 }) foreach (var sz in new[] { -1, 1 }) Beam("iron", c + q * new Vector3(sx * (w / 2 - 0.08f), h / 2 - 0.04f, sz * (d / 2 - 0.08f)), new Vector3(0.06f, h - 0.08f, 0.06f), q);
            if (shelf) Beam(top, c + Vector3.up * 0.22f, new Vector3(w - 0.1f, 0.035f, d - 0.1f), q);
            Solid("Table", c + Vector3.up * h / 2, new Vector3(w, h, d), q);
        }

        /// <summary>The outline of a flat metal ring around something round.</summary>
        public static Vector2[] Ring2(float y0, float y1, float inner, float outer) => Line(y0, inner, y0, outer, y1, outer, y1, inner);

        /// <summary>A bolt of cloth lying down.</summary>
        static void Bolt(string look, Vector3 at, float yaw, float len = 1.4f, float r = 0.085f)
        {
            var d = Quaternion.Euler(0, yaw, 0) * Vector3.right * len / 2; Tube(look, new[] { at - d, at + d }, r, 10, 0); Tube("paper", new[] { at - d * 1.06f, at + d * 1.06f }, 0.025f, 6, 0, 0);
            foreach (var s in new[] { -1, 1 }) { var n = d.normalized * s; var b = Vector3.up; var side = Vector3.Cross(b, n); for (int i = 0; i < 5; i++) Face(Mat(look), at + d * s * 1.001f, (Quaternion.AngleAxis(i * 36, n) * side) * r * 1.6f, (Quaternion.AngleAxis(i * 36, n) * b) * r * 1.6f, at, 0); }
        }
        static readonly string[] cloths = { "cloth red", "cloth blue", "cloth green", "cloth white", "cloth gray", "fur brown", "fur gray", "fur black", "hessian" };

        /// <summary>Folded cloth, a soft heap.</summary>
        static void Pile(float x, float y, float z, int n, float yaw, float wide = 0.44f)
        {
            y = Under(new[] { new Vector2(x, z), new Vector2(x + 0.1f, z), new Vector2(x - 0.1f, z), new Vector2(x, z + 0.1f), new Vector2(x, z - 0.1f) }, y + 0.12f, y - 0.3f) ?? y;
            for (int i = 0; i < n; i++) { float h = D(0.035f, 0.06f); Beam(cloths[dice.Next(cloths.Length)], new Vector3(x + D(-0.03f, 0.03f), y + h / 2, z + D(-0.03f, 0.03f)), new Vector3(wide + D(-0.06f, 0.06f), h, D(0.3f, 0.4f)), Quaternion.Euler(0, yaw + D(-9, 9), 0)); y += h; }
        }

        static void Suit(int kind, float x, float y, float z, float yaw, float bar, float? barZ = null) { Solid("Suit", new Vector3(x, y + 1.1f, z), new Vector3(0.6f, 1.9f, 0.42f)); Put(suits[kind % 3] + "_Hung", new Vector3(x, y, z), yaw, 1); Tube("iron", new[] { new Vector3(x, y + 1.62f, z) - Quaternion.Euler(0, yaw, 0) * Vector3.forward * 0.2f, new Vector3(x, bar - 0.12f, barZ ?? z), new Vector3(x, bar, barZ ?? z) }, 0.011f, 5, 0, 0); }
        /// <summary>The empty hook in a row of suits. That is where a player can hang and hide.</summary>
        static void FreeHook(float x, float bar, float z) => Tube("iron", new[] { new Vector3(x, bar, z), new Vector3(x, bar - 0.42f, z), new Vector3(x, bar - 0.52f, z - 0.06f), new Vector3(x, bar - 0.46f, z - 0.12f) }, 0.013f, 7, 0.04f, 0);
        static void Head(int kind, float x, float y, float z, float yaw, float scale = 1) { string name = suits[kind % 3] + "_Head"; var at = new Vector3(x, y, z); if (y != 0) at.y = Rest(name, at, yaw, scale) + 0.006f; var b = Put(name, at, yaw, scale); if (at.y < 1.6f) Solid("Head", b.center, b.size * 0.62f); }
        /// <summary>Holds a pipe on the wall.</summary>
        static void Clamp(Vector3 pipe, Vector3 wall) { var d = wall - pipe; Beam("iron", (pipe + wall) / 2, new Vector3(0.05f, 0.05f, d.magnitude + 0.02f), Quaternion.LookRotation(d), 0); }

        public static void Build()
        {
            dice = new System.Random(31);
            Hall(); BreakRoom(); Clock(); Wash(); Store(); Fitting(); Dye(); Boiler(); Pattern(); Dock(); Office(); Records(); Yard(); RoomSigns(); Dirt(); Entry();
            Merry(); Theater(); Stage(); Backstage(); Foyer(); Heads(); Laundry(); Film(); Booth(); Cloak(); Machines(); Hidden(); Throat(); NewSigns(); Notes();
        }

        static void RoomSigns()
        {
            // Every door says where it leads, on both sides.
            void S(string room, float x, float z, float yaw, float y = 2.6f) => Sign("Room_" + room, x, y, z, yaw, 1.05f, 0.35f);
            S("Hall", -12.15f, 1, 270, 3.02f); S("Break", -17, -0.85f, 0); S("Break", -15.5f, -9.15f, 180); S("Dock", -15.5f, -8.85f, 0); S("Wash", -19, 2.85f, 180); S("Wash", -11.85f, 6, 90); S("Hall", -12.15f, 6, 270);
            S("Store", -1, 8.85f, 180); S("Store", -5.2f, 8.85f, 180); S("Fitting", 7.5f, 8.85f, 180); S("Hall", 7.5f, 9.15f, 0); S("Hall", -1, 9.15f, 0); S("Dye", 11.85f, 0.8f, 270, 3.1f); S("Boiler", 11.85f, -6, 270); S("Hall", 12.15f, -6, 90); S("Dock", -5, -8.85f, 0, 3.25f); S("Hall", -5, -9.15f, 180, 3.25f);
            S("Pattern", 7, -8.85f, 0); S("Hall", 7, -9.15f, 180); S("Dye", 20, -3.15f, 180); S("Boiler", 20, -2.85f, 0); S("Boiler", 11.85f, -13, 270); S("Pattern", 12.15f, -13, 90); S("Dock", 2.15f, -15, 90); S("Pattern", 1.85f, -15, 270); S("Fitting", 1.85f, 15.9f, 270, 2.4f); S("Store", 2.15f, 15.9f, 90, 2.4f); S("Fitting", 12.15f, 9.2f, 90, 2.4f);
            S("Office", -11.85f, -1.2f, 90, 6.5f); S("Records", -11.85f, 4, 90, 6.5f);
            Sign("Sign_Exit", -9, 3.62f, -20.55f, 0, 0.9f, 0.34f);
        }

        // ---------- sewing hall ----------

        static void Station(float x, float z, bool away, int i)
        {
            float s = away ? -1 : 1; P("sewing", x, z, away ? 90 : 270, 0, 1); if (i % 5 != 3) P(i % 2 == 0 ? "metal_stool_02" : "folding_wooden_stool", x + D(-0.15f, 0.15f), z - s * D(0.55f, 0.75f), D(0, 360));
            // The machine stands on one half of the table; only the other half has room.
            float side = away ? 1 : -1; if (i % 4 == 2) Head(i, x + side * 0.42f, 0.88f, z, side * 90 + D(-14, 14)); else if (i % 3 != 1) Pile(x + side * 0.37f, 0.88f, z, 1 + i % 3, D(-6, 6), 0.32f);
        }

        static void Hall()
        {
            int i = 0;
            foreach (var x in new[] { -1.7f, 0.5f, 2.7f, 4.7f }) Station(x, -7.1f, true, i++);
            foreach (var x in new[] { -1.4f, 0.8f, 4.4f, 6.4f, 8.9f }) Station(x, -3.7f, false, i++);
            foreach (var x in new[] { -4.6f, 4.6f, 6.8f }) Station(x, 2.5f, true, i++);
            foreach (var x in new[] { -4.4f, 4.4f, 6.6f }) Station(x, 5f, false, i++);
            foreach (var x in new[] { -0.6f, 3.7f }) Hang(x, -7f, 7.5f, 4.4f, 26, true, x > 3 ? 0.6f : 0);
            foreach (var x in new[] { -0.3f, 5.4f }) Hang(x, -3.6f, 7.5f, 4.4f, 26, true);
            foreach (var x in new[] { -4.4f, 5.7f }) Hang(x, 3.8f, 7.5f, 4.4f, 28, true, x < 0 ? 0.5f : 0);
            Hang(-7f, 1.2f, 7.5f, 3f, 20, true); Hang(9.4f, -1f, 7.5f, 3.2f, 20, true);
            Red(-8f, 3.2f, -8.85f, 0, 9); Red(11.85f, 3.2f, -3.4f, 270, 9); Red(-11.85f, 6.2f, 2, 90, 8); Red(3f, 5.8f, 8.85f, 180, 8);
            // Under the catwalk: finished suits waiting for a buyer, and the cloth store.
            for (int k = 0; k < 5; k++) if (k != 2) Suit(k + 1, 2.1f + k * 0.92f, 0.42f, 8.35f, 180 + D(-14, 14), 2.97f, 8.3f); Tube("iron", new[] { new Vector3(1.4f, 2.95f, 8.3f), new Vector3(6.6f, 2.95f, 8.3f) }, 0.022f, 8);
            FreeHook(3.94f, 2.95f, 8.3f); foreach (var hx in new[] { 1.6f, 6.4f }) Tube("iron", new[] { new Vector3(hx, 2.95f, 8.3f), new Vector3(hx, 3.98f, 8.3f) }, 0.015f, 6);
            P("worn_metal_rack", -10.9f, 4.2f, 90); P("worn_metal_rack", -10.9f, 3.1f, 90); for (int k = 0; k < 8; k++) Bolt(cloths[(k * 5) % 9], new Vector3(-10.9f, 0.518f + (k / 2) * 0.49f, 3.1f + (k % 2) * 1.1f), 90, 0.95f);
            P("industrial_storage_cart", -8.1f, -7.3f, 90); Pile(-8.1f, 1.3f, -7f, 4, 10); P("tool_cart", 9.4f, 1.2f, 20); Head(1, 9.3f, 0.95f, 1.2f, 215); P("industrial_storage_cart", 3.2f, 0.6f, 4);
            P("cardboard_box_01", 10.9f, -8.1f, 10); P("cardboard_box_01", 10.4f, -7.4f, 60); P("trashbag", -2.45f, -8.35f, 40); P("industrial_pastic_container", 11.2f, -4.4f, 5); Pile(11.2f, 0.36f, -4.4f, 3, 5, 0.27f); P("ladder_sectioned_01", -11.73f, 7.9f, 90, 0, 1.2f);
            P("dressform", -8.7f, 7.7f, 30); P("dressform", -9.4f, 7.2f, 80); P("korean_fire_extinguisher_01", -3.2f, -8.6f, 0); P("utility_box_01", 11.6f, 3.4f, 270);
            Sign("Sign_Company", 0, 6.35f, -8.83f, 0, 5.2f, 1.34f); Sign("Poster_Family", 4.6f, 2.1f, -8.84f, 0, 0.85f, 1.2f); Sign("Poster_Noise", -11.84f, 2.85f, 3.6f, 90, 0.8f, 1.13f); Sign("Poster_Still", 11.84f, 2.2f, -8f, 270, 0.8f, 1.13f); OnWall("wall_clock", 0, 5.1f, 8.84f, 180, 2.6f);
            // Pipes and cables high on the walls.
            Tube("pipe", new[] { new Vector3(-11.6f, 7f, -8.6f), new Vector3(11.6f, 7f, -8.6f), new Vector3(11.6f, 7f, 8.6f), new Vector3(-11.6f, 7f, 8.6f) }, 0.1f, 12, 0.35f, 1, true); Tube("rust", new[] { new Vector3(11.68f, 0, -2.6f), new Vector3(11.68f, 6.7f, -2.6f), new Vector3(11.68f, 6.7f, 8.7f) }, 0.055f, 10, 0.2f, 1, true);
            foreach (var a in new[] { -9f, -3f, 3f, 9f }) foreach (var s in new[] { -1, 1 }) Clamp(new Vector3(a, 7, s * 8.6f), new Vector3(a, 7, s * 8.87f)); foreach (var a in new[] { -5f, 0f, 5f }) foreach (var s in new[] { -1, 1 }) Clamp(new Vector3(s * 11.6f, 7, a), new Vector3(s * 11.87f, 7, a));
            for (int k = 0; k < 7; k++) { float x0 = -9 + k * 3; Tube("cable", new[] { new Vector3(x0, 6.35f, -3), new Vector3(x0 + 1, 6.0f, -2.9f), new Vector3(x0 + 2, 6.05f, -2.9f), new Vector3(x0 + 3, 6.35f, -3) }, 0.014f, 5, 0.5f, 0); }
            // On the catwalk.
            P("wooden_crate_01", -11.2f, 7.9f, 12, 4); P("cardboard_box_01", 4f, 8.3f, 30, 4); P("dressform", 2.2f, 8.3f, 200, 4); Tubes(-10.95f, 6.6f, 2.5f, true, 7, false, 0, Lamp.Kind.Main, 7.5f); Tubes(1.5f, 6.6f, 7.9f, false, 7, false, 0.8f, Lamp.Kind.Main, 7.5f);
        }

        // ---------- the west wing ----------

        static void BreakRoom()
        {
            P("wooden_table_02", -18.2f, -5.2f, 0, 0, 1.15f); P("plastic_monobloc_chair_01", -18.5f, -6.1f, 5); P("plastic_monobloc_chair_01", -17.7f, -4.2f, 170); P("plastic_monobloc_chair_01", -19.5f, -5.1f, 75); Small("clipboard", -18.4f, 0.92f, -5.2f, 25); Small("modified_thermos", -17.8f, 0.92f, -5.3f); Small("russian_food_cans_01", -18.1f, 0.92f, -4.95f, 40); Small("vintage_flashlight", -17.9f, 0.92f, -4.98f, 60);
            Table(-19.2f, -8.45f, 1.9f, 0.65f, 0.9f, "wood", true); Small("vintage_microwave", -19.65f, 0.9f, -8.5f, 0, 0.62f); Small("vintage_electric_kettle", -18.95f, 0.9f, -8.4f, 40); Small("russian_food_cans_01", -18.65f, 0.9f, -8.35f, 10, 1.3f); Small("bleach_bottle", -18.45f, 0.9f, -8.6f); P("electric_stove", -17.85f, -8.45f, 0);
            P("CoffeeCart_01", -13.1f, -7.7f, 270, 0, 0.9f); P("Shelf_01", -15.3f, -1.29f, 180); Small("russian_food_cans_01", -15.5f, 1.35f, -1.3f, 70, 1.2f); Small("modified_thermos", -15.05f, 1.35f, -1.3f); Small("oil_tin", -15.55f, 0.95f, -1.3f, 30); Small("stationery_supplies", -15.1f, 0.95f, -1.29f, 0); Table(-21.4f, -2.6f, 0.6f, 1.1f, 0.74f, "wood", false); P("Television_01", -21.4f, -2.6f, 100, 0.74f); P("metal_trash_can", -13.1f, -1.5f, 0, 0, 0.7f); P("trashbag", -12.7f, -8.55f, 0);
            Sign("Board_Night", -21.84f, 1.95f, -4.6f, 90, 1.9f, 1.42f); Sign("Poster_Suit", -20.2f, 1.95f, -1.16f, 180, 0.75f, 1.05f); Sign("Poster_Air", -14.1f, 1.95f, -1.16f, 180, 0.75f, 1.05f); OnWall("wall_clock", -18.6f, 2.6f, -1.16f, 180, 1.2f);
            Tube("iron", new[] { new Vector3(-12.6f, 2.72f, -6.6f), new Vector3(-12.6f, 2.72f, -2f) }, 0.024f, 8); foreach (var z in new[] { -6.5f, -4.3f, -2.1f }) Tube("iron", new[] { new Vector3(-12.6f, 2.72f, z), new Vector3(-12.6f, 3.4f, z) }, 0.015f, 6);
            Hang(-18.1f, -5.1f, 3.4f, 1.36f, 9, true, 0, Lamp.Kind.Always); Tubes(-14.4f, 3.3f, -4.4f, true, 5.5f, false, 0.25f, Lamp.Kind.Always); Glow("Board light", new Vector3(-20.9f, 2.9f, -4.6f), new Color(1f, 0.85f, 0.62f), 0.8f, 4f, Lamp.Kind.Always);
        }

        static void Clock()
        {
            for (int k = 0; k < 3; k++) P("locker", -21.12f + k * 1.36f, -0.58f, 0); P("wheelchair_01", -13.4f, -0.2f, 220); P("korean_fire_extinguisher_01", -14.2f, 2.6f, 180); Table(-15.4f, 2.6f, 1.7f, 0.42f, 0.46f, "bench", false); P("metal_trash_can", -21.2f, 2.13f, 90, 0, 0.75f);
            Beam("wood", new Vector3(-15.5f, 1.55f, -0.8f), new Vector3(1.2f, 0.9f, 0.06f)); for (int k = 0; k < 10; k++) Sign("Card_Time", -15.97f + (k % 5) * 0.23f, 1.75f - (k / 5) * 0.42f, -0.776f, 0, 0.17f, 0.32f, false);
            Sign("Poster_Still", -17.4f, 1.9f, 2.84f, 180, 0.8f, 1.13f); Sign("Poster_Noise", -14f, 1.9f, 2.84f, 180, 0.8f, 1.13f); OnWall("vintage_telephone_wall_clock", -13.9f, 1.55f, -0.84f, 0, 1.1f); OnWall("fire_alarm", -12.6f, 1.5f, 2.84f, 180, 1.4f);
            Tubes(-19.6f, 3.3f, 1f, false, 6, true, 0.3f); Tubes(-14.6f, 3.3f, 1f, false, 6, true, 0); Red(-16.2f, 2.7f, 2.85f, 180, 6);
            Tube("pipe", new[] { new Vector3(-21.8f, 3.15f, 2.6f), new Vector3(-12.2f, 3.15f, 2.6f) }, 0.06f, 10, 0.1f, 0, true); Tube("rust", new[] { new Vector3(-21.8f, 3.2f, 2.42f), new Vector3(-12.2f, 3.2f, 2.42f) }, 0.035f, 8, 0.1f, 0); foreach (var x in new[] { -20.5f, -17.2f, -13.6f }) Clamp(new Vector3(x, 3.19f, 2.39f), new Vector3(x, 3.19f, 2.87f));
        }

        static void Wash()
        {
            // A long trough with taps, mirrors above it, and three stalls.
            Beam("tile", new Vector3(-17.4f, 0.72f, 8.5f), new Vector3(4.4f, 0.34f, 0.6f)); Beam("water", new Vector3(-17.4f, 0.885f, 8.5f), new Vector3(4.2f, 0.012f, 0.44f), null, 0); foreach (var x in new[] { -19.3f, -17.4f, -15.5f }) Beam("tile", new Vector3(x, 0.28f, 8.6f), new Vector3(0.2f, 0.56f, 0.36f)); Solid("Trough", new Vector3(-17.4f, 0.5f, 8.5f), new Vector3(4.4f, 1f, 0.65f));
            for (int k = 0; k < 4; k++) { float x = -19 + k * 1.08f; Tube("chrome", new[] { new Vector3(x, 1.2f, 8.84f), new Vector3(x, 1.2f, 8.6f), new Vector3(x, 1.1f, 8.56f) }, 0.016f, 7, 0.05f, 0); Beam("iron", new Vector3(x, 1.75f, 8.835f), new Vector3(0.64f, 0.84f, 0.02f), null, 0); Face(Mat("mirror"), new Vector3(x, 1.75f, 8.82f), Vector3.right * 0.58f, Vector3.up * 0.78f, new Vector3(x, 1, 8), 0); }
            Tube("pipe", new[] { new Vector3(-19.6f, 1.32f, 8.82f), new Vector3(-15.2f, 1.32f, 8.82f), new Vector3(-15.2f, 3.3f, 8.82f) }, 0.024f, 8, 0.1f, 0);
            for (int k = 0; k < 4; k++) { float z = 3.9f + k * 1.15f; Beam("whitepaint", new Vector3(-21.1f, 1.1f, z), new Vector3(1.5f, 1.9f, 0.04f)); foreach (var fx in new[] { -20.42f, -21.2f }) { Beam("iron", new Vector3(fx, 0.09f, z), new Vector3(0.035f, 0.18f, 0.035f), null, 0); Beam("iron", new Vector3(fx, 0.008f, z), new Vector3(0.09f, 0.016f, 0.09f), null, 0); } Beam("iron", new Vector3(-20.36f, 1.1f, z), new Vector3(0.03f, 1.94f, 0.06f), null, 0); Solid("Stall", new Vector3(-21.1f, 1.1f, z), new Vector3(1.5f, 1.9f, 0.06f)); if (k < 3) { Beam("whitepaint", new Vector3(-20.36f, 1.1f, z + 0.2f), new Vector3(0.04f, 1.9f, 0.36f)); Beam("tile", new Vector3(-21.45f, 0.22f, z + 0.56f), new Vector3(0.5f, 0.44f, 0.36f)); Beam("tile", new Vector3(-21.75f, 0.62f, z + 0.56f), new Vector3(0.18f, 0.5f, 0.44f)); Beam("black", new Vector3(-21.42f, 0.45f, z + 0.56f), new Vector3(0.44f, 0.03f, 0.34f)); } }
            P("locker", -14.2f, 3.55f, 0); P("locker", -15.6f, 3.55f, 0); Table(-15.4f, 5.5f, 1.8f, 0.4f, 0.46f, "bench", false); P("rubber_boots", -16.82f, 3.5f, 0); P("WetFloorSign_01", -17.8f, 5.2f, 30); P("plastic_broom", -14.72f, 8.57f, 180, 0, 1, false); P("dustpan", -14.36f, 8.3f, 40, 0, 1, false); Small("all_purpose_cleaner", -15.6f, 0.9f, 8.55f, 30);
            Tubes(-17.2f, 3.3f, 6.2f, false, 6.5f, true, 1.2f); Red(-12.15f, 2.8f, 4.6f, 270, 5);
        }

        // ---------- north ----------

        static void Store()
        {
            // Racks make narrow lanes. The figures that move stand between them.
            foreach (var (x, z, yaw) in new[] { (-3.4f, 11.6f, 0f), (-0.6f, 11.6f, 0f), (-3.4f, 17.2f, 0f), (-0.6f, 17.2f, 0f), (-10.6f, 11.62f, 90f), (-10.6f, 17f, 90f), (-4.6f, 20.2f, 0f), (-8.8f, 20.2f, 0f), (0.9f, 20.6f, 90f) }) P(Mathf.Abs(x) > 4 && yaw > 0 ? "steel_frame_shelves_03" : "worn_metal_rack", x, z, yaw, 0, yaw == 0 ? 1.15f : 1);
            // The tall heads only fit on top. The small ones look out between the shelves.
            for (int k = 0; k < 6; k++) { float x = new[] { -3.4f, -0.6f, -3.4f, -0.6f, -4.6f, -8.8f }[k], z = new[] { 11.6f, 11.6f, 17.2f, 17.2f, 20.2f, 20.2f }[k]; Head(k % 2 == 0 ? 1 : 0, x + D(-0.08f, 0.08f), 2.2f, z, D(-30, 30) + (k % 2) * 180); Head(k % 2 == 0 ? 0 : 2, x + 0.1f, 1.08f, z, D(-10, 10) + (k % 2) * 180, 0.78f); Pile(x - 0.2f, 0.5f, z, 3 + k % 3, D(-8, 8)); Pile(x + 0.22f, 1.63f, z, 2 + k % 4, D(-8, 8)); Pile(x - 0.25f, 1.63f, z, 1 + k % 3, D(-8, 8)); }
            P("wooden_military_crate", -11.1f, 22.12f, 90); P("wooden_crate_02", -9.8f, 22.2f, 10); P("wooden_crate_01", -9.9f, 22.2f, 20, 0.46f); P("cardboard_box_01", -1.5f, 22.3f, 5); P("cardboard_box_01", -1.4f, 22.2f, 30, 0.34f); P("cardboard_box_01", -2.1f, 22.4f, 80); P("dressform", -11.2f, 14.2f, 90); P("dressform", -11.3f, 15f, 60); P("dressform", 1.2f, 9.8f, 200); P("hand_truck", 1.3f, 17.4f, 250); P("throw_pillows_01", -4.9f, 22.3f, 10, 0, 1.2f);
            // Sheets thrown over something tall.
            foreach (var (x, z, k) in new[] { (-9.2f, 18.6f, 0), (-5.2f, 12.2f, 1), (-2.2f, 21f, 2), (-11.1f, 9.78f, 0) }) { Put("Sheet_" + k, new Vector3(x, 0, z), Quaternion.Euler(0, x * 37, 0), Vector3.one, true, At.Floor, k == 1 ? "cloth gray thin" : "cloth white thin"); Solid("Sheet", new Vector3(x, 1, z), new Vector3(0.7f, 2, 0.6f)); }
            Hang(-8.8f, 12f, 4.6f, 1.7f, 12, true, 0.4f); Hang(-2f, 14.6f, 4.6f, 1.7f, 12, true); Hang(-4.9f, 18.8f, 4.6f, 1.7f, 11, true, 1f); Red(-11.85f, 3f, 19.4f, 90, 7); Red(1.85f, 3.2f, 11.4f, 270, 7);
            Sign("Poster_Sunday", -11.84f, 2.2f, 14.6f, 90, 0.85f, 1.2f);
        }

        static void Fitting()
        {
            // A round stage in front of three tall mirrors, red curtains, and the hooks he uses.
            Tube("wood", new[] { new Vector3(4.2f, 0, 16.4f), new Vector3(4.2f, 0.22f, 16.4f) }, 1.3f, 26, 0); Disc("cloth red", new Vector3(4.2f, 0.222f, 16.4f), 1.28f, 26); Solid("Stage", new Vector3(4.2f, 0.11f, 16.4f), new Vector3(2.1f, 0.22f, 2.1f));
            for (int k = -1; k <= 1; k++) { var q = Quaternion.Euler(0, 180 + k * 32, 0); var p = new Vector3(4.2f + k * 1.15f, 1.3f, 18.35f - Mathf.Abs(k) * 0.32f); Beam("wood", p, new Vector3(1.05f, 2.3f, 0.06f), q); Face(Mat("mirror"), p + q * Vector3.forward * 0.035f, q * Vector3.left * 0.92f, Vector3.up * 2.16f, p + q * Vector3.forward * 0.4f, 0); foreach (var s in new[] { -1, 1 }) Beam("wood", new Vector3(p.x, 0.09f, p.z) + q * new Vector3(s * 0.4f, 0, 0), new Vector3(0.07f, 0.18f, 0.42f), q); Solid("Mirror", p, new Vector3(1.05f, 2.4f, 0.1f), q); }
            void Curtain(Vector3 a, Vector3 b, string look) { int n = Mathf.RoundToInt((b - a).magnitude / 0.14f); for (int i = 0; i < n; i++) { var p0 = Vector3.Lerp(a, b, i / (float)n); var p1 = Vector3.Lerp(a, b, (i + 1) / (float)n); var side = Vector3.Cross(Vector3.up, (b - a).normalized) * 0.07f; p0 += side * (i % 2 == 0 ? 1 : -1); p1 += side * (i % 2 == 0 ? -1 : 1); var c = (p0 + p1) / 2; Face(Mat(look), c + Vector3.up * 1.45f, p1 - p0, Vector3.up * 2.9f, c, 2); Face(Mat(look), c + Vector3.up * 1.45f, p0 - p1, Vector3.up * 2.9f, c, 0); } Tube("brass", new[] { a + Vector3.up * 2.93f, b + Vector3.up * 2.93f }, 0.02f, 7); }
            Curtain(new Vector3(2.3f, 0, 18.7f), new Vector3(3.5f, 0, 18.7f), "cloth red"); Curtain(new Vector3(8.5f, 0, 18.7f), new Vector3(11.7f, 0, 18.7f), "cloth red"); Curtain(new Vector3(2.35f, 0, 16.6f), new Vector3(2.35f, 0, 18.7f), "cloth red");
            Tube("iron", new[] { new Vector3(8.2f, 2.72f, 17.4f), new Vector3(11.6f, 2.72f, 17.4f) }, 0.035f, 9); foreach (var x in new[] { 8.4f, 11.4f }) Tube("iron", new[] { new Vector3(x, 2.72f, 17.4f), new Vector3(x, 4.6f, 17.4f) }, 0.025f, 7);
            P("sewing", 3f, 11.6f, 0, 0, 1); P("metal_stool_02", 3.7f, 11.7f, 10); P("dressform", 3.1f, 13f, 60); P("tool_cart", 10.9f, 13.6f, 90); Small("medical_box", 10.9f, 0.95f, 13.4f, 100); Small("pliers", 10.7f, 0.95f, 13.9f, 40); Small("measuring_tape_01", 11.1f, 0.95f, 14f, 10); P("wheelchair_01", 9.6f, 15.6f, 200); P("Shelf_01", 11.71f, 15.8f, 270); for (int k = 0; k < 4; k++) Bolt(cloths[k * 2], new Vector3(4.7f + k * 0.21f, 0.09f, 9.45f), 90, 0.9f);
            Head(0, 11.3f, 0, 14.8f, 250); Hang(4.2f, 16f, 4.6f, 1.6f, 14, true); Hang(3.25f, 11.6f, 4.6f, 2.3f, 6, false); Hang(9.8f, 12.2f, 4.6f, 1.7f, 10, true, 0.7f); Tube("cable", new[] { new Vector3(9.8f, 4.6f, 15f), new Vector3(9.8f, 3.02f, 15f) }, 0.012f, 6, 0, 0); Lathe("black", new Vector3(9.8f, 2.94f, 15f), Vector3.up, Line(0, 0, 0, 0.026f, 0.09f, 0.026f, 0.11f, 0), 12, 0); Lathe("lamp on", new Vector3(9.8f, 2.83f, 15f), Vector3.up, Line(0, 0, 0.012f, 0.03f, 0.045f, 0.042f, 0.08f, 0.034f, 0.12f, 0.016f), 14, 0); Glow("Hook light", new Vector3(9.8f, 2.8f, 15f), new Color(1f, 0.74f, 0.46f), 5f, 6.5f, Lamp.Kind.Always); Red(9.9f, 3.4f, 18.85f, 180, 8);
            Sign("Poster_Suit", 10.2f, 2f, 9.16f, 0, 0.85f, 1.2f); Sign("Poster_Smile", 5.4f, 2f, 9.16f, 0, 0.85f, 1.2f);
        }

        // ---------- east ----------

        public static readonly (float, float, string)[] vats = { (15f, 3.2f, "red"), (15f, 7.8f, "blue"), (23.4f, 3.2f, "yellow"), (23.4f, 7.8f, "green") };
        static void Dye()
        {
            foreach (var (x, z, c) in vats)
            {
                var p = new Vector3(x, 0, z); Tube("vat", new[] { p, p + Vector3.up * 1.05f }, 1.25f, 28, 0); for (int s = 0; s < 14; s++) { var q = Quaternion.Euler(0, s * 360f / 14, 0); Beam("rust", p + q * new Vector3(0, 0.52f, 1.265f), new Vector3(0.05f, 1.02f, 0.03f), q, 0); } Lathe("rust", p, Vector3.up, Line(1.02f, 1.24f, 1.02f, 1.31f, 1.1f, 1.31f), 28, 0); Lathe("rust", p, Vector3.up, Line(0.42f, 1.24f, 0.42f, 1.28f, 0.48f, 1.28f, 0.48f, 1.24f), 28, 0); Disc("dye " + c, p + Vector3.up * 0.93f, 1.24f, 28, 0); Disc("rust", p + Vector3.up * 1.1f, 1.31f, 28, 0);
                Disc("dye " + c, p + Vector3.up * 1.104f, 1.18f, 28, 0); foreach (var a in new[] { 0f, 90f, 45f, 135f }) Solid("Vat", p + Vector3.up * 0.55f, new Vector3(2.36f, 1.1f, 1.05f), Quaternion.Euler(0, a, 0));
                float wall = x < 19 ? 12.35f : 25.65f; Tube("pipe", new[] { new Vector3(wall, 3.4f, z), new Vector3(wall + (x < 19 ? 1.4f : -1.4f), 3.4f, z), new Vector3(wall + (x < 19 ? 1.4f : -1.4f), 1.5f, z) }, 0.07f, 10, 0.3f, 1, true);
            }
            foreach (var x in new[] { 12.35f, 25.65f }) Tube("pipe", new[] { new Vector3(x, 3.4f, x < 19 ? 1.6f : -2.7f), new Vector3(x, 3.4f, 12.8f), new Vector3(x, 0, 12.8f) }, 0.09f, 11, 0.3f, 1, true);
            // Cloth drying high under the roof.
            for (int k = 0; k < 7; k++) { float z = 1.4f + k * 1.6f, x0 = k % 2 == 0 ? 20.6f : 16.2f; Tube("cable", new[] { new Vector3(12.1f, 4.7f, z), new Vector3(25.9f, 4.7f, z) }, 0.008f, 4, 0, 0); for (int j = 0; j < 2; j++) { float wx = x0 + j * 1.9f + D(-0.3f, 0.3f); foreach (var s in new[] { -0.24f, 0.24f }) Beam("wood", new Vector3(wx + s, 4.69f, z), new Vector3(0.022f, 0.1f, 0.1f), null, 0); Put("Wet_" + (k + j) % 3, new Vector3(wx, 4.71f, z), Quaternion.Euler(0, dice.Next(2) * 180, 0), Vector3.one, true, At.Top, cloths[(k * 3 + j) % 5] + " thin"); if ((k + j) % 3 == 2) Beam("wood", new Vector3(wx, 4.7f, z), new Vector3(0.84f, 0.03f, 0.17f), null, 0); } }
            P("Barrel_01", 13f, 11.9f, 0); P("Barrel_02", 13.7f, 12.3f, 50); P("barrel_03", 25.2f, 11.8f, 20); P("barrel_03", 24.5f, 12.3f, 80); P("Barrel_01", 25.2f, 0.3f, 80); P("plastic_container", 21.2f, 12.4f, 10); P("plastic_jerrycan", 20.4f, 12.5f, 30); P("steel_frame_shelves_02", 17.2f, 12.5f, 180); P("steel_frame_shelves_02", 17.9f, 12.5f, 180); foreach (var k in new[] { 0, 1, 2, 3 }) { Small("plastic_jerrycan", 17.2f + (k % 2) * 0.7f, 0.67f + (k / 2) * 0.51f, 12.5f, k * 70, 0.8f); }
            P("utility_box_02", 25.6f, -1.8f, 270); Put("garden_hose_wall_mounted_01", new Vector3(13.4f, 1.53f, -2.85f), 0, 1.2f, true, At.Back); P("wooden_ladder", 21.4f, 9.4f, 50); P("rubber_boots", 14.2f, -2.4f, 10); P("metal_trash_can", 16.2f, -2.4f, 5, 0, 0.8f); P("WetFloorSign_01", 17.4f, 5.4f, 70);
            Hang(15.2f, 5.5f, 6f, 2.4f, 18, true); Hang(23f, 5.5f, 6f, 2.4f, 18, true, 0.6f); Hang(19f, 0.8f, 6f, 2.2f, 15, true); Hang(19f, 10.6f, 6f, 2.2f, 14, true, 1.1f); Red(25.85f, 3.8f, 5.5f, 270, 9); Red(16.4f, 3.6f, -2.85f, 0, 8); Sign("Poster_Air", 17.9f, 2f, -2.84f, 0, 0.85f, 1.2f);
        }

        static void Boiler()
        {
            Kettle(); Pumps();
            Glow("Fire", new Vector3(21.2f, 0.9f, -10.6f), new Color(1f, 0.42f, 0.12f), 7, 8, Lamp.Kind.Always);
            Tube("rust", new[] { new Vector3(24.9f, 2.3f, -10.6f), new Vector3(24.9f, 5f, -10.6f) }, 0.32f, 20, 0, 1, true); Tube("pipe", new[] { new Vector3(23.4f, 2.8f, -10.6f), new Vector3(23.4f, 3.9f, -10.6f), new Vector3(23.4f, 3.9f, -9f), new Vector3(12.4f, 3.9f, -9f) }, 0.13f, 14, 0.4f, 1, true); Tube("pipe", new[] { new Vector3(25.5f, 0, -4f), new Vector3(25.5f, 4.3f, -4f), new Vector3(12.4f, 4.3f, -4f) }, 0.09f, 11, 0.3f, 1, true); Tube("rust", new[] { new Vector3(25.6f, 0, -4.4f), new Vector3(25.6f, 4.1f, -4.4f), new Vector3(12.4f, 4.1f, -4.4f) }, 0.05f, 9, 0.25f, 1, true);
            P("utility_box_02", 14.6f, -16.5f, 0); P("utility_box_01", 13.7f, -16.5f, 0); P("utility_box_02", 18.2f, -16.5f, 0); P("portable_generator", 20.4f, -15.9f, 90); P("old_military_compressor", 25f, -15.2f, 180); P("Barrel_01", 12.8f, -9.2f, 0); P("barrel_03", 12.9f, -10f, 30); P("propane_tank", 24.6f, -6.2f, 0); P("small_lpg_tank", 25.2f, -6.5f, 40); P("cement_bag", 17.6f, -4f, 80); P("cement_bag", 17.62f, -4.02f, 88, 0.18f); P("cement_bag", 18.5f, -3.9f, 90); P("tool_cart", 13f, -7.6f, 90); Small("pipe_wrench", 13f, 0.97f, -7.5f, 20); Small("oil_tin", 12.9f, 0.97f, -7.9f, 60); Small("small_oil_can_01", 13.1f, 0.97f, -7.2f, 200); P("metal_tool_chest", 19.3f, -16.55f, 0); P("ladder_sectioned_01", 25.7f, -8f, 270, 0, 1.3f); P("metal_jerrycan", 21.4f, -16.4f, 10); P("metal_jerrycan", 21.8f, -16.5f, 25);
            for (int k = 0; k < 9; k++) { float x = 14f + k * 0.5f; Tube("cable", new[] { new Vector3(x, 1.1f, -16.834f), new Vector3(x, 4.7f - k * 0.05f, -16.834f), new Vector3(12.3f, 4.7f - k * 0.05f, -16.834f) }, 0.018f, 5, 0.12f, 0); }
            Hang(16.5f, -14f, 5f, 1.9f, 14, true); Hang(17f, -7.2f, 5f, 1.9f, 13, true, 0.5f); Tubes(20f, 4.4f, -13f, true, 6, false, 0, Lamp.Kind.Main, 5); Red(12.15f, 3.2f, -15.4f, 90, 9); Red(20f, 3.4f, -3.15f, 180, 8); Sign("Poster_Head", 16.6f, 2f, -3.16f, 180, 0.85f, 1.2f);
        }

        /// <summary>The boiler with its furnace. The open fire door looks west, into the room.</summary>
        static void Kettle()
        {
            const float X = 22f, Y = 1.46f, Z = -10.6f; var west = Vector3.left; var east = Vector3.right; var mid = new Vector3(X, Y, Z); var fire = new Vector3(X, 0.95f, Z);
            Beam("wall old brick", new Vector3(23.8f, 0.15f, Z), new Vector3(3.9f, 0.3f, 2.1f)); foreach (var x in new[] { 22.7f, 24.8f }) { Beam("iron", new Vector3(x, 0.42f, Z), new Vector3(0.3f, 0.26f, 1.75f)); Beam("iron", new Vector3(x, 0.62f, Z + 0.74f), new Vector3(0.24f, 0.4f, 0.22f)); Beam("iron", new Vector3(x, 0.62f, Z - 0.74f), new Vector3(0.24f, 0.4f, 0.22f)); }
            Lathe("pipe", mid, east, Line(0.03f, 0.98f, 3.3f, 0.98f, 3.42f, 0.93f, 3.52f, 0.78f, 3.58f, 0.45f, 3.6f, 0), 40);
            foreach (var x in new[] { 1.05f, 2.15f, 3.2f }) { Lathe("rust", mid, east, Line(x - 0.07f, 0.98f, x - 0.07f, 1.0f, x + 0.07f, 1.0f, x + 0.07f, 0.98f), 40); foreach (var o in new[] { -0.035f, 0.035f }) Rivets("rust", mid + east * (x + o), east, east, 0.998f, 36, 0.016f, false); }
            // The front plate with the hole of the fire, and the glow behind it.
            Holed("iron", mid + west * 0.05f, west, 1.06f, fire + west * 0.05f, 0.33f); Lathe("iron", mid, east, Line(-0.05f, 1.06f, 0.05f, 1.06f, 0.05f, 0.98f), 40); Rivets("iron", mid + west * 0.05f, east, west, 1.0f, 32, 0.02f, true);
            Lathe("iron", fire, west, Line(0.05f, 0.42f, 0.1f, 0.42f, 0.12f, 0.4f, 0.12f, 0.33f, 0.05f, 0.33f), 28); Lathe("soot", fire, west, Line(-0.8f, 0.33f, 0.06f, 0.33f).Reverse().ToArray(), 24, 0); Lathe("ember", fire, west, Line(-0.8f, 0.33f, -0.78f, 0.2f, -0.76f, 0), 20, 0); Heap("coal", fire + new Vector3(0.4f, -0.3f, 0), 0.3f, 0.12f, 40, 0.07f, 5); Heap("ember", fire + new Vector3(0.42f, -0.27f, 0), 0.26f, 0.1f, 14, 0.055f, 8);
            for (int k = -3; k <= 3; k++) Tube("iron", new[] { fire + new Vector3(0.02f, -0.24f, k * 0.075f), fire + new Vector3(0.75f, -0.24f, k * 0.075f) }, 0.014f, 6, 0);
            // The fire door stands open.
            float open = 118f * Mathf.Deg2Rad; var hinge = fire + new Vector3(-0.12f, 0, 0.42f); var door = hinge + new Vector3(-Mathf.Sin(open), 0, -Mathf.Cos(open)) * 0.42f; var face = new Vector3(-Mathf.Cos(open), 0, Mathf.Sin(open)); Lathe("iron", door, face, Line(-0.035f, 0, -0.035f, 0.35f, 0, 0.4f, 0.03f, 0.4f, 0.045f, 0.37f, 0.045f, 0.12f, 0.07f, 0.1f, 0.07f, 0), 28); Rivets("iron", door + face * 0.04f, face, face, 0.31f, 14, 0.016f, true); Tube("iron", new[] { hinge + Vector3.down * 0.22f, hinge + Vector3.up * 0.22f }, 0.03f, 10, 0);
            // Two small doors for the soot, closed with a bar and a hand nut.
            foreach (var z in new[] { -0.36f, 0.36f })
            {
                var c = new Vector3(X - 0.05f, 2.02f, Z + z); Lathe("iron", c, west, Line(0, 0.25f, 0.03f, 0.25f, 0.045f, 0.235f, 0.06f, 0.1f, 0.065f, 0), 24); Rivets("iron", c + west * 0.035f, west, west, 0.215f, 10, 0.012f, true); Beam("rust", c + west * 0.085f, new Vector3(0.035f, 0.06f, 0.56f), Quaternion.Euler(z > 0 ? 25 : -25, 0, 0)); Wheel("rust", c + west * 0.14f, west, 0.085f); Tube("rust", new[] { c + west * 0.06f, c + west * 0.14f }, 0.014f, 7, 0, 0);
            }
            // Pressure dial, water glasses and the valves around them.
            var dial = new Vector3(X - 0.05f, 1.55f, Z); Tube("brass", new[] { dial, dial + west * 0.07f }, 0.022f, 10, 0); dial += west * 0.07f; Lathe("brass", dial, west, Line(0, 0, 0, 0.15f, 0.05f, 0.15f, 0.062f, 0.142f, 0.062f, 0.126f, 0.042f, 0.126f), 28); Lathe("whitepaint", dial, west, Line(0.04f, 0.127f, 0.0401f, 0), 28, 0); for (int k = 0; k < 11; k++) { float a = (130 - k * 26) * Mathf.Deg2Rad; var r = new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)); Beam(k > 8 ? "hazard red" : "black", dial + west * 0.041f + r * 0.103f, new Vector3(0.002f, 0.022f, k % 5 == 0 ? 0.008f : 0.004f), Quaternion.Euler(a * Mathf.Rad2Deg, 0, 0), 0); } Beam("black", dial + west * 0.044f + Quaternion.Euler(-26, 0, 0) * Vector3.up * 0.035f, new Vector3(0.003f, 0.1f, 0.006f), Quaternion.Euler(-26, 0, 0), 0); Lathe("brass", dial, west, Line(0.041f, 0.012f, 0.05f, 0.011f, 0.052f, 0), 10, 0);
            foreach (var z in new[] { -0.68f, 0.68f }) { var g = new Vector3(X - 0.16f, 1.4f, Z + z); Tube("chrome", new[] { g + Vector3.down * 0.17f, g + Vector3.up * 0.17f }, 0.014f, 8, 0); foreach (var y in new[] { -0.19f, 0.19f }) { Tube("brass", new[] { g + new Vector3(0.12f, y, 0), g + new Vector3(-0.045f, y, 0) }, 0.02f, 8, 0); Tube("brass", new[] { g + new Vector3(0, y - 0.035f, 0), g + new Vector3(0, y + 0.035f, 0) }, 0.026f, 8, 0); Beam("brass", g + new Vector3(-0.055f, y, 0), new Vector3(0.012f, 0.07f, 0.02f), Quaternion.Euler(20, 0, 0), 0); } }
            // The dome for the steam, a safety valve and the main valve on top.
            Lathe("pipe", new Vector3(23.4f, 2.36f, Z), Vector3.up, Line(0, 0.42f, 0.08f, 0.42f, 0.08f, 0.33f, 0.34f, 0.33f, 0.44f, 0.28f, 0.49f, 0.18f, 0.51f, 0), 28); Rivets("pipe", new Vector3(23.4f, 2.44f, Z), Vector3.up, Vector3.up, 0.375f, 16, 0.016f, true); Lathe("brass", new Vector3(22.6f, 2.4f, Z), Vector3.up, Line(0, 0.09f, 0.05f, 0.09f, 0.05f, 0.05f, 0.18f, 0.05f, 0.2f, 0.075f, 0.32f, 0.075f, 0.35f, 0.05f, 0.4f, 0), 16); Beam("rust", new Vector3(22.78f, 2.7f, Z), new Vector3(0.45f, 0.025f, 0.04f)); Lathe("iron", new Vector3(24.9f, 2.28f, Z), Vector3.up, Line(0, 0.5f, 0.09f, 0.5f, 0.1f, 0.34f), 24); Wheel("rust", new Vector3(23.4f, 3.3f, Z + 0.32f), Vector3.forward, 0.16f); Tube("iron", new[] { new Vector3(23.4f, 3.3f, Z), new Vector3(23.4f, 3.3f, Z + 0.33f) }, 0.025f, 8, 0); Lathe("iron", new Vector3(23.4f, 3.14f, Z), Vector3.up, Line(0, 0.13f, 0, 0.2f, 0.05f, 0.2f, 0.07f, 0.17f, 0.25f, 0.17f, 0.27f, 0.2f, 0.32f, 0.2f, 0.32f, 0.13f), 18);
            // Feed pipes along the side, and coal.
            Tube("rust", new[] { new Vector3(25.3f, 0, -9.35f), new Vector3(25.3f, 1.15f, -9.35f), new Vector3(22.35f, 1.15f, -9.35f), new Vector3(22.35f, 1.15f, -9.7f) }, 0.035f, 10, 0.12f, 1, true); Wheel("brass", new Vector3(23.6f, 1.36f, -9.35f), Vector3.up, 0.08f); Tube("brass", new[] { new Vector3(23.6f, 1.12f, -9.35f), new Vector3(23.6f, 1.36f, -9.35f) }, 0.02f, 8, 0); Lathe("brass", new Vector3(23.5f, 1.15f, -9.35f), east, Line(0, 0.036f, 0, 0.055f, 0.2f, 0.055f, 0.2f, 0.036f), 12, 0);
            Heap("coal", new Vector3(22.7f, 0, -14.1f), 0.9f, 0.48f, 210, 0.13f, 3); Solid("Coal", new Vector3(22.7f, 0.25f, -14.1f), new Vector3(1.4f, 0.5f, 1.4f)); Tube("wood", new[] { new Vector3(22.35f, 0.42f, -13.75f), new Vector3(21.95f, 1.4f, -13.25f) }, 0.018f, 8, 0); Beam("iron", new Vector3(22.42f, 0.27f, -13.83f), new Vector3(0.24f, 0.32f, 0.012f), Quaternion.Euler(-24, 38, 0)); Solid("Boiler", new Vector3(23.8f, 1.2f, Z), new Vector3(3.9f, 2.4f, 2.1f));
            // The water tank in the corner.
            var tank = new Vector3(24.6f, 0, -4.6f); Lathe("rust", tank, Vector3.up, Line(0.12f, 0, 0.12f, 0.6f, 2.35f, 0.6f, 2.5f, 0.52f, 2.56f, 0.3f, 2.58f, 0), 28); foreach (var y in new[] { 0.6f, 1.25f, 1.9f }) Lathe("rust", tank, Vector3.up, Line(y, 0.6f, y, 0.62f, y + 0.08f, 0.62f, y + 0.08f, 0.6f), 28); for (int k = 0; k < 3; k++) Beam("iron", tank + Quaternion.Euler(0, k * 120, 0) * new Vector3(0, 0.07f, 0.5f), new Vector3(0.12f, 0.16f, 0.12f), Quaternion.Euler(0, k * 120, 0)); Solid("Tank", tank + Vector3.up * 1.25f, new Vector3(1.15f, 2.5f, 1.15f));
        }

        static void Wheel(string look, Vector3 at, Vector3 axis, float radius)
        {
            float t = radius * 0.11f; Lathe(look, at, axis, Enumerable.Range(0, 9).Select(k => new Vector2(-Mathf.Cos(k * Mathf.PI / 4) * t, radius + Mathf.Sin(k * Mathf.PI / 4) * t)).ToArray(), 24, 0); Lathe(look, at, axis, Line(-t * 1.4f, 0, -t * 1.4f, radius * 0.24f, t * 1.4f, radius * 0.24f, t * 1.4f, 0), 12, 0);
            var turn = Quaternion.LookRotation(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.forward : Vector3.up); for (int k = 0; k < 5; k++) { var d = turn * Quaternion.Euler(0, 0, k * 72) * Vector3.up; Tube(look, new[] { at + d * radius * 0.15f, at + d * radius * 0.98f }, t * 0.75f, 6, 0, 0); }
        }

        /// <summary>Two pumps on a plinth in the middle of the boiler room. Something to walk around, and to stand behind.</summary>
        static void Pumps()
        {
            var c = new Vector3(17f, 0, -10.4f); Beam("floor worn", c + Vector3.up * 0.09f, new Vector3(2.9f, 0.18f, 1.25f)); Beam("yellow", c + new Vector3(0, 0.183f, 0.6f), new Vector3(2.9f, 0.008f, 0.05f), null, 0); Beam("yellow", c + new Vector3(0, 0.183f, -0.6f), new Vector3(2.9f, 0.008f, 0.05f), null, 0);
            for (int k = 0; k < 2; k++)
            {
                var m = c + new Vector3(-0.72f + k * 1.44f, 0.56f, 0.05f); var back = Vector3.back; foreach (var z in new[] { -0.36f, -0.08f, 0.3f }) Beam("iron", m + new Vector3(0, -0.26f, z), new Vector3(0.34f, 0.24f, 0.07f));
                var fins = new System.Collections.Generic.List<Vector2> { new Vector2(0, 0), new Vector2(0, 0.17f), new Vector2(0.05f, 0.2f) }; for (int i = 0; i < 11; i++) { float x = 0.06f + i * 0.032f; fins.Add(new Vector2(x, 0.225f)); fins.Add(new Vector2(x + 0.012f, 0.225f)); fins.Add(new Vector2(x + 0.012f, 0.195f)); fins.Add(new Vector2(x + 0.03f, 0.195f)); } fins.Add(new Vector2(0.43f, 0.21f)); fins.Add(new Vector2(0.5f, 0.17f)); fins.Add(new Vector2(0.52f, 0)); Lathe(k == 0 ? "girder" : "pipe", m + Vector3.forward * -0.02f, back, fins, 24); Beam("iron", m + new Vector3(0.2f, 0.12f, -0.25f), new Vector3(0.14f, 0.13f, 0.18f)); Tube("cable", new[] { m + new Vector3(0.27f, 0.1f, -0.25f), m + new Vector3(0.5f, -0.1f, -0.25f), m + new Vector3(0.55f, -0.37f, -0.3f) }, 0.014f, 6, 0.2f, 0);
                Lathe("iron", m + Vector3.forward * 0.02f, Vector3.forward, Line(0, 0.05f, 0.09f, 0.05f), 12, 0); Lathe("redpaint", m + Vector3.forward * 0.12f, Vector3.forward, Line(0, 0.04f, 0.01f, 0.2f, 0.04f, 0.27f, 0.14f, 0.29f, 0.24f, 0.27f, 0.27f, 0.2f, 0.28f, 0.13f, 0.36f, 0.13f, 0.36f, 0.19f, 0.4f, 0.19f, 0.4f, 0), 28); Rivets("iron", m + Vector3.forward * 0.52f, Vector3.forward, Vector3.forward, 0.16f, 8, 0.018f, true);
                float px = m.x + 0.2f; Tube("pipe", new[] { new Vector3(px, 0.6f, m.z + 0.26f), new Vector3(px, 4.4f, m.z + 0.26f), new Vector3(px, 4.4f, -9f + 0.02f), new Vector3(px, 3.95f, -9f) }, 0.075f, 14, 0.25f, 1, true); Lathe("iron", new Vector3(px, 1.32f, m.z + 0.26f), Vector3.up, Line(0, 0.076f, 0, 0.13f, 0.035f, 0.13f, 0.05f, 0.1f, 0.2f, 0.1f, 0.215f, 0.13f, 0.25f, 0.13f, 0.25f, 0.076f), 16); Tube("iron", new[] { new Vector3(px, 1.445f, m.z + 0.26f), new Vector3(px, 1.445f, m.z + 0.5f) }, 0.02f, 8, 0); Wheel("redpaint", new Vector3(px, 1.445f, m.z + 0.5f), Vector3.forward, 0.12f);
                Tube("rust", new[] { m + new Vector3(0, 0, 0.5f), m + new Vector3(0, 0, 0.72f), new Vector3(m.x, -0.05f, m.z + 0.72f) }, 0.065f, 12, 0.15f, 1, true);
            }
            Solid("Pumps", c + Vector3.up * 0.6f, new Vector3(2.9f, 1.2f, 1.3f));
        }

        // ---------- south ----------

        static void Pattern()
        {
            Table(6.9f, -12.6f, 3.4f, 1.5f, 0.92f, "bench", true); Table(6.9f, -16.8f, 3.4f, 1.5f, 0.92f, "bench", true); Face(Mat("Paper_Pattern"), new Vector3(6.6f, 0.925f, -12.6f), Vector3.right * 1.7f, Vector3.forward * 1.2f, new Vector3(6.6f, 1, -12.6f), 0, true); Face(Mat("Paper_Pattern"), new Vector3(7.4f, 0.925f, -16.7f), Quaternion.Euler(0, 14, 0) * Vector3.right * 1.6f, Quaternion.Euler(0, 14, 0) * Vector3.forward * 1.1f, new Vector3(7, 1, -16.7f), 0, true);
            Pile(5.6f, 0.23f, -12.6f, 5, 0); Pile(7.6f, 0.23f, -12.7f, 4, 10); Pile(6.2f, 0.23f, -16.8f, 5, 5); Head(1, 5.7f, 0.92f, -17.1f, 20); Small("measuring_tape_01", 7.8f, 0.93f, -12.2f, 50); Small("stationery_supplies", 7.9f, 0.99f, -12.8f, 10); Bolt("cloth green", new Vector3(8.1f, 1.02f, -16.9f), 80, 1.2f); Bolt("fur brown", new Vector3(5.2f, 1.02f, -16.4f), 84, 1.2f);
            // Bolts of cloth on a wall rack.
            foreach (var x in new[] { 3.4f, 5.2f, 7f }) Beam("iron", new Vector3(x, 1.3f, -20.6f), new Vector3(0.05f, 2.6f, 0.5f)); for (int k = 0; k < 12; k++) Bolt(cloths[(k * 7) % 9], new Vector3(4.3f + (k % 2) * 1.8f, 0.25f + (k / 2) * 0.42f, -20.6f), 0, 1.7f, 0.12f); Solid("Cloth rack", new Vector3(5.2f, 1.3f, -20.6f), new Vector3(3.8f, 2.6f, 0.55f));
            Table(11.4f, -19.4f, 0.8f, 1.8f, 0.9f, "wood", true); P("drill_press_01", 11.3f, -20.05f, 270, 0.9f); Small("bench_vice_01", 11.3f, 0.9f, -18.66f, 270); P("metal_tool_chest", 11.5f, -17.6f, 270); P("standing_chalkboard_01", 3.2f, -10.4f, 140); P("projector_screen", 9.8f, -19.9f, 200); P("steel_frame_shelves_03", 2.7f, -18.2f, 90); Head(0, 2.7f, 2.32f, -18.8f, 80); Head(1, 2.7f, 2.32f, -17.65f, 100); Head(2, 2.7f, 1.11f, -17.7f, 90, 0.7f); P("dressform", 9.8f, -14.6f, 300); P("dressform", 10.4f, -14.9f, 250); P("metal_stool_01", 4.7f, -12.2f, 0); P("metal_stool_01", 8.8f, -17.3f, 0); P("cardboard_box_01", 11.4f, -10.6f, 85); P("cardboard_box_01", 11.4f, -10.6f, 100, 0.34f); P("trashbag", 11.3f, -11.5f, 20);
            Hang(6.9f, -12.6f, 4.2f, 1.7f, 13, true); Hang(6.9f, -16.8f, 4.2f, 1.7f, 13, true, 0.5f); Red(4.4f, 3f, -9.15f, 180, 7); Red(11.85f, 3f, -16f, 270, 6); Sign("Paper_Pattern", 11.84f, 2f, -15.4f, 270, 1.5f, 1.07f); Sign("Poster_Still", 2.16f, 2f, -12.4f, 90, 0.85f, 1.2f);
        }

        static void Dock()
        {
            // The second shutter never opens. Everything he sold waits in crates.
            Beam("shutter", new Vector3(-15.4f, 1.7f, -20.83f), new Vector3(3.4f, 3.4f, 0.08f)); foreach (var x in new[] { -17.15f, -13.65f }) Beam("yellow", new Vector3(x, 1.75f, -20.8f), new Vector3(0.12f, 3.5f, 0.16f)); Beam("yellow", new Vector3(-15.4f, 3.55f, -20.75f), new Vector3(3.7f, 0.36f, 0.34f)); Beam("yellow", new Vector3(-9f, 3.62f, -20.75f), new Vector3(3.7f, 0.4f, 0.36f));
            P("wooden_military_crate", -18.8f, -12.2f, 90); P("wooden_military_crate", -18.8f, -12.2f, 88, 0.46f); P("wooden_military_crate", -18.9f, -13.7f, 92); P("wooden_crate_02", -18.6f, -15.4f, 10); P("wooden_crate_01", -18.7f, -15.5f, 30, 0.46f); P("wooden_military_crate", -3f, -19.9f, 4); P("wooden_military_crate", -3f, -19.9f, 8, 0.46f); P("wooden_military_crate", -1.6f, -19.8f, 2); P("cardboard_box_01", -0.3f, -20f, 10); P("cardboard_box_01", 0.3f, -20.1f, 70); P("cardboard_box_01", 0f, -20f, 40, 0.34f); P("hand_truck", 1.2f, -17.4f, 280); Solid("Crate of cards", new Vector3(-14.2f, 0.42f, -17.4f), new Vector3(1.3f, 0.86f, 0.84f), Quaternion.Euler(0, 100, 0)); P("barrel_03", 1.3f, -11f, 0); P("Barrel_02", 0.7f, -10.4f, 0); P("Barrel_01", 1.4f, -12f, 0); P("old_tyre", -19.4f, -17.4f, 80, 0, 1.1f); P("trashbag", -19.2f, -18.6f, 0); P("trashbag", -18.7f, -19.1f, 80); P("cement_bag", -9f, -9.6f, 15); P("cement_bag", -9.05f, -9.65f, 24, 0.18f); P("plastic_crate_02", -8.1f, -9.5f, 5); P("plastic_crate_01", -8.02f, -10.05f, 15, 0.26f);
            // An island of racks breaks the long view.
            P("worn_metal_rack", -10.6f, -14.6f, 90, 0, 1.1f); P("worn_metal_rack", -10.6f, -15.7f, 90, 0, 1.1f); P("industrial_storage_cart", -7.6f, -12.6f, 25); P("wooden_crate_02", -5.6f, -16.2f, 40); for (int k = 0; k < 6; k++) P("cardboard_box_01", -10.6f, new[] { -14.38f, -14.84f, -15.7f }[k % 3], 84 + k * 5, 0.49f + (k / 3) * 0.54f, 0.85f, false);
            for (int k = 0; k < 4; k++) Suit(k, new[] { -14.15f, -13.15f, -11.4f, -10.4f }[k], 0.35f, -10.1f, D(-6, 6), 2.9f); FreeHook(-12.3f, 2.88f, -10.1f); Tube("iron", new[] { new Vector3(-14.5f, 2.88f, -10.1f), new Vector3(-9.9f, 2.88f, -10.1f) }, 0.024f, 8); foreach (var x in new[] { -14.3f, -10.1f }) Tube("iron", new[] { new Vector3(x, 2.88f, -10.1f), new Vector3(x, 5.5f, -10.1f) }, 0.015f, 6);
            foreach (var x in new[] { -15.5f, -9.5f, -3.5f }) Girder("girder", new Vector3(x, 5.25f, -21), new Vector3(x, 5.25f, -9), 0.28f); foreach (var (x, z, br) in new[] { (-16f, -13f, 0.3f), (-16f, -18f, 0f), (-9f, -12.5f, 0f), (-9f, -18.4f, 0.9f), (-2.6f, -15f, 0f) }) Tubes(x, 4.4f, z, false, 9, x > -15, br, Lamp.Kind.Main, 5.5f);
            Red(-9f, 4.6f, -20.85f, 0, 10); Red(-19.85f, 3.4f, -16.6f, 90, 8); Red(1.85f, 3.4f, -17.6f, 270, 7); Sign("Poster_Days", -11.8f, 2f, -20.84f, 0, 0.85f, 1.2f); Tube("rust", new[] { new Vector3(-19.7f, 5f, -20.7f), new Vector3(1.7f, 5f, -20.7f), new Vector3(1.7f, 0, -20.7f) }, 0.1f, 12, 0.3f, 1, true);
        }

        // ---------- upstairs ----------

        static void Office()
        {
            const float y = 4; P("metal_office_desk", -14.8f, -5.6f, 270, y); Small("vintage_radio_transceiver", -14.7f, y + 0.79f, -6.2f, 100, 0.8f); Small("desk_lamp_arm_01", -14.6f, y + 0.79f, -5f, 200, 0.8f); Small("office_notepads", -14.9f, y + 0.795f, -5.5f, 100, 0.6f); Small("vintage_stapler", -14.6f, y + 0.79f, -5.4f, 40); P("plastic_monobloc_chair_01", -16f, -5.5f, 90, y); Cabinet(-21.5f, -3.6f, 90, y); P("steel_frame_shelves_02", -21.5f, -5.2f, 90, y); P("Shelf_01", -16.4f, -8.71f, 0, y); Small("vintage_stapler", -16.6f, y + 0.95f, -8.71f, 90); Small("oil_tin", -16.15f, y + 1.35f, -8.7f, 20); Small("oil_tin", -16.65f, y + 0.5f, -8.7f, 70); Small("clipboard", -16.2f, y + 0.95f, -8.71f, 84, 0.6f); Small("horse_head", -21.5f, y + 1.17f, -5.2f, 90); Table(-19.6f, -8.5f, 1.3f, 0.6f, 0.74f, "wood", false, 0, y); P("CashRegister_01", -19.6f, -8.5f, 0, y + 0.74f, 0.8f);
            OnWall("hanging_picture_frame_02", -19.7f, y + 1.9f, -8.84f, 0, 1.3f); Face(Mat("Paper_Pattern"), new Vector3(-19.7f, y + 1.9f, -8.816f), Vector3.left * 0.8f, Vector3.up * 0.49f, new Vector3(-19.7f, y + 1.9f, -8), 0, true); OnWall("hanging_picture_frame_03", -21.84f, y + 1.8f, -1.7f, 90, 1.3f); OnWall("wall_clock", -14.2f, y + 2.5f, -0.16f, 180, 1.2f); P("dressform", -13f, -8.2f, 320, y); Suit(2, -20.9f, y + 0.25f, -0.7f, 150, (Over(-20.9f, -0.7f, y + 2.5f, y + 5) ?? y + 3.2f) + 0.02f);
            Hang(-17.4f, -4.6f, y + 3.2f, 1.36f, 9, true, 0.4f); Desk(new Vector3(-14.545f, y + 1.345f, -4.88f), new Vector3(-0.25f, -1, -0.3f), 3); Red(-18.4f, y + 2.6f, -8.85f, 0, 5);
        }

        static void Records()
        {
            const float y = 4; foreach (var z in new[] { 2.2f, 5.4f, 8.2f }) { P("steel_frame_shelves_03", -20.6f, z, 0, y); for (int k = 0; k < 4; k++) P("cardboard_box_01", -21.3f + (k % 2) * 1.5f, z, k * 90, y + (k < 2 ? 0.7f : k == 2 ? 1.12f : 1.36f), 0.8f, false); }
            Cabinet(-15.2f, 8.6f, 180, y); Cabinet(-16.4f, 8.6f, 180, y); Table(-14.2f, 1.1f, 2.2f, 0.75f, 0.76f, "wood", false, 0, y); Small("vintage_microscope", -14.9f, y + 0.76f, 1.1f, 160); P("metal_stool_02", -14.2f, 1.9f, 0, y); P("filmstrip_projector_8mm", -13.4f, 1.1f, 200, y + 0.76f, 1, false);
            Tubes(-16.2f, y + 3.05f, 4.4f, true, 6, true, 0.8f); Red(-17f, y + 2.6f, 8.85f, 180, 5);
        }

        /// <summary>The narrow way from the staff door to the break room. It is the first thing you see of the building.</summary>
        static void Entry()
        {
            Tubes(-21f, 2.96f, -18.6f, true, 3.1f, true, 0.12f, Lamp.Kind.Always); Tubes(-21f, 2.96f, -12.4f, true, 2.6f, false, 0.7f, Lamp.Kind.Always);
            Beam("wood", new Vector3(-21.96f, 1.72f, -14.6f), new Vector3(0.04f, 0.14f, 2.6f)); for (int i = 0; i < 7; i++) { float z = -15.75f + i * 0.38f; Tube("iron", new[] { new Vector3(-21.94f, 1.74f, z), new Vector3(-21.86f, 1.72f, z), new Vector3(-21.84f, 1.79f, z) }, 0.009f, 6, 0.02f); }
            P("rubber_boots", -21.63f, -15.3f, 80); P("rubber_boots", -21.63f, -14.1f, 100); P("cardboard_box_01", -20.4f, -10.6f, 8); P("folding_wooden_stool", -20.45f, -17.2f, 90); P("korean_fire_extinguisher_01", -21.62f, -18.9f, 90); P("WetFloorSign_01", -20.45f, -13.3f, 60);
            Sign("Poster_Suit", -20.16f, 1.85f, -15.2f, 270, 0.75f, 1.05f); foreach (var x in new[] { -21.8f, -21.62f }) Tube("whitepaint", new[] { new Vector3(x, 2.78f, -20.8f), new Vector3(x, 2.78f, -9.2f) }, 0.05f, 9, 0); foreach (var z in new[] { -19.6f, -16.4f, -13.2f, -10f }) Beam("iron", new Vector3(-21.7f, 2.72f, z), new Vector3(0.32f, 0.025f, 0.04f), null, 0);
        }
        static void Yard()
        {
            Glow("Street light", new Vector3(-13.6f, 6.4f, -28.2f), new Color(0.7f, 0.82f, 1f), 55, 26, Lamp.Kind.Always, true); Tube("iron", new[] { new Vector3(-16.6f, 0, -28.2f), new Vector3(-16.6f, 6.8f, -28.2f), new Vector3(-13.6f, 6.8f, -28.2f) }, 0.07f, 9, 0.8f); Beam("iron", new Vector3(-13.6f, 6.7f, -28.2f), new Vector3(0.7f, 0.14f, 0.36f)); Solid("Lamp post", new Vector3(-16.6f, 1.5f, -28.2f), new Vector3(0.2f, 3, 0.2f));
            Shell.Red(-21f, 2.75f, -21.152f, 180, 4f);
            P("metal_trash_can", -14.6f, -22f, 0); P("trashbag", -15.6f, -22.3f, 0); P("wooden_crate_02", -3.8f, -22.6f, 80); P("barrel_03", -4.8f, -22.2f, 0); foreach (var x in new[] { -13f, -5f }) { Beam("yellow", new Vector3(x, 0.5f, -23.2f), new Vector3(0.18f, 1, 0.18f)); }
        }

        // ---------- dirt ----------

        static void Dirt()
        {
            void F(string n, float x, float z, float w, float y = 0, float fade = 1) => Decal(n, new Vector3(x, y + 0.2f, z), Vector3.down, w, w * D(0.8f, 1.1f), D(0, 360), fade);
            void W(string n, float x, float y, float z, float yaw, float w, float h, float fade = 1) => Decal(n, new Vector3(x, y, z) + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 0.2f, Quaternion.Euler(0, yaw, 0) * Vector3.back, w, h, 0, fade);
            // Wet floors where the roof leaks and where the dye runs.
            foreach (var (x, z, w) in new[] { (-6.6f, 1.6f, 3.4f), (-8.4f, -3.4f, 2.6f), (8.6f, -1.4f, 3.2f), (0.4f, 0.4f, 3f), (-2.2f, -5.4f, 2.4f), (18.6f, 3.6f, 4.2f), (18.8f, 8.2f, 3.4f), (13.6f, 0.4f, 2.6f), (-18.2f, 6.4f, 2.6f), (-9f, -19f, 3.4f), (-5f, -11.4f, 3f), (-14.6f, -15.4f, 3.6f), (-6.4f, 16.4f, 2.8f), (-8.8f, -24f, 5f), (-10f, -29f, 6f), (16f, -11f, 3f), (-15.6f, 1.2f, 1.8f) }) F("Puddle" + dice.Next(3), x, z, w);
            foreach (var (x, z, c) in new[] { (18f, 2.3f, 0), (17.9f, 8.8f, 1), (20.6f, 2.2f, 2), (20.6f, 8.9f, 3), (13f, 5.4f, 1), (19.6f, 12f, 0) }) F("Dye" + c, x, z, D(1.6f, 2.3f));
            foreach (var r in Map.rooms) { if (r.open && r.name != "Yard" || r.name == "Throat") continue; int n = Mathf.RoundToInt((r.x1 - r.x0) * (r.z1 - r.z0) / 16f); for (int i = 0; i < n; i++) F("Grime" + dice.Next(3), D(r.x0 + 1, r.x1 - 1), D(r.z0 + 1, r.z1 - 1), D(2f, 4.4f), r.y, 0.9f); for (int i = 0; i < n / 4; i++) F("Crack0", D(r.x0 + 1, r.x1 - 1), D(r.z0 + 1, r.z1 - 1), D(1.4f, 2.4f), r.y); }
            // Someone was dragged from the hall to the fitting room.
            Decal("Drag0", new Vector3(7.5f, 0.2f, 7.6f), Vector3.down, 1.1f, 3.4f); Decal("Drag0", new Vector3(8f, 0.2f, 11f), Vector3.down, 1.1f, 3.6f, 14); Decal("Drag0", new Vector3(9f, 0.2f, 14.4f), Vector3.down, 1.1f, 3.8f, 16); F("Dye0", 9.6f, 17.2f, 2.2f, 0, 0.85f); Decal("Steps0", new Vector3(-17f, 0.2f, -2.4f), Vector3.down, 0.9f, 2.4f); Decal("Steps0", new Vector3(-10f, 0.2f, 1f), Vector3.down, 0.9f, 2.4f, 90);
            foreach (var (x, y, z, yaw, w, h) in new[] { (-6f, 5.6f, -8.85f, 0f, 3.6f, 3.4f), (7f, 5.6f, -8.85f, 0f, 3.2f, 3f), (11.85f, 5.4f, 4f, 270f, 3.4f, 3.6f), (-11.85f, 5.8f, -6f, 90f, 3f, 2.6f), (-3f, 5.6f, 8.85f, 180f, 3.4f, 3.2f), (12.15f, 4.4f, 6f, 90f, 3.4f, 3.2f), (25.85f, 4.4f, 9f, 270f, 3.2f, 3f), (-15f, 4f, -20.85f, 0f, 3.6f, 2.8f), (-3f, 4f, -20.85f, 0f, 3f, 2.8f), (-11.85f, 3.2f, 21f, 90f, 2.8f, 2.8f), (-4f, 3.2f, 22.85f, 180f, 3.4f, 2.8f), (12.15f, 3.6f, -11f, 90f, 3f, 2.8f), (17f, 3.6f, -16.85f, 0f, 3.4f, 2.8f), (-21.85f, 2.4f, 1f, 90f, 2.2f, 2f), (-14.2f, 2.4f, 8.85f, 180f, 2.4f, 2f), (-21.85f, 2.4f, -7.6f, 90f, 2f, 2f), (11.85f, 3f, -20f, 270f, 2.4f, 2.4f) }) W("Leak" + dice.Next(3), x, y, z, yaw, w, h);
            for (int i = 0; i < 26; i++) { var r = Map.rooms[i % 12]; bool a = i % 2 == 0; float yaw = a ? (i % 4 == 0 ? 0 : 180) : (i % 4 == 1 ? 90 : 270); float x = a ? D(r.x0 + 1.5f, r.x1 - 1.5f) : yaw == 90 ? r.x0 + 0.15f : r.x1 - 0.15f, z = a ? (yaw == 0 ? r.z0 + 0.15f : r.z1 - 0.15f) : D(r.z0 + 1.5f, r.z1 - 1.5f); W("Grime" + dice.Next(3), x, r.y + D(0.6f, 1.6f), z, yaw, D(2, 3.4f), D(1.6f, 2.6f)); }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The grounds behind the factory: the scrapyard of heads in the west, the graveyard of parade floats in the east, the lane between them, and what closes them off.</summary>
    public static partial class Outside
    {
        /// <summary>What people bump into out here. It stays when the outside is not drawn.</summary>
        static Transform solids;
        static BoxCollider Block(string name, Vector3 at, Vector3 size, Quaternion? turn = null) { var was = level; level = solids; var c = Solid(name, at, size, turn); level = was; return c; }
        /// <summary>A model on the ground out here, with something to bump into.</summary>
        static Bounds Set(string n, float x, float z, float yaw = 0, float y = 0, float size = 1, bool solid = true) { if (y == 0) y = On(x, z); var b = Put(n, V(x, y, z), yaw, size); if (solid) Block(n, b.center, b.size * 0.86f); return b; }
        /// <summary>The ground there, a hair deeper so nothing hovers.</summary>
        static float On(float x, float z) => z < -36 ? 0 : Level(x, z, z < Bank) - 0.004f;
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

        // ---------- the land ----------

        const float Bank = 2.5f, Lane = 55f;
        static float Ravine(float x, float z) => 9.5f * (1 - S(2.2f, 7.2f, Mathf.Abs(x + 59 - 2.2f * Mathf.Sin(z * 0.11f + 1)))) * (1 - S(58, 64, z)) * S(-35, -24, z);
        static float River(float x, float z) => 2.8f * (1 - S(4.5f, 8.5f, Mathf.Abs(x - 66 - 1.6f * Mathf.Sin(z * 0.09f)))) * (1 - S(58, 64, z));
        /// <summary>How high the ground is. South of the bank it is a step higher, so whoever comes over the hidden path cannot go back.</summary>
        static float Level(float x, float z, bool south)
        {
            float wild = Wild(x, z, south), y = -0.018f - 0.014f * Mathf.PerlinNoise(x * 0.31f + 60, z * 0.31f + 60) + wild * 0.5f * (Mathf.PerlinNoise(x * 0.16f + 9, z * 0.16f + 70) - 0.45f); y -= Ravine(x, z) + River(x, z); y += 4.4f * (1 - S(3.2f, 8.5f, Mathf.Abs(z - 69)));
            if (south && x < -21.9f) y += 1.72f * S(-34, -15, z) * S(-51, -46, x); return y;
        }
        /// <summary>1 in the forest, 0 where trucks drove.</summary>
        static float Wild(float x, float z, bool south) { float w = Mathf.Max(Mathf.Max(1 - S(-53, -48, x), S(55, 59, x)), S(59, 63, z)); if (south) w = Mathf.Max(w, x < 0 ? 1 - S(-35, -31, z) : S(26, 29, x) * S(0, 6, Bank - z)); if (south && x < 0) w = Mathf.Min(1, Mathf.Max(w, S(-34, -30, z))) * S(0.7f, 2.2f, Mathf.Abs(x - Trail(z))); return w; }
        /// <summary>The hidden path: from the hole in the wall to the hole in the fence.</summary>
        static float Trail(float z) => -30.2f - 1.4f * Mathf.Sin((z + 36) * 0.17f);

        /// <summary>The ground behind the factory in one fine piece.</summary>
        static void Earth()
        {
            string path = Root + "/Prefabs/Grounds.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Grounds" }, path); var xs = Enumerable.Range(0, 80).Select(i => -88f + i * 2).ToList(); var zs = Enumerable.Range(0, 61).Select(i => -36f + i * 2).Concat(new[] { -21f, Bank, 27f, 29f, 49f, Lane }).OrderBy(z => z).ToList(); var m = Skin();
            var under = new[] { new Rect(-24, -36, 30, 15), new Rect(-22, -21, 48, 48), new Rect(-12, 27, 38, 2), new Rect(-12, 29, 34, 20) }; bool Under(float a, float b, float c, float e) => under.Any(r => a >= r.xMin - 0.01f && b <= r.xMax + 0.01f && c >= r.yMin - 0.01f && e <= r.yMax + 0.01f);
            for (int part = 0; part < 4; part++)
            {
                var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var tri = new List<int>();
                for (int i = part * 20; i < Mathf.Min(part * 20 + 20, xs.Count - 1); i++) for (int k = 0; k + 1 < zs.Count; k++)
                {
                    if (Under(xs[i], xs[i + 1], zs[k], zs[k + 1])) continue; float mid = (zs[k] + zs[k + 1]) / 2; bool south = mid < Bank; float way = mid < Lane ? -1 : 1; int q = v.Count;
                    foreach (var (x, z) in new[] { (xs[i], zs[k]), (xs[i], zs[k + 1]), (xs[i + 1], zs[k]), (xs[i + 1], zs[k + 1]) })
                    {
                        v.Add(V(x, Level(x, z, south), z)); var dx = V(0.6f, Level(x + 0.3f, z, south) - Level(x - 0.3f, z, south), 0); var dz = V(0, Level(x, z + 0.3f, south) - Level(x, z - 0.3f, south), 0.6f); n.Add(Vector3.Cross(dz, dx).normalized); var r = dx.normalized; t.Add(new Vector4(r.x, r.y, r.z, -1));
                        // How far from the old lane, and whether trucks or trees own the ground: the road's own surface reads both.
                        float off = 24 * Mathf.Clamp01(Ravine(x, z) + River(x, z)) + 24 * S(6, 12, Mathf.Abs(z - Lane)); uv.Add(new Vector2(way * (Mathf.Abs(z - Lane) + off), Mathf.Lerp(900 + x * 0.5f, 640, Wild(x, z, south))));
                    }
                    tri.AddRange(new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 });
                }
                // The two halves meet at the bank. Where one lies higher, a step of earth joins them.
                for (int i = part * 20; i < Mathf.Min(part * 20 + 20, xs.Count - 1); i++)
                {
                    float x0 = xs[i], x1 = xs[i + 1]; if (x0 >= -22.1f && x1 <= 26.1f) continue; float a0 = Level(x0, Bank, true), b0 = Level(x0, Bank, false), a1 = Level(x1, Bank, true), b1 = Level(x1, Bank, false); if (Mathf.Abs(a0 - b0) + Mathf.Abs(a1 - b1) < 0.002f) continue;
                    foreach (int s in new[] { -1, 1 }) { int q = v.Count; foreach (var (x, y) in new[] { (x0, Mathf.Min(a0, b0) - 0.02f), (x0, Mathf.Max(a0, b0)), (x1, Mathf.Min(a1, b1) - 0.02f), (x1, Mathf.Max(a1, b1)) }) { v.Add(V(x, y, Bank)); n.Add(V(0, 0.5f, s).normalized); t.Add(new Vector4(1, 0, 0, -1)); uv.Add(new Vector2(-(Lane - Bank) - 24 - y, 640 + x * 0.5f)); } tri.AddRange(s < 0 ? new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 } : new[] { q, q + 2, q + 1, q + 2, q + 3, q + 1 }); }
                }
                var mesh = new Mesh { name = "Grounds " + part }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path);
                var g = Body(mesh.name, world.Find("Ground") ?? world).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh; var draw = g.AddComponent<MeshRenderer>(); draw.sharedMaterial = m; draw.shadowCastingMode = ShadowCastingMode.Off; Body("Floor of the grounds", solids).gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            }
        }

        // ---------- the back of the factory ----------

        /// <summary>One outer wall with its doors. Line is where the room ends, way is the side it looks to.</summary>
        static int outers;
        static void Outer(string look, bool alongX, float line, int way, float a, float b, float y0, float y1, bool dressed, params (float at, float w, float y, float h)[] holes)
        { using var track_ = Track("house back");
            float own = 0.045f + 0.011f * (outers++ % 5); float face = line + way * 0.25f; Vector3 P(float u, float y, float off = 0) => alongX ? V(u, y, face + way * off) : V(face + way * off, y, u); Vector3 Size(float along, float up, float deep) => alongX ? V(along, up, deep) : V(deep, up, along); var right = alongX ? Vector3.right * -way : Vector3.forward * way; var room = P((a + b) / 2, (y0 + y1) / 2, 2);
            var cuts = new List<float> { a, b }; foreach (var g in holes) { cuts.Add(g.at - g.w / 2); cuts.Add(g.at + g.w / 2); } cuts.Sort();
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float c = (cuts[i] + cuts[i + 1]) / 2, w = cuts[i + 1] - cuts[i], y = y0; if (w < 0.01f) continue; void Bit(float v0, float v1) { if (v1 - v0 > 0.01f) Face(Mat(look), P(c, (v0 + v1) / 2), right * w, Vector3.up * (v1 - v0), room, 2); }
                foreach (var g in holes.Where(g => Mathf.Abs(g.at - c) < g.w / 2)) { Bit(y, g.y); y = g.y + g.h; } Bit(y, y1);
            }
            foreach (var g in holes) { foreach (var s in new[] { -1, 1 }) Beam("wall slab", P(g.at + s * (g.w / 2 + 0.08f), g.y + g.h / 2, -0.02f), Size(0.24f, g.h + 0.02f, 0.2f), null, 1, room); Beam("wall slab", P(g.at, g.y + g.h + 0.11f, -0.01f), Size(g.w + 0.5f, 0.24f, 0.24f), null, 1, room); }
            Beam("wall slab", P((a + b) / 2, y1 - 0.04f, 0.04f), Size(b - a + 0.2f, 0.2f, 0.3f), null, 1, room); if (!dressed) return; var rnd = new System.Random((int)(line * 7 + a * 3 + 1000)); int n = Mathf.Max(1, Mathf.RoundToInt((b - a) / 4.4f)); float bay = (b - a) / n;
            for (int i = 0; i <= n; i++) { float u = a + i * bay; if (!holes.Any(g => Mathf.Abs(g.at - u) < g.w / 2 + 0.5f)) Beam(look, P(u, (y0 + y1) / 2, own), Size(0.42f + own, y1 - y0, 0.2f), null, 1, room); }
            for (int i = 0; i < n; i++) { float u = a + (i + 0.5f) * bay; float low = Mathf.Max(y0 + 1.5f, 1.7f), high = Mathf.Min(y1 - 0.8f, low + 2.1f); if (high - low < 0.8f) continue; if (!holes.Any(g => Mathf.Abs(g.at - u) < g.w / 2 + bay * 0.42f)) Window(P(u, (low + high) / 2, 0.01f), alongX ? Vector3.forward * way : Vector3.right * way, bay * 0.56f, high - low, rnd.NextDouble() < 0.5 ? 2 : rnd.NextDouble() < 0.5 ? 1 : 0, room, rnd); if (y1 - high > 3.4f) Window(P(u, high + 2.2f, 0.01f), alongX ? Vector3.forward * way : Vector3.right * way, bay * 0.56f, 1.7f, 1, room, rnd); }
        }

        static void Back()
        {
            const string red = "wall brick", old = "wall old brick"; const float up = 7.9f, tall = 9.8f; outers = 0;
            // West, from the street to the stage.
            Outer(red, false, -24.4f, -1, -21.1f, -11.4f, 1, 10.4f, true); Outer(red, true, -11.4f, 1, -24.65f, -22.2f, 0, 10.4f, false); Outer(red, true, -11.4f, 1, -22.2f, 13.5f, 7.6f, 10.4f, false);
            Outer(old, false, -22, -1, -11.4f, 9.2f, 0, up, true); Outer(old, true, 9, 1, -22.2f, -15.2f, 4.2f, up, false); Outer(old, true, 9, 1, -15.2f, -11.9f, 7.3f, up, false); Outer(old, true, 9, 1, -11.9f, 12, 5f, up, false);
            Outer(old, false, -22, -1, 9.2f, 27.2f, 0, 4.2f, true, (16.5f, 1.3f, 0, 2.25f)); Outer(old, true, 27, 1, -22.25f, -12.1f, 0, 3.9f, false);
            Outer("wall corrugated", false, -15, -1, 9.2f, 32.2f, 3.9f, 7.3f, false); Outer("wall corrugated", true, 32, 1, -15.25f, -12.1f, 3.9f, 7.3f, false); Face(Mat("board"), V(-13.7f, 3.86f, 29.7f), V(3.2f, 0, 0), V(0, 0, -5.2f), V(-13.7f, 2, 29.7f)); foreach (var x in new[] { -15f, -12.6f }) foreach (var z in new[] { 29.4f, 32f }) { Girder("girder", V(x, -0.1f, z), V(x, 3.86f, z), 0.2f, 0.18f); Block("Post", V(x, 1.9f, z), V(0.24f, 4, 0.24f)); } foreach (var z in new[] { 29.4f, 32f }) Girder("girder", V(-15.2f, 3.74f, z), V(-12.2f, 3.74f, z), 0.24f, 0.16f);
            Outer(red, false, -12, -1, 32.2f, 49.25f, 0, tall, true, (35, 1.3f, 0, 2.25f)); Outer(red, false, -12, -1, 27.2f, 32.2f, 0, 3.86f, false); Outer(red, false, -12, -1, 27.2f, 32.2f, 7.3f, tall, false); Outer(red, true, 29, -1, -12, 12, 7.4f, tall, false);
            // North and east.
            Outer(red, true, 49, 1, -12.25f, 12.2f, 0, tall, true); Outer(red, false, 12, 1, 29, 49.2f, 6.5f, tall, false); Outer("wall corrugated", true, 49, 1, 12.2f, 22.25f, 0, 6.6f, true); Outer("wall corrugated", false, 22, 1, 29, 49.25f, 0, 6.6f, true, (45.5f, 1.3f, 0, 2.25f));
            Outer(old, true, 29, 1, 22, 26.25f, 0, 6.1f, false); Outer(old, false, 26, 1, 13, 29.25f, 0, 6.1f, true, (17.5f, 1.3f, 0, 2.25f)); Outer(old, false, 26, 1, -3, 13, 0, 6.6f, true); Outer(old, false, 27.8f, 1, -17.2f, -3, 0, 9.5f, true); Outer(old, true, -3, 1, 26, 28.05f, 0, 9.5f, false); Outer(old, true, -3, 1, 13, 26, 6.4f, 9.5f, false);
            foreach (var (at, size) in new[] { (V(-22.25f, 2, 6), V(0.3f, 5, 6)), (V(-23.3f, 2, -4), V(2.4f, 7, 14)), (V(26.27f, 2, -2), V(0.4f, 5, 30)), (V(27.1f, 2, -10), V(2f, 5, 14.6f)) }) Block("Wall", at, size);
            foreach (var (x, z, h) in new[] { (-22.42f, 11.2f, 4f), (-22.42f, 24.6f, 4f), (-12.42f, 47.6f, 9.4f), (22.42f, 31f, 6.3f), (26.42f, 27.6f, 5.9f) }) { Tube("rust", new[] { V(x, 0, z), V(x, h, z) }, 0.07f, 8, 0); for (float y = 0.8f; y < h; y += 2.2f) Beam("rust", V(x, y, z), V(0.2f, 0.06f, 0.2f), null, 0); }
            foreach (var (room, x, z, yaw) in new[] { ("Laundry", -22.262f, 18f, 270f), ("Theater", -12.262f, 36.5f, 270f), ("Backstage", 22.262f, 43.4f, 90f), ("Heads", 26.262f, 19f, 90f) }) { var q = Quaternion.Euler(0, yaw, 0); var c = V(x, 1.9f, z); Beam("iron", c + q * V(0, 0, 0.012f), V(1.1f, 0.4f, 0.03f), q, 0); Face(Mat("Room_" + room), c + q * V(0, 0, 0.032f), q * V(-1.04f, 0, 0), V(0, 0.347f, 0), c, 0, true); }
        }

        // ---------- what closes the grounds off ----------

        static void Bounds_()
        {
            // The bank in the south with the fence on top. Somebody cut a hole in it.
            Beam("wall concrete", V(-34.6f, 0.72f, Bank), V(25, 2.0f, 0.42f)); Block("Wall", V(-34.6f, 0.72f, Bank), V(25, 2.0f, 0.42f)); Lift_(() => { Fence(V(-47, 1.72f, Bank), V(-32.2f, 1.72f, Bank)); Fence(V(-29.9f, 1.72f, Bank), V(-22.4f, 1.72f, Bank)); }); Block("Fence", V(-39.6f, 3.2f, Bank), V(14.8f, 3, 0.3f)); Block("Fence", V(-26.1f, 3.2f, Bank), V(7.6f, 3, 0.3f));
            Fence(V(-47, 0, Bank), V(-47, 0, 51)); Block("Fence", V(-47, 1.5f, 27), V(0.3f, 4, 49)); Fence(V(-47, 0, 59.4f), V(54, 0, 59.4f)); Block("Fence", V(3.5f, 1.5f, 59.4f), V(102, 4, 0.3f)); Fence(V(54, 0, 51), V(54, 0, Bank)); Block("Fence", V(54, 1.5f, 27), V(0.3f, 4, 49)); Fence(V(54, 0, Bank), V(26.6f, 0, Bank)); Block("Fence", V(40, 1.5f, Bank), V(28, 4, 0.3f));
            // The lane ends at both sides: in the west the bridge is gone, in the east it is under water.
            foreach (var (x, way) in new[] { (-48.5f, -1), (55.4f, 1) }) { foreach (var z in new[] { 52.6f, 55f, 57.4f }) Put("concrete_road_barrier", V(x, On(x, z), z), 90 + z * 7 % 9); Block("Barrier", V(x, 1.5f, 55), V(0.7f, 4, 8.6f)); foreach (var z in new[] { 51.4f, 58.6f }) { Girder("rust", V(x + way * 1.2f, -0.6f, z), V(x + way * 5.6f, 0.1f, z + way * 0.3f), 0.5f, 0.2f); } for (int i = 0; i < 6; i++) Beam("board", V(x + way * (1.6f + i * 0.62f), 0.03f - i * 0.02f, 55 + (i % 3 - 1) * 0.3f), V(0.5f, 0.07f, 7.4f - i * 0.3f), Quaternion.Euler(0, i * 3 - 7, 0)); foreach (var z in new[] { 52.8f, 57.2f }) Beam("rust", V(x + way * 3.2f, -0.1f, z), V(4.6f, 0.16f, 0.14f)); }
            // Water in the east, stones and fog in the west.
            Face(Mat("river"), V(66, -1.55f, 14), V(22, 0, 0), V(0, 0, 100), V(66, 0, 14), 0);
            // The railway on its bank, with a train that has not moved for years.
            for (float x = -88; x < 70; x += 8) foreach (var s in new[] { -0.72f, 0.72f }) Beam("rail", V(x + 4, 4.55f, 69 + s), V(8, 0.14f, 0.07f), null, 0); for (float x = -87; x < 70; x += 1.1f) Beam("board", V(x, 4.42f, 69), V(0.26f, 0.14f, 2.5f), null, 0);
            int k = 0; for (float x = -30; x < 34; x += 7.4f, k++) { if (k == 5) continue; if (k % 3 != 2) Container(V(x, 5.5f, 69), 90, new[] { "band red", "band green", "rust", "band blue" }[k % 4], true); Beam("iron", V(x, 5.36f, 69), V(6.9f, 0.26f, 2.4f)); foreach (var a in new[] { -2.3f, -1.4f, 1.4f, 2.3f }) foreach (var s in new[] { -0.74f, 0.74f }) Lathe("iron", V(x + a, 5.03f, 69 + s), Vector3.forward, Line(-0.05f, 0, -0.05f, 0.42f, 0.05f, 0.42f, 0.05f, 0), 14, 0); }
            // The way from the street: a yard full of rubbish, a hole in the wall and a trodden path.
            Block("Wall", V(-31.8f, 1.5f, -48.1f), V(24, 4, 0.4f)); Block("Wall", V(-43.4f, 1.5f, -42), V(0.6f, 4, 13)); Block("Wall", V(-37.4f, 1.6f, -36.15f), V(12.4f, 3.4f, 0.4f)); Block("Wall", V(-25.8f, 1.6f, -36.15f), V(4.8f, 3.4f, 0.4f)); Container(V(-41.4f, 0, -43.4f), 4, "band blue"); Container(V(-39.2f, 0, -38.2f), 96, "rust"); Block("Container", V(-41.4f, 1.3f, -43.4f), V(2.5f, 2.6f, 6)); Block("Container", V(-39.2f, 1.3f, -38.2f), V(6.1f, 2.6f, 2.6f)); Set("trashbag", -22.4f, -46.8f, 20); Set("metal_trash_can", -24.6f, -47.2f, 180); Set("old_tyre", -26.6f, -37f, 60); Set("wooden_crate_02", -33.4f, -46.9f, 80);
            Heap("wall old brick", V(-30.9f, 0, -36.8f), 0.9f, 0.34f, 46, 0.17f, 5); Heap("wall old brick", V(-28.4f, 0, -35.5f), 0.8f, 0.4f, 40, 0.17f, 9); Beam("wall old brick", V(-31.3f, 0.7f, -36.1f), V(0.5f, 1.4f, 0.4f), Quaternion.Euler(0, 0, 9)); Beam("wall old brick", V(-28.1f, 0.5f, -36.1f), V(0.5f, 1.0f, 0.4f), Quaternion.Euler(0, 4, -12));
            Block("Trees", V(-41, 3, -17), V(0.6f, 7, 39)); Block("Trees", V(-24.9f, 3, -17), V(0.6f, 7, 39)); for (float z = -31; z < -2; z += 5.2f) { float x = -40.4f + Mathf.Sin(z) * 0.4f; Tube("rust", new[] { V(x, Level(x, z, true) - 0.2f, z), V(x + 0.1f, Level(x, z, true) + 1.7f, z + 0.1f) }, 0.03f, 6, 0); }
        }
        /// <summary>A fence draws from the ground up. This only names what stands on the bank.</summary>
        static void Lift_(Action draw) { using (Track("fence")) draw(); }

        // ---------- mascots ----------

        static readonly string[] furs = { "merry", "felt white", "felt pink", "fur black", "felt yellow", "felt blue", "felt green", "fur gray" };
        /// <summary>A mascot head from the outside bin. Kinds: bear, rabbit, pig, cat, duck, clown, frog, wolf.</summary>
        public static void Mascot(int kind, Vector3 at, Quaternion q, float s, int fine = 14)
        { using var track_ = Track("mascot head");
            // Sculpted heads, see ArtSource/Costume Works/heads.py. How fine says how close people get to it.
            kind = ((kind % 8) + 8) % 8; Put("Mascot_" + kind + (fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far"), at, q, Vector3.one * s, true, At.Origin);
        }
        /// <summary>The same, but it stands on something: the point is where it touches.</summary>
        public static void Rest(int kind, Vector3 on, Quaternion q, float s, int fine = 14, Vector3? up = null)
        {
            var n = up ?? Vector3.up; Mascot(kind, on - n * (Lowest("Mascot_" + ((kind % 8 + 8) % 8) + (fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far"), q, s, n) + 0.006f), q, s, fine);
        }

        // ---------- the scrapyard ----------

        /// <summary>The largest head, on top of the hill. This one blinks.</summary>
        public static Vector3 Topmost(out Quaternion turn, out float size) { turn = Quaternion.LookRotation(exit - hill - V(0, 4, 0)) * Quaternion.Euler(0, 4, 8); size = 2.7f; return hill + V(0.2f, 5.0f, 0); }
        static readonly Vector3 hill = new Vector3(-36, 0, 31), exit = new Vector3(-22, 1.6f, 16.5f);
        static void Scrapyard()
        {
            // The hill. All of them look at the door.
            Ball("hessian dark", hill + V(0, -0.9f, 0), V(16, 10.4f, 14), 26, 16, u => u.y < -0.05f); var rnd = new System.Random(31); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); int i = 0;
            foreach (var (ring, count, size) in new[] { (0.97f, 19, 1.35f), (0.8f, 15, 1.5f), (0.58f, 10, 1.45f), (0.32f, 5, 1.6f), (0.89f, 18, 1.2f), (0.69f, 13, 1.25f), (0.45f, 8, 1.15f) }) for (int k = 0; k < count; k++, i++) { float a = (k + R(-0.2f, 0.2f)) * Mathf.PI * 2 / count + ring * 9, r = ring + R(-0.04f, 0.04f), s = size * R(0.72f, 1.22f); var p = hill + V(Mathf.Cos(a) * 8 * r, -0.9f + 5.2f * Mathf.Sqrt(Mathf.Max(0, 1 - r * r)) + s * 0.24f, Mathf.Sin(a) * 7 * r); p.y = Mathf.Max(p.y, s * 0.42f); var look = Quaternion.LookRotation(exit + V(0, 0.5f, 0) - p) * Quaternion.Euler(R(-12, 12), R(-16, 16), R(-28, 28)); Mascot(i * 5 + k, p, look, s, s > 1.5f ? 24 : 18); }
            Mascot(0, Topmost(out var topTurn, out float topSize), topTurn, topSize, 34); var was = level; level = solids; SolidBall("Hill of heads", hill + V(0, -0.9f, 0), V(17.2f, 11.4f, 15.2f), 24, 14, null, Quaternion.identity); level = was;
            // The crane that made it.
            var c = V(-26.8f, 0, 43.6f); foreach (var x in new[] { -0.55f, 0.55f }) foreach (var z in new[] { -0.55f, 0.55f }) Beam("yellow", c + V(x, 5.5f, z), V(0.12f, 11, 0.12f)); for (int k = 0; k < 9; k++) { float y = 0.6f + k * 1.2f; foreach (var s in new[] { -0.55f, 0.55f }) { Tube("yellow", new[] { c + V(-0.55f, y, s), c + V(0.55f, y + 1.1f, s) }, 0.035f, 5, 0); Tube("yellow", new[] { c + V(s, y + 1.1f, -0.55f), c + V(s, y, 0.55f) }, 0.035f, 5, 0); } } Beam("wall concrete", c + V(0, 0.2f, 0), V(2.2f, 0.6f, 2.2f)); Block("Crane", c + V(0, 2, 0), V(2f, 5, 2f));
            var jib = (hill - c); jib.y = 0; jib.Normalize(); var turn = Quaternion.LookRotation(jib); foreach (var x in new[] { -0.4f, 0.4f }) Beam("yellow", c + turn * V(x, 11f, 2.6f), V(0.1f, 0.12f, 12.4f), turn); Beam("yellow", c + turn * V(0, 11.8f, 2.4f), V(0.1f, 0.1f, 11.6f), turn); for (int k = 0; k < 10; k++) foreach (var x in new[] { -0.4f, 0.4f }) Tube("yellow", new[] { c + turn * V(x, 11, -3.2f + k * 1.16f), c + turn * V(0, 11.8f, -2.6f + k * 1.16f) }, 0.028f, 5, 0); Beam("wall concrete", c + turn * V(0, 10.7f, -3f), V(1, 0.9f, 1.1f), turn); Beam("wall sheet", c + V(0, 10.1f, 0), V(1.6f, 1.3f, 1.6f), turn);
            var hook = c + turn * V(0, 0, 7.4f); Beam("iron", hook + V(0, 11, 0), V(0.96f, 0.16f, 0.3f), turn); Tube("cable", new[] { hook + V(0, 11, 0), hook + V(0, 8.7f, 0) }, 0.03f, 6, 0); for (int k = 0; k < 4; k++) { var q = Quaternion.Euler(0, k * 90, 0); Tube("iron", new[] { hook + V(0, 8.7f, 0), hook + V(0, 8.4f, 0) + q * V(0.75f, 0, 0), hook + V(0, 7.6f, 0) + q * V(0.8f, 0, 0), hook + V(0, 7.0f, 0) + q * V(0.45f, 0, 0) }, 0.05f, 7, 0.2f); } Mascot(5, hook + V(0, 7.7f, 0), Quaternion.LookRotation(exit - hook - V(0, 5, 0)), 1.4f, 18);
            // Racks, containers and rubbish along the fence.
            Container(V(-44.6f, On(-44.6f, 12), 12), 3, "band green"); Block("Container", V(-44.6f, 1.3f, 12), V(2.6f, 2.6f, 6.1f)); Container(V(-43.8f, On(-43.8f, 45.6f), 45.6f), 84, "rust"); Block("Container", V(-43.8f, 1.3f, 45.6f), V(6.1f, 2.6f, 2.8f)); foreach (var (x, z, yaw, seed) in new[] { (-39.6f, 14.6f, 0f, 1), (-33.4f, 41.6f, 90f, 4) }) { var q = Quaternion.Euler(0, yaw, 0); foreach (var y in new[] { 0.35f, 1.35f }) { Beam("board", V(x, y, z) + q * V(0, 0, 0), V(4.4f, 0.06f, 0.8f), q); for (int k = 0; k < 4; k++) if ((k + seed + (y > 1 ? 2 : 0)) % 4 != 0) Rest(k + seed + (y > 1 ? 3 : 0), V(x, y + 0.03f, z) + q * V(-1.6f + k * 1.07f, 0, 0), Quaternion.LookRotation(exit - V(x, y + 0.2f, z)) * Quaternion.Euler(0, R(-20, 20), R(-10, 10)), 0.74f, 12); } foreach (var a in new[] { -2.15f, 0, 2.15f }) foreach (var b in new[] { -0.36f, 0.36f }) Beam("board", V(x, 0.95f, z) + q * V(a, 0, b), V(0.08f, 2.1f, 0.08f), q); Block("Rack", V(x, 1, z), V(4.4f, 2, 0.8f), q); }
            Set("old_tyre", -30.5f, 21.6f, 30); Set("Barrel_01", -23.6f, 12.4f, 0); Set("Barrel_02", -24.3f, 11.7f, 50); Set("barrel_03", -23.2f, 25.8f, 20); Set("wooden_crate_02", -24f, 23.4f, 86); Set("trashbag", -23.4f, 8.8f, 0); Set("trashbag", -24.1f, 8.2f, 80); Set("hand_truck", -23.5f, 20.6f, 280); Set("old_drill_press", -25.4f, 40.4f, 30); Set("industrial_storage_cart", -14.2f, 40.6f, 88); Set("wheelchair_01", -13.8f, 44.6f, 130); Set("concrete_road_barrier_02", -27.6f, 50.2f, 4);
            foreach (var (x, z, s, kd) in new[] { (-27.4f, 26.2f, 1.1f, 2), (-41.2f, 21f, 0.95f, 6), (-30.6f, 39.4f, 1.0f, 3), (-24.6f, 33.6f, 0.9f, 1), (-17.4f, 45.2f, 1.15f, 0), (-44.8f, 38.4f, 1.2f, 7) }) { Rest(kd, V(x, On(x, z) - 0.04f, z), Quaternion.LookRotation(exit + V(0, -1, 0) - V(x, 0.4f, z)) * Quaternion.Euler(0, 0, R(-24, 24)), s, 16); Block("Head", V(x, s * 0.42f, z), V(s, s, s) * 0.8f); }
            // Gerald. Somebody has to stand out here.
            var g = V(-38.6f, 0, 8.2f); Beam("board", g + V(0, 1.1f, 0), V(0.09f, 2.4f, 0.09f)); Beam("board", g + V(0, 1.72f, 0), V(1.7f, 0.08f, 0.08f)); Put("SuitGoat_Hung", g + V(0, 0.32f, 0.12f), 62, 1); Block("Gerald", g + V(0, 1.1f, 0), V(0.7f, 2.2f, 0.6f));
        }

        // ---------- the parade floats ----------

        /// <summary>The wagon under every float: a deck, wheels and a skirt that has lost some of its cloth.</summary>
        static Quaternion Wagon(Vector3 at, float yaw, float w, float L, string cloth)
        {
            var q = Quaternion.Euler(0, yaw, 0); Vector3 P(float x, float y, float z) => at + q * V(x, y, z); Beam("floor wood", P(0, 0.8f, 0), V(w, 0.12f, L), q); foreach (var x in new[] { -w / 2 + 0.3f, w / 2 - 0.3f }) { Beam("iron", P(x, 0.66f, 0), V(0.1f, 0.16f, L), q); foreach (var z in new[] { -L * 0.33f, L * 0.33f }) Lathe("rubber", P(x, 0.34f, z), q * Vector3.right, Line(-0.1f, 0, -0.1f, 0.3f, -0.07f, 0.35f, 0.07f, 0.35f, 0.1f, 0.3f, 0.1f, 0), 18); }
            foreach (var x in new[] { -1, 1 }) for (int i = 0; i < 4; i++) if ((i * 3 + (int)Mathf.Abs(at.x) + x) % 5 != 0) Shell.Drape(cloth, P(x * (w / 2 + 0.03f), 0, -L / 2 + i * L / 4), P(x * (w / 2 + 0.03f), 0, -L / 2 + (i + 1) * L / 4), at.y + 0.12f, at.y + 0.82f, 0.24f, 0.04f); foreach (var z in new[] { -1, 1 }) Shell.Drape(cloth, P(-w / 2, 0, z * (L / 2 + 0.03f)), P(w / 2, 0, z * (L / 2 + 0.03f)), at.y + 0.14f, at.y + 0.82f, 0.24f, 0.04f);
            Tube("rust", new[] { P(0, 0.5f, L / 2), P(0, 0.42f, L / 2 + 1.5f) }, 0.05f, 7, 0); Block("Wagon", at + V(0, 0.43f, 0), V(w, 0.86f, L), q); return q;
        }
        static void Floats()
        {
            // The cake.
            { var c = V(38, On(38, 33), 33); var q = Wagon(c, 14, 3.8f, 5.4f, "cloth red"); Put("Float_Cake", c + V(0, 0.86f, 0), Quaternion.Euler(0, 284, 0), Vector3.one * 4, true, At.Origin); Block("Cake", c + V(0, 2.2f, 0), V(2.6f, 3, 2.6f), q); }
            // The duck. It is hollow, and one side is open.
            { var c = V(45, On(45, 15), 15); var q = Wagon(c, -24, 3.6f, 5.6f, "cloth blue"); Vector3 P(float x, float y, float z) => c + q * V(x, y > 1 ? y - 0.3f : y, z); bool Hole(Vector3 u) => u.x < -0.5f && Mathf.Abs(u.z) < 0.4f && u.y < 0.5f || u.y < -0.62f; Put("Float_Duck", c + V(0, 0.86f, 0), q, Vector3.one * 5, true, At.Origin); var was = level; level = solids; SolidBall("Duck", P(0, 2.05f, -0.3f), V(3.1f, 2.9f, 4.3f), 22, 14, Hole, q); level = was; Block("Step", P(-2.1f, 0.2f, -0.3f), V(0.7f, 0.4f, 1.3f), q); for (int i = 0; i < 3; i++) Beam("board", P(-2.33f + i * 0.23f, 0.375f, -0.3f), V(0.215f, 0.05f, 1.34f), q * Quaternion.Euler(0, i - 1, 0)); foreach (var e in new[] { -0.52f, 0.52f }) foreach (var x in new[] { -2.36f, -1.86f }) Beam("board", P(x, 0.17f, -0.3f + e), V(0.09f, 0.38f, 0.09f), q); foreach (var e in new[] { -0.58f, 0.58f }) Beam("board", P(-2.1f, 0.2f, -0.3f + e), V(0.62f, 0.11f, 0.03f), q); }
            // The moon.
            { var c = V(32, On(32, 12), 12); var q = Wagon(c, 32, 3f, 4.6f, "cloth green"); Put("Float_Moon", c + V(0, 0.86f, 0), q, Vector3.one * 4, true, At.Origin); Block("Moon", c + V(0, 2.4f, 0), V(1.2f, 3.2f, 3), q); }
            // Something large under a cloth, and the wagon of the band.
            { var c = V(47.4f, On(47.4f, 45), 45); Wagon(c, 6, 3.4f, 5f, "cloth gray"); Put("Sheet_1", c + V(0, 0.86f, 0.2f), 20, 1.7f); Block("Sheet", c + V(0, 2.2f, 0), V(2.6f, 3, 2.6f)); } { var c = V(33.6f, On(33.6f, 47.4f), 47.4f); var q = Wagon(c, 82, 3f, 5.2f, "cloth red"); foreach (var x in new[] { -1.4f, 1.4f }) foreach (var z in new[] { -2.4f, 2.4f }) Tube("yellow", new[] { c + q * V(x, 0.86f, z), c + q * V(x, 3.1f, z) }, 0.05f, 8, 0); Beam("cloth red", c + V(0, 3.16f, 0), V(3.2f, 0.12f, 5.3f), q); for (int i = 0; i < 3; i++) Block("Chair", Put("plastic_monobloc_chair_01", c + q * V(-0.4f + i * 0.4f, 0.86f, -1.5f + i * 1.4f), 82 + i * 30, 1).center, V(0.5f, 0.8f, 0.5f)); }
            Block("Cannon", V(40.6f, 0.6f, 43.4f), V(1.0f, 1.2f, 1.3f), Quaternion.Euler(0, 215, 0));
            // Bunting between poles.
            foreach (var p in poles) { Tube("pole", new[] { V(p.x, -0.2f, p.z), V(p.x, p.y + 0.2f, p.z) }, 0.07f, 8, 0); Block("Pole", V(p.x, 2, p.z), V(0.2f, 5, 0.2f)); }
            Set("wooden_military_crate", 27.6f, 24.2f, 86); Set("Barrel_01", 27.4f, 12.8f, 0); Set("old_tyre", 28.2f, 31.2f, 80); Set("propane_tank", 24.2f, 41.4f, 0); Set("wooden_crate_02", 24f, 38.6f, 12); Set("portable_generator", 41.6f, 37.4f, 40); Set("trashbag", 27.2f, 6.2f, 0); Set("concrete_road_barrier", 30.2f, 51f, 8); Container(V(51.4f, On(51.4f, 24), 24), 2, "band red"); Block("Container", V(51.4f, 1.3f, 24), V(2.6f, 2.6f, 6.1f));
        }

        static void Grounds() { Back(); Bounds_(); Scrapyard(); Floats(); }

        /// <summary>The few lamps that still burn out there.</summary>
        static void GroundLamps()
        {
            void Out(Lamp l) { l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; if (l.glass != null) l.glass.renderingLayerMask = Map.Outdoors; }
            void Post(float x, float z, float yaw, bool burns, float broken) { var q = Quaternion.Euler(0, yaw, 0); var p = V(x, 0, z); var head = p + q * V(0, 5.6f, 1.5f); Tube("iron", new[] { p + V(0, -0.2f, 0), p + V(0, 5.8f, 0), head + V(0, 0.15f, 0) }, 0.06f, 8, 0.7f); Beam("iron", head + V(0, 0.06f, 0), V(0.3f, 0.13f, 0.7f), q); Block("Lamp post", p + V(0, 2, 0), V(0.2f, 4, 0.2f)); if (burns) Out(Shell.Make("Yard lamp", head, Vector3.down, Lamp.Kind.Always, new Color(1f, 0.72f, 0.42f), 34, 16, 132, true, broken, V(0, -0.015f, 0), V(0.22f, 0.03f, 0.5f), "lamp on")); }
            void Door(float x, float y, float z, float yaw, Lamp.Kind kind) { var q = Quaternion.Euler(0, yaw, 0); var at = V(x, y, z); Put("industrial_wall_lamp", at, yaw, 1, false, At.Back); bool red = kind == Lamp.Kind.Emergency; Out(Shell.Make("Door lamp", at + q * V(0, 0, 0.22f), q * V(0, -0.9f, 0.6f), kind, red ? Styles.Emergency : new Color(1f, 0.76f, 0.46f), red ? 7 : 9, 10, 150, false, red ? 0 : 0.3f, V(0, 0, -0.13f), V(0.09f, 0.2f, 0.06f), red ? "lamp red" : "lamp on")); }
            // The show lamps in front of the floats. Nobody ever pulled the plug.
            void Foot(float x, float z, Vector3 aim, Color c, float power, float range, float angle, float broken, string glass = "lamp on") { var at = V(x, On(x, z) + 0.2f, z); var q = Quaternion.LookRotation(aim - at); Lathe("black", at - q * V(0, 0, 0.2f), q * Vector3.forward, Line(0, 0.05f, 0.05f, 0.13f, 0.19f, 0.15f, 0.2f, 0.13f), 14, 0); Out(Shell.Make("Show lamp", at + q * V(0, 0, 0.03f), aim - at, Lamp.Kind.Always, c, power, range, angle, false, broken, Vector3.zero, V(0.2f, 0.2f, 0.02f), glass, false)); }
            Foot(29.9f, 8.2f, V(32, 3.0f, 12), Styles.Strip, 30, 10, 70, 0f, "lamp cold"); Foot(41.2f, 11.6f, V(45, 2.7f, 15.4f), Styles.Lamp, 42, 11, 74, 0.2f); Foot(36.4f, 28.4f, V(38, 2.7f, 33), Styles.Lamp, 34, 10, 70, 0.6f); Foot(hill.x + 6.4f, hill.z - 9.2f, hill + V(0, 2.4f, 0), Styles.Strip, 70, 17, 72, 0.15f, "lamp cold"); Foot(-36.6f, 5.6f, V(-38.6f, 1.7f, 8.2f), Styles.Lamp, 9, 6, 60, 1f);
            Post(-29.4f, 19.4f, 230, true, 0.35f); Post(-22.8f, 46.8f, 300, true, 0f); Post(-45.6f, 24f, 90, false, 0); Post(28f, 20.6f, 70, true, 0f); Post(43f, 41f, 210, true, 0.5f); Post(6, 58.6f, 180, true, 0.2f); Post(52.6f, 12, 270, false, 0);
            Door(-22.27f, 2.75f, 16.5f, 270, Lamp.Kind.Always); Door(-12.27f, 2.75f, 35, 270, Lamp.Kind.Emergency); Door(26.27f, 2.75f, 17.5f, 90, Lamp.Kind.Always); Door(22.27f, 2.75f, 45.5f, 90, Lamp.Kind.Emergency);
        }

        /// <summary>The forest that closes the view, and what grows between the scrap.</summary>
        static void Grow(Action<int, Vector3, float> add, int[] firs, int[] grass, int[] ferns, int[] bush, int[] herbs, int[] rocks)
        {
            var rnd = new System.Random(52); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); void Fir(float x, float z, float y) => add(firs[rnd.Next(3)], V(x, y - 0.14f, z), R(0.85f, 1.3f));
            void Wood(float x0, float x1, float z0, float z1, float step, Func<float, float, bool> free) { for (float x = x0; x < x1; x += step) for (float z = z0; z < z1; z += step) { float a = x + R(-1.5f, 1.5f), b = z + R(-1.5f, 1.5f); if (R(0, 1) < 0.14f || free != null && !free(a, b)) continue; bool fine = a > -86 && a < 68 && b < 82; Fir(a, b, fine ? Level(a, b, b < Bank) : High(V(a, 0, b), out _, out _)); if (R(0, 1) < 0.35f) add(R(0, 1) < 0.5f ? bush[rnd.Next(3)] : ferns[rnd.Next(2)], V(a + 1.6f, (fine ? Level(a + 1.6f, b + 1.2f, b < Bank) : High(V(a + 1.6f, 0, b + 1.2f), out _, out _)) - 0.03f, b + 1.2f), R(0.7f, 1.3f)); } }
            Wood(-104, -68, -33, 100, 4.6f, null); Wood(-86, 70, 79, 104, 4.8f, null); Wood(76, 104, -33, 100, 4.8f, null); Wood(-56, -26.5f, -33, 0.5f, 3.9f, (x, z) => Mathf.Abs(x - Trail(z)) > 2.2f && x < -26.6f && (x > -51 || Ravine(x, z) < 0.5f)); Wood(31, 57, -33, 0.5f, 4.2f, null);
            for (int i = 0; i < 950; i++)
            {
                bool west = rnd.Next(2) == 0; float x = west ? R(-46.6f, -12.8f) : R(22.8f, 53.6f), z = R(3, 59); if (x > -22.8f && x < -12 && z < 27.8f || x < 26.8f && x > 20 && z < 29.8f || Mathf.Abs(z - Lane) < 3.2f) continue; float patch = Mathf.PerlinNoise(x * 0.13f + 20, z * 0.13f + 8), edge = Mathf.Min(west ? x + 47 : 54 - x, z - 2.5f); if (patch < 0.5f && edge > 2.4f && R(0, 1) < 0.85f) continue; if ((V(x, 0, z) - hill).magnitude < 8.4f) continue;
                var p = V(x, Level(x, z, false) - 0.02f, z); if (R(0, 1) < 0.72f) add(grass[rnd.Next(3)], p, R(1f, 1.9f)); else if (R(0, 1) < 0.7f) add(herbs[rnd.Next(2)], p, R(0.9f, 1.8f)); else if (edge < 3 && R(0, 1) < 0.4f) add(bush[rnd.Next(3)], p, R(0.4f, 0.8f));
            }
            for (int i = 0; i < 110; i++) { float z = R(-26, 60), x = -59 + 2.2f * Mathf.Sin(z * 0.11f + 1) + R(-6, 6); add(rocks[rnd.Next(5)], V(x, Level(x, z, false) - 0.3f, z), R(0.5f, 1.7f)); } for (int i = 0; i < 60; i++) { float z = R(-30, 60), x = 66 + (rnd.Next(2) * 2 - 1) * R(5.5f, 8); add(rocks[rnd.Next(5)], V(x, Level(x, z, false) - 0.2f, z), R(0.3f, 0.9f)); }
            for (float z = -33; z < 0; z += 0.8f) foreach (var s in new[] { -1, 1 }) { float x = Trail(z) + s * R(1.0f, 3.6f); add(R(0, 1) < 0.6f ? grass[rnd.Next(3)] : ferns[rnd.Next(2)], V(x, Level(x, z, true) - 0.02f, z), R(0.9f, 1.6f)); }
        }
    }
}
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>Everything outside the map itself: the screen settings, the object that runs the network, and the room behind the main menu.</summary>
    public static class Interface
    {
        public const string MenuPath = "Assets/MonsterSuit/Scenes/Menu.unity"; const string Res = "Assets/MonsterSuit/Resources";

        public static void Build() { Folder(Res); Sounds.Build(); Panel(); Game(); Menu(); Card(); Scenes(); }

        static void Panel()
        {
            string path = Res + "/Panel.asset"; var p = AssetDatabase.LoadAssetAtPath<PanelSettings>(path); if (p == null) { p = ScriptableObject.CreateInstance<PanelSettings>(); AssetDatabase.CreateAsset(p, path); }
            p.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Res + "/Theme.tss"); p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1920, 1080); p.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; p.match = 1f; p.sortingOrder = 10; EditorUtility.SetDirty(p);
        }

        static void Game()
        {
            var g = new GameObject("Game"); var net = g.AddComponent<NetworkManager>(); var utp = g.AddComponent<UnityTransport>(); g.AddComponent<Session>(); utp.MaxConnectAttempts = 12; utp.ConnectTimeoutMS = 700; utp.DisconnectTimeoutMS = 12000; utp.HeartbeatTimeoutMS = 500;
            string listPath = Root + "/Prefabs/Network list.asset"; var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(listPath); if (list == null) { list = ScriptableObject.CreateInstance<NetworkPrefabsList>(); AssetDatabase.CreateAsset(list, listPath); }
            foreach (var q in list.PrefabList.ToArray()) list.Remove(q); list.Add(new NetworkPrefab { Prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Player.prefab") }); EditorUtility.SetDirty(list);
            net.NetworkConfig = new NetworkConfig { NetworkTransport = utp, TickRate = 30, ConnectionApproval = true, EnableSceneManagement = true, ClientConnectionBufferTimeout = 12, LoadSceneTimeOut = 180 }; net.NetworkConfig.Prefabs.NetworkPrefabsLists.Clear(); net.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(list); net.RunInBackground = true;
            PrefabUtility.SaveAsPrefabAsset(g, Res + "/Game.prefab"); Object.DestroyImmediate(g);
        }

        /// <summary>A short piece of the factory at night: suits come out of the dark on the rail, pass under one lamp, and leave again.</summary>
        static void Menu()
        {
            Fresh(); var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.012f, 0.015f, 0.02f); RenderSettings.skybox = null; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = AssetDatabase.LoadAssetAtPath<Cubemap>(Root + "/Prefabs/Dark.cubemap");
#if !VOLUMETRIC_FOG
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.05f; RenderSettings.fogColor = new Color(0.014f, 0.018f, 0.022f);
#endif
            var o = new Vector3(200, 0, 0); level = new GameObject("Backdrop").transform; Shell.lamps = Body("Lamps", level); var mid = o + Vector3.up; Vector3 P(float x, float y, float z) => o + new Vector3(x, y, z);
            Face(Mat("floor hall"), P(0, 0, 2), Vector3.right * 30, Vector3.forward * 18, mid, 2); Face(Mat("wall green brick"), P(0, 0.9f, 7), Vector3.right * 30, Vector3.up * 1.8f, mid, 2); Face(Mat("wall brick"), P(0, 3.9f, 7), Vector3.right * 30, Vector3.up * 4.2f, mid, 2); Face(Mat("ceiling sheet"), P(0, 6, 2), Vector3.right * 30, Vector3.back * 18, mid, 2); Beam("iron", P(0, 1.8f, 6.98f), new Vector3(30, 0.06f, 0.05f), null, 0);
            foreach (var x in new[] { -9f, -3f, 3f, 9f }) { Beam("girder", P(x, 3, 6.3f), new Vector3(0.24f, 6, 0.24f)); Beam("yellow", P(x, 0.5f, 6.3f), new Vector3(0.27f, 1f, 0.27f)); Girder("girder", P(x, 5.5f, 7), P(x, 5.5f, -6), 0.3f); }
            // the rail with its yellow edge
            Girder("iron", P(-15, 3.16f, 2.2f), P(15, 3.16f, 2.2f), 0.16f, 0.12f); Beam("yellow", P(0, 3.27f, 2.2f), new Vector3(30, 0.05f, 0.14f)); for (float x = -14; x < 15; x += 3.4f) Tube("iron", new[] { P(x, 3.3f, 2.2f), P(x, 6, 2.2f) }, 0.02f, 6, 0);
            for (int i = 0; i < 5; i++) { float x = -8.4f + i * 4.2f; Put("sewing", P(x, 0, 5.2f), 180 + (i * 37 % 20) - 10); } Put("folding_wooden_stool", P(-4f, 0, 4.3f), 30); Put("cardboard_box_01", P(4.6f, 0, 5.9f), 12); Put("throw_pillows_01", P(5.6f, 0, 5.6f), 80); Put("dressform", P(7.4f, 0, 5.7f), 200); Put("Sheet_0", P(1.3f, 0, 6.1f), Quaternion.Euler(0, 160, 0), Vector3.one, true, At.Floor, "cloth white thin"); Put("wooden_crate_01", P(-6.4f, 0, 5.9f), 20);
            Put("hanging_industrial_lamp", P(3.1f, 5.2f, 1.6f), 0, 1, false, At.Top); Tube("cable", new[] { P(3.1f, 6, 1.6f), P(3.1f, 5.1f, 1.6f) }, 0.012f, 5, 0, 0); Shell.Red(o.x - 6.4f, 3.4f, 6.97f, 180, 7); Save("Menu room", level, false);
            var lamp = Shell.Glow("Menu lamp", P(3.1f, 3.78f, 1.6f), Styles.Lamp, 46, 13, Lamp.Kind.Always, true); lamp.bulb.type = LightType.Spot; lamp.bulb.spotAngle = 112; lamp.bulb.innerSpotAngle = 40; lamp.bulb.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
            var back = new GameObject("Window light").AddComponent<Light>(); back.transform.SetParent(level); back.transform.SetPositionAndRotation(P(9.5f, 5.6f, 6.2f), Quaternion.Euler(38, 232, 0)); back.type = LightType.Spot; back.spotAngle = 64; back.innerSpotAngle = 20; back.range = 24; back.intensity = 90; back.color = Styles.Moon; back.shadows = LightShadows.Soft; var bd = back.gameObject.AddComponent<UniversalAdditionalLightData>(); bd.renderingLayers = uint.MaxValue;
#if VOLUMETRIC_FOG
            bd.affectsVolumetricFog = true;
#endif
            var show = new GameObject("Show").AddComponent<MenuShow>(); show.transform.position = o; show.lamp = lamp; string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" }; show.suits = Enumerable.Range(0, 9).Select(i => { var s = Body("Suit " + i, show.transform); var m = Model(kinds[(i * 2 + i / 3) % 3] + "_Hung", s, P(0, 0, 0)); m.localPosition = new Vector3(0, -2.2f, 0.06f); foreach (var r in m.GetComponentsInChildren<Renderer>()) { r.renderingLayerMask = 1u; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } return s; }).ToArray();
            var hush = Works.Person("Hush", show.transform); show.hush = hush; hush.transform.localPosition = new Vector3(-1.2f, 0, 5.7f);
            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); Factory.Eye(cam); cam.fieldOfView = 46; cam.transform.SetPositionAndRotation(P(0.2f, 1.45f, -4.6f), Quaternion.Euler(-2.5f, 6f, 0)); show.eye = cam.transform; Factory.Volumes(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene, MenuPath);
        }

        /// <summary>The card of the first map. It is only written when there is none, so changes made in the inspector stay.</summary>
        public static void Card()
        {
            string path = Res + "/Maps/CostumeWorks.asset"; Folder(Res + "/Maps"); if (AssetDatabase.LoadAssetAtPath<MapCard>(path) != null) return; var c = ScriptableObject.CreateInstance<MapCard>(); c.about = "A sewing factory that has been closed for years. Its last foreman never went home, and he still checks everybody who wears a suit. Bring back the power, do the orders that came in, and drive away."; c.picture = AssetDatabase.LoadAssetAtPath<Texture2D>(Res + "/Pictures/Map1.jpg"); AssetDatabase.CreateAsset(c, path); AssetDatabase.SaveAssets();
        }

        /// <summary>Every map that has a card, in the order of the menu. This is what makes a new map part of the game.</summary>
        public static string[] AllScenes()
        {
            var list = new List<string> { MenuPath }; foreach (var c in AssetDatabase.FindAssets("t:MapCard").Select(g => AssetDatabase.LoadAssetAtPath<MapCard>(AssetDatabase.GUIDToAssetPath(g))).Where(c => c != null).OrderBy(c => c.place)) { string p = AssetDatabase.FindAssets(c.scene + " t:Scene").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(s => Path.GetFileNameWithoutExtension(s) == c.scene); if (p == null) Debug.LogError("[MonsterSuit] the card of " + c.title + " names a scene that does not exist: " + c.scene); else if (!list.Contains(p)) list.Add(p); } return list.ToArray();
        }
        public static void Scenes()
        {
            var mine = AllScenes(); var now = EditorBuildSettings.scenes; var want = mine.Select(s => new EditorBuildSettingsScene(s, true)).Concat(now.Where(s => !mine.Contains(s.path))).ToArray(); if (!now.Select(s => s.path).SequenceEqual(want.Select(s => s.path))) EditorBuildSettings.scenes = want;
        }
        /// <summary>A new or changed card puts its map into the build by itself.</summary>
        class Watch : AssetPostprocessor { static void OnPostprocessAllAssets(string[] made, string[] gone, string[] moved, string[] from) { if (made.Concat(gone).Concat(moved).Any(p => p.Contains("/Resources/Maps/"))) EditorApplication.delayCall += Scenes; } }

        /// <summary>For an older project: brings in what playing together needs, without building any map again.</summary>
        [MenuItem("Monster Suit/Prepare playing together")]
        public static void Online() { Folder(Res); Game(); Card(); Scenes(); AssetDatabase.SaveAssets(); Debug.Log("[MonsterSuit] ready to play together, maps: " + string.Join(", ", AllScenes().Skip(1).Select(Path.GetFileNameWithoutExtension))); }

        /// <summary>One picture of the menu room, to judge it without starting the game.</summary>
        public static void Shot()
        {
            var a = System.Environment.GetCommandLineArgs(); string dir = a[System.Array.IndexOf(a, "-shotdir") + 1]; Directory.CreateDirectory(dir); Setup.Layers(); EditorSceneManager.OpenScene(MenuPath); QualitySettings.SetQualityLevel(System.Array.IndexOf(QualitySettings.names, "High"), true); var show = Object.FindAnyObjectByType<MenuShow>(); show.Place(0.4f);
            var cam = Camera.main; var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32); var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false); cam.targetTexture = rt; for (int i = 0; i < 14; i++) cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply(); File.WriteAllBytes(dir + "/menu.jpg", tex.EncodeToJPG(90)); Debug.Log("[MonsterSuit] menu picture");
        }

        [MenuItem("Monster Suit/Build the game for Windows")]
        public static void Export()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-out"); string to = i >= 0 ? a[i + 1] : "Builds/MonsterSuit/MonsterSuit.exe"; Setup.Layers(); if (System.Array.IndexOf(a, "-testmap") >= 0) NewMap.Test(); var scenes = AllScenes(); foreach (var s in scenes) if (!File.Exists(s)) { Debug.LogError("[MonsterSuit] scene is missing: " + s); return; }
            var watch = System.Diagnostics.Stopwatch.StartNew(); var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = scenes, locationPathName = to, target = BuildTarget.StandaloneWindows64, options = System.Array.IndexOf(a, "-clean") >= 0 ? BuildOptions.CleanBuildCache : System.Array.IndexOf(a, "-dev") >= 0 ? BuildOptions.Development : BuildOptions.None }); Debug.Log("[MonsterSuit] game " + r.summary.result + ", errors " + r.summary.totalErrors + ", MB " + r.summary.totalSize / 1048576 + ", seconds " + watch.ElapsedMilliseconds / 1000 + "\n" + string.Join("\n", r.steps.Where(q => q.duration.TotalSeconds > 4).Select(q => "  " + new string(' ', q.depth * 2) + q.name + " " + (int)q.duration.TotalSeconds + " s")));
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What you tell your friends about the drive: the billboards, Merry Gas, a parade float in a tree, the tunnel with a mouth, Merry on the roof and the bus stop.</summary>
    public static partial class Outside
    {
        /// <summary>Where nothing may grow: from, to, side from, side to, and if the grass stays away as well.</summary>
        static readonly (float s0, float s1, float a, float b, bool all)[] clear =
        {
            (96, 125, 5, 13, false), (229, 264, 3.5f, 24, true), (206, 231, 5, 14, false), (292, 321, -13, -5, false), (352, 380, -12.4f, -5, false), (450, 479, 5, 13, false), (565, 594, 5, 13, false), (650, 689, -60, 60, true)
        };
        static bool Clear(float s, float side, bool plant) { foreach (var c in clear) if (s > c.s0 && s < c.s1 && side > c.a && side < c.b && (c.all || !plant)) return true; return false; }

        const float gas = 246f, tunnel = 674f, treeFloat = 374f; static readonly Vector3 big = new Vector3(-8f, 19.1f, -16.4f), stop = new Vector3(-16.7f, 0, -46.2f);

        /// <summary>A drawing that moves by itself, so it is its own object.</summary>
        static int loose;
        static Transform Loose(string name, Transform parent, Action draw)
        {
            string folder = Root + "/Prefabs/Road parts"; if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(Root + "/Prefabs", "Road parts"); float was = cell; cell = 60f; int before = parent.childCount; draw(); Save("Road parts/" + name + " " + ++loose, parent, false); cell = was; var t = parent.GetChild(before); t.name = name;
            foreach (var r in t.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Map.Outdoors; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } return t;
        }
        static float Under(Vector3 p) { float s = Road.Near(p), side = Road.Side(p, s); return Road.At(s, out _).y + Road.Ground(s, side); }

        static void Drive() { using (Track("billboard")) { Bill("Bill_Else", 122, 8.4f); Bill("Bill_Face", 318, -8.6f); Bill("Bill_Kids", 476, 8.4f); Bill("Bill_Size", 591, 8.6f); } using (Track("gas station")) Gas(); using (Track("lost float")) Stuck(); using (Track("clown tunnel")) Tunnel(); using (Track("big merry")) Stand(); using (Track("bus stop")) Stop(); using (Track("mural")) Mural(); }

        // ---------- billboards ----------

        static void Turned(float s, float side, out Vector3 p, out Quaternion r) { p = Road.At(s, side, out var t); r = t * Quaternion.Euler(0, side > 0 ? 14 : -14, 0); }
        static void Bill(string sign, float s, float side)
        {
            Turned(s, side, out var p, out var r); const float w = 6, h = 3, up = 3.5f; Vector3 P(float x, float y, float z) => p + r * V(x, y, z); var c = P(0, up, 0);
            foreach (var x in new[] { -2.1f, 0f, 2.1f }) { Beam("wood", P(x, 2.1f, 0.2f), V(0.2f, 6.0f, 0.2f), r); Tube("wood", new[] { P(x, 3.4f, 0.28f), P(x, -0.7f, 2.0f) }, 0.07f, 6, 0); }
            Beam("board", P(0, up, 0.05f), V(w + 0.1f, h + 0.1f, 0.08f), r); Face(Mat(sign), P(0, up, -0.004f), r * V(w, 0, 0), r * V(0, h, 0), c, 0, true); foreach (var y in new[] { -1, 1 }) Beam("whitepaint", P(0, up + y * (h / 2 + 0.08f), 0), V(w + 0.34f, 0.16f, 0.16f), r); foreach (var x in new[] { -1, 1 }) Beam("whitepaint", P(x * (w / 2 + 0.08f), up, 0), V(0.16f, h + 0.3f, 0.16f), r);
            // A plank to stand on for whoever changes the words, and three lamps over the picture.
            Beam("board", P(0, up - 1.86f, -0.42f), V(w - 0.4f, 0.05f, 0.5f), r); foreach (var x in new[] { -2.3f, 0f, 2.3f }) { Beam("iron", P(x, up - 1.92f, -0.3f), V(0.05f, 0.06f, 0.8f), r, 0); Tube("iron", new[] { P(x, up + 1.62f, 0), P(x, up + 2.0f, -0.5f), P(x, up + 1.95f, -1.0f) }, 0.025f, 6, 0.2f, 0); Lathe("iron", P(x, up + 1.96f, -1.0f), r * V(0, -1, 0.45f), Line(0, 0.03f, 0.05f, 0.09f, 0.16f, 0.17f), 12, 0); }
            foreach (var x in new[] { -2.1f, 2.1f }) { var q = P(x, 0, 0.2f); posts.Add(V(q.x, 0.2f, q.z)); }
        }
        static void BillLamp(string sign, float s, float side, float broken)
        {
            Turned(s, side, out var p, out var r); Vector3 P(float x, float y, float z) => p + r * V(x, y, z); Out(Shell.Make("Lamp " + sign, P(0.1f, 5.34f, -1.16f), r * V(0, -1.75f, 1f), Lamp.Kind.Always, Styles.Lamp, 22, 9, 134, false, broken, V(0, -0.01f, 0), V(0.2f, 0.03f, 0.2f), "lamp on", false));
        }
        static void Out(Lamp l) { l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; if (l.glass != null) l.glass.renderingLayerMask = Map.Outdoors; }

        /// <summary>The long board on the hall before the gate: everybody who was employee of the year.</summary>
        static readonly Vector3 mural = new Vector3(2.66f, 5.9f, -62f); const float muralLong = 27f;
        static void Mural()
        {
            var room = mural + V(-6, 0, 0); Beam("board", mural + V(0.05f, 0, 0), V(0.08f, 3.5f, muralLong + 0.1f), null, 1, room); Face(Mat("Mural_Years"), mural + V(-0.004f, 0, 0), V(0, 0, -muralLong), V(0, 3.375f, 0), room, 0, true); foreach (var y in new[] { -1, 1 }) Beam("whitepaint", mural + V(0, y * 1.76f, 0), V(0.16f, 0.16f, muralLong + 0.34f), null, 0, room); foreach (var s in new[] { -1, 1 }) Beam("whitepaint", mural + V(0, 0, s * (muralLong / 2 + 0.08f)), V(0.16f, 3.68f, 0.16f), null, 0, room);
            for (int i = -2; i <= 2; i++) { var a = mural + V(0, 1.8f, i * 5.6f); Tube("iron", new[] { a, a + V(-0.5f, 0.42f, 0), a + V(-1.25f, 0.36f, 0) }, 0.025f, 6, 0.2f, 0); Lathe("iron", a + V(-1.25f, 0.37f, 0), V(0.4f, -1, 0), Line(0, 0.03f, 0.05f, 0.09f, 0.16f, 0.18f), 12, 0); }
        }

        // ---------- Merry Gas ----------

        static Vector3 GasAt(float x, float y, float z, out Quaternion q) { var o = Road.At(gas, out q); var p = o + q * V(x, 0, z); p.y = o.y + y; return p; }
        static void Gas()
        {
            GasAt(0, 0, 0, out var q); Vector3 P(float x, float y, float z) => GasAt(x, y, z, out _); void B(string look, float x, float y, float z, float w, float h, float d, int shadow = 1, Quaternion? t = null) => Beam(look, P(x, y, z), V(w, h, d), q * (t ?? Quaternion.identity), shadow); void Post(float x, float z, float r) { var p = P(x, 0, z); posts.Add(V(p.x, r, p.z)); }
            B("wall concrete", 12.6f, -0.72f, 0, 15.4f, 1.6f, 25f, 0); float g = 0.08f; for (int i = 0; i < 3; i++) B("soot", 9.4f, g + 0.004f, -7f + i * 6.2f, 5.2f, 0.01f, 2.2f, 0);
            // The shop. The door is boarded up, the window is not.
            B("whitepaint", 18f, g + 1.6f, 1f, 4.4f, 3.2f, 9f); B("wall slab", 18f, g + 3.26f, 1f, 4.9f, 0.16f, 9.6f); B("redpaint", 15.76f, g + 2.72f, 1f, 0.06f, 0.42f, 9.02f); B("wall slab", 15.76f, g + 0.2f, 1f, 0.08f, 0.4f, 9.04f, 0); var left = q * Vector3.left; var room = P(18, 1.5f, 1); var rnd = new System.Random(31);
            Window(P(15.78f, g + 1.5f, 3.1f), left, 3.2f, 1.6f, 1, room, rnd); B("board", 15.75f, g + 1.06f, -1.7f, 0.05f, 2.1f, 1.0f); foreach (var (y, a) in new[] { (0.7f, 8f), (1.3f, -11f), (1.8f, 5f) }) B("wood", 15.71f, g + y, -1.7f, 0.03f, 0.17f, 1.5f, 0, Quaternion.Euler(a, 0, 0)); B("wood", 15.3f, g + 0.24f, 0.2f, 0.4f, 0.07f, 1.5f); foreach (var z in new[] { -0.4f, 0.8f }) B("iron", 15.3f, g + 0.1f, z, 0.36f, 0.21f, 0.05f);
            // Two pumps under a roof on two legs.
            foreach (var z in new[] { -3.4f, 3.4f }) { B("whitepaint", 9.4f, g + 1.95f, z, 0.26f, 3.9f, 0.26f); B("redpaint", 9.4f, g + 0.5f, z, 0.28f, 0.7f, 0.28f, 0); Post(9.4f, z, 0.22f); } B("wall slab", 9.4f, g + 4.05f, 0, 5.6f, 0.34f, 10f); foreach (var z in new[] { -5.03f, 5.03f }) B("redpaint", 9.4f, g + 4.05f, z, 5.66f, 0.36f, 0.06f, 0); foreach (var x in new[] { 6.57f, 12.23f }) B("redpaint", x, g + 4.05f, 0, 0.06f, 0.36f, 10.1f, 0);
            B("wall slab", 9.4f, g + 0.09f, 0, 1.1f, 0.18f, 4.6f, 0); foreach (var z in new[] { -1.1f, 1.1f })
            {
                B("redpaint", 9.4f, g + 0.88f, z, 0.5f, 1.4f, 0.62f); B("whitepaint", 9.4f, g + 1.66f, z, 0.54f, 0.18f, 0.66f); foreach (var s in new[] { -1, 1 }) { B("black", 9.4f + s * 0.252f, g + 1.2f, z, 0.01f, 0.34f, 0.44f, 0); B("bone", 9.4f + s * 0.256f, g + 1.24f, z, 0.01f, 0.1f, 0.36f, 0); }
                Ball("bone", P(9.4f, g + 2.0f, z), V(0.52f, 0.52f, 0.52f), 16, 12); Ball("hazard red", P(9.14f, g + 2.0f, z), V(0.16f, 0.16f, 0.16f), 10, 8, null, null, false, 0); foreach (var e in new[] { -1, 1 }) Ball("black", P(9.16f, g + 2.09f, z + e * 0.1f), V(0.06f, 0.08f, 0.07f), 8, 6, null, null, false, 0);
                Tube("black", new[] { P(9.4f, g + 1.4f, z + 0.32f), P(9.3f, g + 0.7f, z + 0.52f), P(9.3f, g + 0.34f, z + 0.42f), P(9.2f, g + 1.0f, z + 0.33f) }, 0.018f, 6, 0.12f, 0); Post(9.4f, z, 0.4f);
            }
            foreach (var x in new[] { 9.2f, 9.6f }) Tube("iron", new[] { P(x, g + 4.1f, -5.05f), P(x, g + 4.36f, -6.44f) }, 0.018f, 6, 0, 0);
            // The name on the roof, for whoever comes along.
            foreach (var x in new[] { 7.6f, 11.2f }) B("iron", x, g + 4.8f, -4.84f, 0.08f, 1.3f, 0.08f); B("sign back", 9.4f, g + 4.98f, -4.9f, 5.0f, 1.26f, 0.07f); Face(Mat("Sign_Gas"), P(9.4f, g + 4.98f, -4.945f), q * V(4.9f, 0, 0), V(0, 1.2f, 0), P(9.4f, 5, -4.9f), 0, true);
            // Old tires, and the fence behind that keeps nothing in.
            for (int i = 0; i < 4; i++) Lathe("black", P(14.2f + (i % 2) * 0.05f, g + 0.005f + i * 0.2f, -5.6f), Vector3.up, Line(0, 0.22f, 0, 0.33f, 0.04f, 0.38f, 0.15f, 0.38f, 0.19f, 0.33f, 0.19f, 0.22f), 18); Post(14.2f, -5.6f, 0.45f); foreach (var z in new[] { -3.4f, -1.2f, 1, 3.2f, 5.4f }) Post(15.9f, z, 0.6f);
            Merry_(P(6.6f, g, -9.4f), q); Post(6.6f, -9.4f, 0.8f);
        }
        /// <summary>Merry, sawn out of boards and painted, as tall as the roof. The arm that waves is made on its own.</summary>
        static void Merry_(Vector3 p, Quaternion q)
        {
            Vector3 P(float x, float y, float z = 0) => p + q * V(x, y, z); void Oval(string look, float x, float y, float w, float h, float z = 0, float thick = 0.06f, int shadow = 1) => Ball(look, P(x, y, z), V(w, h, thick), 26, 14, null, q, false, shadow);
            foreach (var s in new[] { -1, 1 }) { Beam("sign gold", P(s * 0.42f, 0.55f), V(0.4f, 1.2f, 0.05f), q); Oval("redpaint", s * 0.52f, 0.12f, 0.8f, 0.34f, -0.02f); Oval("sign gold", s * 0.78f, 4.5f, 0.72f, 0.72f); Oval("bone", s * 0.78f, 4.5f, 0.42f, 0.42f, -0.03f); }
            Oval("sign gold", 0, 1.95f, 2.0f, 2.4f); Oval("bone", 0, 1.85f, 1.3f, 1.6f, -0.03f); Oval("sign gold", 0, 3.75f, 2.2f, 2.0f, -0.02f); foreach (var (x, look) in new[] { (-0.38f, "sign blue"), (0.38f, "sign green") }) { Oval("whitepaint", x, 4.05f, 0.56f, 0.64f, -0.05f, 0.05f, 0); Oval(look, x + 0.04f, 4.05f, 0.3f, 0.34f, -0.07f, 0.05f, 0); Oval("black", x + 0.05f, 4.05f, 0.15f, 0.18f, -0.09f, 0.05f, 0); }
            Oval("redpaint", 0, 3.3f, 1.5f, 0.78f, -0.045f, 0.05f, 0); Oval("black", 0, 3.31f, 1.34f, 0.62f, -0.055f, 0.05f, 0); for (int i = -3; i <= 3; i++) Beam("bone", P(i * 0.16f, 3.5f - Mathf.Abs(i) * 0.012f, -0.09f), V(0.145f, 0.2f, 0.02f), q, 0); Ball("hazard red", P(0, 3.72f, -0.1f), V(0.42f, 0.42f, 0.2f), 18, 12, null, q); Beam("redpaint", P(0, 2.82f, -0.06f), V(0.9f, 0.3f, 0.03f), q * Quaternion.Euler(0, 0, 4), 0);
            // The other arm is on the hip. Two struts hold him from behind.
            Tube("sign gold", new[] { P(-0.85f, 2.5f), P(-1.5f, 1.9f), P(-0.85f, 1.35f) }, 0.13f, 8, 0.1f); foreach (var s in new[] { -1, 1 }) Tube("wood", new[] { P(s * 0.5f, 3.2f, 0.05f), P(s * 0.7f, -0.3f, 1.7f) }, 0.05f, 6, 0);
        }

        // ---------- the float in the tree ----------

        static Vector3 StuckAt(out Quaternion q) { var p = Road.At(treeFloat, -9.9f, out var t); q = t * Quaternion.Euler(14, 28, 21); return p + Vector3.up * 4.9f; }
        static void Stuck()
        {
            var c = StuckAt(out var q); Vector3 P(float x, float y, float z) => c + q * V(x, y, z);
            Beam("board", c, V(1.9f, 0.16f, 3.8f), q); foreach (var s in new[] { -1, 1 }) { Beam("cloth red", P(s * 0.96f, -0.24f, 0), V(0.04f, 0.5f, 3.84f), q); Beam("cloth red", P(0, -0.24f, s * 1.92f), V(1.96f, 0.5f, 0.04f), q); } for (int i = 0; i < 8; i++) foreach (var s in new[] { -1, 1 }) Ball("sign gold", P(s * 0.98f, -0.06f, -1.68f + i * 0.48f), V(0.1f, 0.34f, 0.4f), 10, 7, null, q, false, 0);
            foreach (var (x, z) in new[] { (-0.8f, -1.2f), (0.8f, -1.2f), (-0.8f, 1.2f) }) Lathe("iron", P(x, -0.55f, z), q * Vector3.right, Line(-0.05f, 0, -0.05f, 0.3f, 0.05f, 0.3f, 0.05f, 0), 16); Beam("iron", P(0, -0.55f, 1.2f), V(1.7f, 0.06f, 0.06f), q, 0); Beam("iron", P(0, -0.55f, -1.2f), V(1.7f, 0.06f, 0.06f), q, 0);
            Rest(4, P(0, 0.08f, -0.9f), q * Quaternion.Euler(8, 200, 0), 1.7f, 20, q * Vector3.up); Lathe("sign gold", P(0, 0.08f, 0.9f), q * Vector3.up, Line(0, 0.72f, 0.24f, 0.72f, 0.26f, 0.55f, 0.52f, 0.55f, 0.54f, 0.36f, 0.8f, 0.36f, 0.82f, 0), 22); foreach (var x in new[] { -0.85f, 0.85f }) Tube("iron", new[] { P(x, 0.08f, 1.7f), P(x, 1.9f, 1.75f) }, 0.03f, 6, 0); for (int i = 0; i < StuckLamps; i++) Ball("bone", StuckLamp(i), V(0.09f, 0.09f, 0.09f), 8, 6, null, null, false, 0);
            // What is left of the branches it fell through.
            var r = new System.Random(5); for (int i = 0; i < 7; i++) { var from = P(-0.7f + (float)r.NextDouble() * 0.4f, -0.2f, -1.6f + i * 0.5f); Tube("wood", new[] { from, from + V(-0.9f + (float)r.NextDouble() * 0.6f, -0.5f - (float)r.NextDouble() * 0.5f, (float)r.NextDouble() - 0.5f) }, 0.035f, 5, 0); }
        }
        const int StuckLamps = 22; static Vector3 StuckLamp(int i) { var c = StuckAt(out var q); if (i < 14) { int s = i % 2 * 2 - 1; return c + q * V(s * 0.98f, 0.14f, -1.75f + i / 2 * 0.58f); } float f = (i - 14) / 7f; return c + q * V(-0.85f + 1.7f * f, 1.9f - 0.8f * f * (1 - f), 1.75f); }

        // ---------- the tunnel ----------

        const float inner = 4.9f, straight = 2.1f, round = 3.0f, wallHalf = 7.6f, wallTop = 8.9f, deep = 6f;
        static Vector3 T(float ds, float side, float y) { var p = Road.At(tunnel + ds, out var t) + t * Vector3.right * side; p.y += y; return p; }
        static List<Vector2> Arch(float grow) { var l = new List<Vector2> { new Vector2(-inner - grow, -0.8f), new Vector2(-inner - grow, 0.9f) }; for (int i = 0; i <= 14; i++) { float a = Mathf.PI - i * Mathf.PI / 14; l.Add(new Vector2(Mathf.Cos(a) * (inner + grow), straight + Mathf.Sin(a) * (round + grow))); } l.Add(new Vector2(inner + grow, 0.9f)); l.Add(new Vector2(inner + grow, -0.8f)); return l; }
        /// <summary>How high the old railway bank is. The rails run over the road and into the forest on both sides.</summary>
        static float BankHigh(float ds, float side) { float a = Mathf.Abs(side); return 8.1f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(13f, 3f, Mathf.Abs(ds))) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(58, 40, a)); }
        static void Tunnel()
        {
            var a = Arch(0); Road.At(tunnel - deep, out var t0); Road.At(tunnel + deep, out var t1); Vector3 back = t0 * Vector3.back, fwd = t1 * Vector3.forward;
            // Inside: red like a throat at first, then only old bricks.
            const int rings = 6; for (int r = 0; r < rings; r++) { float d0 = -deep + r * 2 * deep / rings, d1 = d0 + 2 * deep / rings; for (int i = 0; i + 1 < a.Count; i++) { var mid = (a[i] + a[i + 1]) / 2; var to = T((d0 + d1) / 2, 0, straight) - T((d0 + d1) / 2, mid.x, mid.y); Quad(r < 2 ? "redpaint" : "wall old brick", T(d0, a[i].x, a[i].y), T(d1, a[i].x, a[i].y), T(d1, a[i + 1].x, a[i + 1].y), T(d0, a[i + 1].x, a[i + 1].y), to, 2); } }
            // The two walls with the hole, and the steps that hold the earth beside them.
            Vector2 Edge(Vector2 p) { if (p.y <= straight + 0.01f) return new Vector2(Mathf.Sign(p.x) * wallHalf, p.y); var d = p - new Vector2(0, straight); float k = Mathf.Min(Mathf.Abs(d.x) > 0.001f ? wallHalf / Mathf.Abs(d.x) : 99, d.y > 0.001f ? (wallTop - straight) / d.y : 99); return new Vector2(d.x * k, straight + d.y * k); }
            foreach (var (ds, look, front) in new[] { (-deep, "sign cream", back), (deep, "wall old brick", fwd) })
            {
                for (int i = 0; i + 1 < a.Count; i++) { Vector2 e0 = Edge(a[i]), e1 = Edge(a[i + 1]); Quad(look, T(ds, a[i].x, a[i].y), T(ds, a[i + 1].x, a[i + 1].y), T(ds, e1.x, e1.y), T(ds, e0.x, e0.y), front, 2); if (Mathf.Abs(e0.x) > wallHalf - 0.01f && e1.y > wallTop - 0.01f || Mathf.Abs(e1.x) > wallHalf - 0.01f && e0.y > wallTop - 0.01f) if ((e0 - e1).sqrMagnitude > 0.01f && Mathf.Abs(e0.y - e1.y) > 0.01f) { float x = Mathf.Sign(e0.x + e1.x) * wallHalf; Quad(look, T(ds, e0.x, e0.y), T(ds, x, wallTop), T(ds, x, wallTop), T(ds, e1.x, e1.y), front, 2); } }
                var q = ds < 0 ? t0 : t1; Beam("wall slab", T(ds, 0, wallTop + 0.1f), V(wallHalf * 2 + 0.5f, 0.24f, 0.8f), q); int way = ds < 0 ? -1 : 1; foreach (var s in new[] { -1, 1 }) foreach (var (d, h) in new[] { (1.1f, 6.4f), (3.3f, 4.2f), (5.5f, 2.2f) }) Beam("wall old brick", T(ds + way * d, s * (wallHalf + 0.1f), h / 2 - 0.6f), V(0.5f, h + 1.2f, 2.24f), q);
            }
            // The face around the hole. The road is his tongue.
            var lip = Arch(0.34f).Skip(1).ToList(); lip.RemoveAt(lip.Count - 1); Tube("hazard red", lip.Select(p => T(-deep - 0.2f, p.x, p.y)).ToArray(), 0.42f, 12, 0); foreach (var i in Enumerable.Range(0, 11)) { float an = Mathf.Lerp(150, 30, i / 10f) * Mathf.Deg2Rad; var p = new Vector2(Mathf.Cos(an) * inner, straight + Mathf.Sin(an) * round); float h = i % 2 == 0 ? 0.8f : 0.66f; if (i == 3) continue; Beam("bone", T(-deep - 0.12f, p.x, p.y - h * 0.32f), V(0.74f, h, 0.3f), t0 * Quaternion.Euler(0, 0, (p.x > 0 ? -1 : 1) * Mathf.Abs(p.x) * 4f)); }
            Vector3 F(float x, float y, float z) => T(-deep - z, x, y); foreach (var s in new[] { -1, 1 }) { Ball("whitepaint", F(s * 3.0f, 7.15f, 0.06f), V(2.3f, 2.5f, 0.7f), 30, 18, null, t0); Ball(s < 0 ? "sign blue" : "sign green", F(s * 2.7f, 6.85f, 0.36f), V(1.15f, 1.3f, 0.3f), 22, 12, null, t0, false, 0); Ball("black", F(s * 2.64f, 6.75f, 0.5f), V(0.6f, 0.7f, 0.16f), 16, 10, null, t0, false, 0); Tube("black", new[] { F(s * 1.7f, 8.3f, 0.2f), F(s * 3.0f, 8.72f, 0.2f), F(s * 4.3f, 8.15f, 0.2f) }, 0.16f, 8, 0.5f, 0); Ball("hazard red", F(s * 5.9f, 4.4f, 0.0f), V(1.9f, 1.9f, 0.5f), 22, 12, null, t0, false, 0); }
            Ball("hazard red", F(0, 6.15f, 0.55f), V(1.9f, 1.8f, 1.8f), 26, 18); var rnd = new System.Random(12); foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 9; i++) { float f = i / 8f; Ball("sign green", F(s * (7.0f + Mathf.Sin(f * 3.1f) * 0.9f), 5.6f + f * 3.9f, 0.1f + (float)rnd.NextDouble() * 0.4f), V(1, 1, 1) * (1.5f + (float)rnd.NextDouble() * 0.7f), 14, 9, null, Quaternion.Euler(i * 40, i * 70, 0)); }
            Beam("wood", F(0, 10.05f, 0.02f), V(6.6f, 1.68f, 0.12f), t0); foreach (var x in new[] { -2.6f, 2.6f }) Beam("iron", F(x, 9.9f, -0.12f), V(0.12f, 2.0f, 0.12f), t0); Face(Mat("Sign_Tunnel"), F(0, 10.05f, 0.09f), t0 * V(6.4f, 0, 0), V(0, 1.6f, 0), F(0, 10, 0), 0, true);
            const float tw = 3.1f; for (int i = 0; i < 7; i++) { float d0 = -deep - 0.4f - i * 1.15f, d1 = d0 - 1.15f; float W(int k) => tw / 2 * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Max(0, k - 4) / 3f, 2))); for (int k = 0; k < 6; k++) { float x0 = k / 3f - 1, x1 = (k + 1) / 3f - 1; Vector3 G(float d, float x) => T(d, x, Road.Ground(tunnel + d, x) + 0.022f); Quad("redpaint", G(d0, x0 * W(i)), G(d0, x1 * W(i)), G(d1, x1 * W(i + 1)), G(d1, x0 * W(i + 1)), Vector3.up, 0); } }
            // The rails on top. Nothing has come along here for years.
            for (float x = -52; x < 52; x += 4) foreach (var d in new[] { -0.72f, 0.72f }) { Vector3 A(float s) => T(d, s, Mathf.Max(0, Mathf.Lerp(0, Road.Ground(tunnel, s), Mathf.InverseLerp(5, 12, Mathf.Abs(s)))) + BankHigh(d, s) + 0.2f); Girder("rail", A(x), A(x + 4.05f), 0.13f, 0.07f); }
            for (float d = -12; d <= 12; d += 1.2f) foreach (var s in new[] { -1, 1 }) { var p = T(d, s * (Mathf.Abs(d) > deep ? wallHalf : inner + 0.45f), 0); posts.Add(V(p.x, 0.5f, p.z)); }
        }
        /// <summary>The earth of the bank, in the same skin as the ground.</summary>
        static void Bank_()
        {
            string path = Root + "/Prefabs/Road bank.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Road bank" }, path); var all = Body("Bank", world); var m = Skin(); var ds = new[] { -13f, -11f, -9f, -7.5f, -6f, -4.5f, -3f, 0, 3, 4.5f, 6, 7.5f, 9, 11, 13 };
            void Piece(string name, float[] d, float[] sides)
            {
                var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>(); int w = sides.Length; foreach (var q in d) foreach (var s in sides) { float g = Mathf.Lerp(0, Road.Ground(tunnel + q, s), Mathf.InverseLerp(5, 12, Mathf.Abs(s))); v.Add(T(q, s, Mathf.Max(g, Mathf.Abs(s) < 9 ? 0 : -9) + BankHigh(q, s) - (Mathf.Abs(q) > 12.9f ? 0.5f : 0.02f))); uv.Add(new Vector2(Mathf.Max(20, Mathf.Abs(s)), 300 + q)); }
                for (int i = 0; i + 1 < d.Length; i++) for (int k = 0; k + 1 < w; k++) { int a = i * w + k; tri.AddRange(new[] { a, a + w, a + 1, a + 1, a + w, a + w + 1 }); }
                var mesh = new Mesh { name = name }; mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateNormals(); mesh.SetTangents(Enumerable.Repeat(new Vector4(1, 0, 0, -1), v.Count).ToList()); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path); var o = Body(name, all).gameObject; o.AddComponent<MeshFilter>().sharedMesh = mesh; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.TwoSided;
            }
            Piece("Bank over the road", ds.Where(x => Mathf.Abs(x) <= deep).ToArray(), new[] { -7.7f, -5, -2.5f, 0, 2.5f, 5, 7.7f }); var far = new[] { 7.7f, 9.5f, 12, 15, 19, 24, 30, 36, 42, 48, 54, 60 }; Piece("Bank right", ds, far); Piece("Bank left", ds, far.Select(x => -x).Reverse().ToArray());
        }

        // ---------- the roof and the bus stop ----------

        /// <summary>The iron frame on the roof of the factory. The head on it is made on its own, because it turns.</summary>
        static void Stand()
        {
            foreach (var x in new[] { -1, 1 }) foreach (var z in new[] { -1, 1 }) Girder("iron", big + V(x * 2.9f, -9.0f, z * 2.7f), big + V(x * 1.9f, -5.1f, z * 1.9f), 0.28f, 0.18f); foreach (var s in new[] { -1, 1 }) { Girder("iron", big + V(-2.6f, -7.8f, s * 2.4f), big + V(2.1f, -5.6f, s * 2.0f), 0.12f, 0.08f); Girder("iron", big + V(2.6f, -7.8f, s * 2.4f), big + V(-2.1f, -5.6f, s * 2.0f), 0.12f, 0.08f); Girder("iron", big + V(s * 2.6f, -7.8f, -2.4f), big + V(s * 2.0f, -5.6f, 2.0f), 0.12f, 0.08f); }
            // Two lamps on long arms over the street, so everybody can see his face.
            foreach (var s in new[] { -1, 1 }) { Girder("iron", big + V(s * 5.2f, -8.7f, -3.8f), big + V(s * 5.2f, -8.3f, -8.3f), 0.12f, 0.08f); Tube("iron", new[] { big + V(s * 5.2f, -7.2f, -4.2f), big + V(s * 5.2f, -8.25f, -8.0f) }, 0.02f, 6, 0, 0); Tube("iron", new[] { big + V(s * 5.2f, -8.9f, -4.2f), big + V(s * 5.2f, -7.2f, -4.2f) }, 0.05f, 8, 0); }
            Lathe("iron", big + V(0, -5.25f, 0), Vector3.up, Line(0, 0, 0, 3.0f, 0.3f, 3.0f, 0.3f, 2.2f, 0.6f, 2.2f, 0.6f, 0), 32);
        }
        static void Stop()
        {
            Vector3 P(float x, float y, float z) => stop + V(x, y, z); foreach (var z in new[] { -2.1f, 2.1f }) foreach (var x in new[] { -0.75f, 0.75f }) Beam("iron", P(x, 1.25f, z), V(0.08f, 2.5f, 0.08f)); Beam("wall corrugated", P(0.05f, 2.56f, 0), V(1.9f, 0.07f, 4.6f), Quaternion.Euler(0, 0, 4)); Beam("board", P(-0.78f, 1.3f, 0), V(0.05f, 2.1f, 4.2f)); foreach (var z in new[] { -2.12f, 2.12f }) Beam("board", P(-0.28f, 1.3f, z), V(1.0f, 2.1f, 0.05f)); Beam("wall slab", P(0, 0.05f, 0), V(1.9f, 0.1f, 4.6f), null, 0);
            Beam("wood", P(-0.36f, 0.5f, 0), V(0.46f, 0.06f, 3.9f)); foreach (var z in new[] { -1.6f, 0, 1.6f }) Beam("iron", P(-0.36f, 0.28f, z), V(0.4f, 0.38f, 0.06f)); Face(Mat("Poster_Sunday"), P(-0.745f, 1.65f, 1.35f), V(0, 0, 0.82f), V(0, 1.16f, 0), P(-1, 1.6f, 1.35f), 0, true); Face(Mat("Note_Cast"), P(-0.745f, 1.72f, -1.45f), V(0, 0, 0.42f), V(0, 0.42f, 0), P(-1, 1.6f, -1.4f), 0, true);
            Tube("pole", new[] { P(3.0f, -0.1f, -2.9f), P(3.0f, 2.9f, -2.9f) }, 0.045f, 8, 0); foreach (var s in new[] { -1, 1 }) Face(Mat("Sign_Bus"), P(3.0f, 2.45f, -2.9f + s * 0.052f), V(-s * 0.8f, 0, 0), V(0, 0.8f, 0), P(3, 2.45f, -2.9f), 0, true); Beam("iron", P(3.0f, 2.45f, -2.9f), V(0.84f, 0.84f, 0.1f), null, 0); posts.Add(V(stop.x + 3, 0.12f, stop.z - 2.9f));
            Block("Bus stop", P(-0.8f, 1.3f, 0), V(0.12f, 2.6f, 4.4f)); Block("Bus stop", P(-0.36f, 0.27f, 0), V(0.5f, 0.54f, 4.0f)); foreach (var z in new[] { -2.12f, 2.12f }) Block("Bus stop", P(-0.28f, 1.3f, z), V(1.0f, 2.6f, 0.1f)); Block("Bus sign", P(3, 1.4f, -2.9f), V(0.12f, 2.8f, 0.12f));
        }

        // ---------- wind and rain ----------

        static readonly Vector3[] poles = { V(28.4f, 5, 8), V(28.6f, 5, 27), V(29f, 5, 42), V(42.6f, 5.2f, 25), V(52, 5, 8), V(52, 5, 34), V(41.6f, 5, 50) };
        /// <summary>The bunting between the poles of the float graveyard. Every line hangs on its own, so the wind can take it.</summary>
        static void Bunting(Transform on)
        {
            foreach (var (a, b) in new[] { (0, 1), (1, 2), (1, 3), (3, 4), (3, 5), (2, 6), (0, 3), (5, 6) })
            {
                Vector3 p = poles[a], r = poles[b]; float L = Vector3.Distance(p, r); int n = Mathf.RoundToInt(L / 0.55f); var t = Body("Bunting", on); t.SetPositionAndRotation(p, Quaternion.LookRotation(r - p)); t.gameObject.AddComponent<Sway>().late = p.x * 0.05f; Vector3 On(float f) => V(0, -3.2f * f * (1 - f) * L / 16, f * L);
                Loose("Line " + a + " " + b, t, () => { Tube("cable", Enumerable.Range(0, 13).Select(i => On(i / 12f)).ToArray(), 0.012f, 4, 0, 0); for (int i = 1; i < n; i++) { if ((i * 7 + a * 3 + b) % 9 == 0) continue; var c = On(i / (float)n); var u = V(0, 0, 0.17f); string look = new[] { "cloth red", "bone", "cloth blue", "felt yellow" }[i % 4]; var tip = c + V(0.05f * Mathf.Sin(i), -0.36f, 0); foreach (var f in new[] { 1, -1 }) Three(Mat(look), c - u, c + u, tip, V(f, 0, 0), c); } });
            }
        }
        /// <summary>The light of his eye, to be seen from the end of the road.</summary>
        static void Searchlight(Transform eye, float down)
        {
            const float far = 74, r0 = 0.5f; float r1 = r0 + far * Mathf.Tan(6.4f * Mathf.Deg2Rad); string path = Root + "/Prefabs/Searchlight.asset"; AssetDatabase.DeleteAsset(path); var mesh = new Mesh { name = "Searchlight" }; var v = new List<Vector3>(); var no = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>(); const int around = 40, long_ = 14;
            for (int k = 0; k <= long_; k++) for (int i = 0; i <= around; i++) { float f = Mathf.Pow(k / (float)long_, 1.6f), a = i * Mathf.PI * 2 / around, r = Mathf.Lerp(r0, r1, f); var o = V(Mathf.Cos(a), Mathf.Sin(a), 0); v.Add(o * r + Vector3.forward * (f * far)); no.Add((o - Vector3.forward * 0.11f).normalized); uv.Add(new Vector2(i / (float)around, f)); if (k < long_ && i < around) { int s = k * (around + 1) + i, u = s + around + 1; tri.AddRange(new[] { s, u, s + 1, s + 1, u, u + 1 }); } }
            mesh.SetVertices(v); mesh.SetNormals(no); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh, path); var t = Body("Searchlight", eye); t.localPosition = V(0, 0, 0.45f); t.localRotation = Quaternion.Euler(down, 0, 0); var up = eye.lossyScale; t.localScale = V(1 / up.x, 1 / up.y, 1 / up.z); t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; var rend = t.gameObject.AddComponent<MeshRenderer>(); rend.sharedMaterial = Saved("searchlight", "Monster Suit/Beam"); rend.shadowCastingMode = ShadowCastingMode.Off; rend.receiveShadows = false; rend.lightProbeUsage = LightProbeUsage.Off; rend.reflectionProbeUsage = ReflectionProbeUsage.Off; rend.renderingLayerMask = Map.Outdoors;
        }
        /// <summary>The drizzle hangs around the viewer on two drums of air, the wind and the far sounds have no place at all.</summary>
        static void Weather_()
        {
            var t = Body("Weather", null); var w = t.gameObject.AddComponent<Weather>(); w.fair = Body("Fairground", t); w.fair.position = V(200, 20, 90); var r = Body("Drizzle", t); string path = Root + "/Prefabs/Rain.asset"; AssetDatabase.DeleteAsset(path); var mesh = new Mesh { name = "Rain" }; var v = new List<Vector3>(); var uv = new List<Vector2>(); var k = new List<Vector2>(); var tri = new List<int>();
            foreach (var (layer, radius, columns) in new[] { (0, 3.3f, 190), (1, 6.4f, 330) }) for (int i = 0; i <= 28; i++) { float a = i / 28f, x = Mathf.Sin(a * Mathf.PI * 2) * radius, z = Mathf.Cos(a * Mathf.PI * 2) * radius; int s = v.Count; for (int y = 0; y <= 1; y++) { v.Add(V(x, y == 0 ? -4 : 5.5f, z)); uv.Add(new Vector2(a * columns, y * 9.5f)); k.Add(new Vector2(layer, y)); } if (i < 28) tri.AddRange(new[] { s, s + 1, s + 2, s + 2, s + 1, s + 3 }); }
            mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetUVs(1, k); mesh.SetTriangles(tri, 0); mesh.bounds = new Bounds(Vector3.zero, V(14, 14, 14)); AssetDatabase.CreateAsset(mesh, path); r.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; w.rain = r.gameObject.AddComponent<MeshRenderer>(); w.rain.sharedMaterial = Saved("rain", "Monster Suit/Rain"); w.rain.shadowCastingMode = ShadowCastingMode.Off; w.rain.receiveShadows = false; w.rain.lightProbeUsage = LightProbeUsage.Off; w.rain.reflectionProbeUsage = ReflectionProbeUsage.Off; w.rain.enabled = false;
        }

        // ---------- what moves and what shines ----------

        static void Alive()
        {
            loose = 0; var on = Body("Sights", world); var was = Shell.lamps; Shell.lamps = Body("Drive lamps", world); BillLamp("else", 122, 8.4f, 0.2f); BillLamp("face", 318, -8.6f, 1.2f); BillLamp("kids", 476, 8.4f, 0); BillLamp("size", 591, 8.6f, 0.4f);
            Bunting(on); Weather_();
            // He still waves.
            var arm = Body("Merrys arm", on); arm.position = GasAt(6.6f, 0.08f, -9.4f, out var q) + q * V(0.86f, 2.5f, -0.02f); arm.rotation = q; Loose("Arm", arm, () => { Tube("sign gold", new[] { Vector3.zero, V(0.6f, 0.5f, 0), V(0.75f, 1.35f, 0) }, 0.14f, 9, 0.2f); Ball("sign gold", V(0.78f, 1.62f, -0.02f), V(0.6f, 0.62f, 0.1f), 20, 12); foreach (var a in new[] { -38f, -12f, 14f, 40f }) Ball("sign gold", V(0.78f, 1.62f, -0.02f) + Quaternion.Euler(0, 0, a) * V(0, 0.38f, 0), V(0.17f, 0.34f, 0.09f), 10, 8, null, Quaternion.Euler(0, 0, a)); }); var w = arm.gameObject.AddComponent<Swinger>(); w.axis = Vector3.forward; w.swing = 24; w.every = 1.15f; w.rest = 2.2f;
            Out(Shell.Make("Gas lamp", GasAt(9.4f, 3.86f, 0, out _), Vector3.down, Lamp.Kind.Always, Styles.Strip, 26, 13, 150, false, 0.9f, V(0, 0, 0), V(0.16f, 0.05f, 1.3f), "lamp cold"));
            // Half of its lamps still burn.
            var fl = Body("Float lamps", on); var bl = fl.gameObject.AddComponent<Blinker>(); bl.groups = Enumerable.Range(0, 3).Select(g => (Renderer)Loose("Bulbs " + g, fl, () => { for (int i = 0; i < StuckLamps; i++) if (i * 7 % 6 == g) Ball(g == 1 ? "lamp red" : "lamp on", StuckLamp(i), V(0.12f, 0.12f, 0.12f), 8, 6, null, null, false, 0); }).GetComponentInChildren<MeshRenderer>()).ToArray();
            var gl = new GameObject("Glow").AddComponent<Light>(); gl.transform.SetParent(fl, false); gl.transform.position = StuckAt(out var fq) + fq * V(0.5f, 1.3f, 0); gl.type = LightType.Point; gl.range = 7; gl.intensity = 5; gl.color = Styles.Lamp; gl.shadows = LightShadows.None; gl.gameObject.AddComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; bl.glow = gl;
            // One stage lamp fell off. It still points at the place it fell from.
            { var at = Road.At(treeFloat - 3.4f, -6.6f, out _) + V(0, 0.22f, 0); Out(Shell.Make("Fallen lamp", at, StuckAt(out _) + V(0, 0.7f, 0) - at, Lamp.Kind.Always, Styles.Lamp, 75, 15, 64, false, 0.7f, V(0, 0, 0), V(0.26f, 0.14f, 0.26f), "lamp on", false)); }
            // Merry of Merry Gas, and his name, for everybody who is short on fuel.
            { GasAt(0, 0, 0, out var gq); Out(Shell.Make("Merry lamp", GasAt(4.9f, 0.3f, -12.9f, out _), gq * V(0.42f, 0.62f, 1f), Lamp.Kind.Always, Styles.Lamp, 46, 11, 84, false, 0.3f, V(0, 0, 0), V(0.22f, 0.12f, 0.22f), "lamp on", false)); Out(Shell.Make("Gas sign lamp", GasAt(9.4f, 4.5f, -6.5f, out _), gq * V(0, 0.42f, 1f), Lamp.Kind.Always, Styles.Lamp, 15, 7, 128, false, 1f, V(0, 0, 0), V(0.5f, 0.07f, 0.14f), "lamp on", false)); }
            // Two lamps over the long board are dead, the one over tonight is not.
            foreach (var (i, broken) in new[] { (-2, 0f), (0, 1.3f), (1, 0.25f) }) Out(Shell.Make("Mural lamp", mural + V(-1.31f, 2.08f, i * 5.6f), V(1f, -1.55f, 0), Lamp.Kind.Always, Styles.Lamp, 24, 8.5f, 132, false, broken, V(0, -0.01f, 0), V(0.2f, 0.03f, 0.2f), "lamp on", false));
            // The face of the tunnel is lit from below, and one lamp is left inside.
            Road.At(tunnel - deep, out var t); Out(Shell.Make("Face lamp", T(-deep - 7f, -5.2f, 0.4f), t * V(0.55f, 0.62f, 1f), Lamp.Kind.Always, Styles.Lamp, 95, 19, 96, true, 0.5f, V(0, 0, 0), V(0.24f, 0.08f, 0.24f), "lamp on", false)); Out(Shell.Make("Throat lamp", T(1.5f, 0.6f, 4.86f), Vector3.down, Lamp.Kind.Always, Styles.Emergency, 9, 9, 140, false, 1.4f, V(0, 0, 0), V(0.3f, 0.06f, 0.16f), "lamp red", false));
            // Merry on the roof. One eye is lit and looks for you.
            var m = Body("Big Merry", on); m.position = big; m.rotation = Quaternion.Euler(0, 182, 0); m.localScale = Vector3.one * 1.5f; var turn = m.gameObject.AddComponent<Swinger>(); turn.swing = 44; turn.every = 17; turn.rest = 5; Loose("Head", m, () =>
            {
                // The same face as in the hall. He sits on his ring, one eye has come loose, and his teeth are too long.
                const float s6 = 6f; Vector3 M(float x, float y, float z) => V(x, y, z) * s6 + V(0, -0.55f, 0); Put("Merry_mid", M(0, 0, 0), Quaternion.identity, Vector3.one * s6, true, At.Origin);
                Ball("bone", M(-0.18f, 0.2f, 0.3f), V(1.16f, 1.16f, 1.16f), 22, 14, null, null, false, 0); Lathe("dye green", M(-0.18f, 0.2f, 0.3f), V(-0.12f, -0.45f, 1), Line(0.47f, 0.34f, 0.53f, 0.26f, 0.57f, 0.14f, 0.59f, 0), 20, 0); Lathe("black", M(-0.18f, 0.2f, 0.3f), V(-0.12f, -0.45f, 1), Line(0.555f, 0.19f, 0.58f, 0.12f, 0.6f, 0), 16, 0); Ball("iron", M(0.18f, 0.252f, 0.235f), V(1.2f, 1.2f, 0.9f), 20, 14, null, null, false, 0);
                Ball("hazard red", M(0, 0.084f, 0.405f), V(1.2f, 1.1f, 1.1f), 24, 16); for (int i = -3; i <= 3; i++) { float a = Mathf.PI / 2 + i * 0.27f; Beam("bone", M(Mathf.Cos(a) * 0.185f, -0.165f + Mathf.Sin(a) * 0.12f, 0.33f - Mathf.Abs(i) * 0.008f), V(0.27f, 0.42f, 0.13f), Quaternion.Euler(0, -i * 7f, i * 6f)); }
                foreach (var s in new[] { -1, 1 }) Lathe("cloth red", V(0, -2.86f, 2.1f), V(s, 0.12f, 0), Line(0, 0.2f, 0.4f, 0.34f, 1.5f, 0.85f, 1.52f, 0), 14);
            });
            var eye = Shell.Make("Merrys eye", big, V(0, 0, 1), Lamp.Kind.Always, new Color(1f, 0.82f, 0.45f), 260, 78, 24, false, 0.12f, V(0, 0, 0), V(0.1f, 0.1f, 0.1f), "lamp on"); eye.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = 1u << 14; eye.transform.SetParent(m, false); eye.transform.localPosition = V(1.08f, 0.96f, 1.62f); eye.transform.localRotation = Quaternion.identity; eye.bulb.transform.localRotation = Quaternion.Euler(17, 0, 0); Searchlight(eye.transform, 17); eye.bulb.transform.localPosition = V(0, 0, 0.6f); var pane = eye.glass.GetComponent<MeshFilter>(); Loose("Lit eye", eye.transform, () => Ball("lamp on", Vector3.zero, V(1.08f, 1.08f, 0.7f), 22, 14, null, null, false, 0)); if (pane != null) pane.transform.localScale = Vector3.one * 0.01f;
            Out(Shell.Make("Roof lamp", big + V(-5.2f, -8.12f, -8.2f), V(0.5f, 0.8f, 0.55f), Lamp.Kind.Always, Styles.Lamp, 230, 26, 84, false, 0.2f, V(0, 0, 0), V(0.34f, 0.14f, 0.34f), "lamp on", false)); Out(Shell.Make("Roof lamp 2", big + V(5.2f, -8.12f, -8.2f), V(-0.5f, 0.8f, 0.55f), Lamp.Kind.Always, Styles.Strip, 80, 26, 84, false, 0f, V(0, 0, 0), V(0.34f, 0.14f, 0.34f), "lamp cold", false));
            // The last window.
            var win = Body("Last window", on); win.position = V(-18.375f, 8.8f, -21.185f); Loose("Pane", win, () => Face(Mat("lit pane"), Vector3.zero, V(2.4f, 0, 0), V(0, 2.2f, 0), V(0, 0, 1), 0, true)); var man = Body("Somebody", win); man.localPosition = V(0.3f, -0.4f, -0.006f); Loose("Shape", man, () => { Beam("black", V(0, -0.36f, 0), V(0.66f, 0.7f, 0.004f), null, 0); Ball("black", V(0, 0.22f, 0), V(0.36f, 0.46f, 0.006f), 16, 10, null, null, false, 0); Beam("black", V(0, 0.42f, 0), V(0.6f, 0.05f, 0.004f), null, 0); Beam("black", V(0, 0.58f, 0), V(0.36f, 0.3f, 0.004f), null, 0); }); win.gameObject.AddComponent<LastWindow>().somebody = man;
            // Three wait at the bus stop. The others only come for the way home.
            var bs = Body("Bus stop", on); var b = bs.gameObject.AddComponent<BusStop>(); b.waiting = new[] { ("SuitRabbit", -1.25f), ("SuitGrin", 0.05f), ("SuitGoat", 1.3f) }.Select(k => { var p = Works.Person(k.Item1, bs); p.transform.SetPositionAndRotation(stop + V(-0.3f, 0.06f, k.Item2), Quaternion.Euler(0, 90, 0)); return p; }).ToArray();
            b.late = new[] { ("SuitGrin", 1.35f, 2.9f, 96f), ("SuitGoat", 1.5f, -0.4f, 84f), ("SuitRabbit", 1.25f, -1.75f, 100f), ("SuitGrin", 1.0f, 4.0f, 110f) }.Select(k => { var p = Works.Person(k.Item1, bs); p.transform.SetPositionAndRotation(stop + V(k.Item2, 0, k.Item3), Quaternion.Euler(0, k.Item4, 0)); return p; }).ToArray(); b.names = b.late.Select(p => { var tag = Body("Name", p.transform); tag.localPosition = V(0, 1.18f, 0.27f); Loose("Tag", tag, () => { Beam("paper", V(0, 0, -0.008f), V(0.5f, 0.17f, 0.01f), null, 0); }); return Works.Write(tag, V(0, 0, 0.004f), 0, 0.075f); }).ToArray(); foreach (var p in b.late) p.gameObject.SetActive(false);
            Out(Shell.Make("Bus stop lamp", stop + V(0.1f, 2.46f, 0.3f), Vector3.down, Lamp.Kind.Always, Styles.Strip, 5, 6, 140, false, 1.1f, V(0, 0, 0), V(0.1f, 0.05f, 0.9f), "lamp cold", false)); Shell.lamps = was;
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The way to the factory: the road, the forest, the dead industrial area and the front of the Costume Works.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Outside
    {
        static System.Random dice; static float D(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble()); static Transform world;
        /// <summary>Where a place in the industrial area is. The road runs straight there, so it can be measured from the gate.</summary>
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static Transform Build()
        {
            dice = new System.Random(417); world = Body("Road world", null); solids = Body("Grounds", null); var old = level; level = world; cell = 46f;
            posts.Clear(); Ground(); Land(); Bank_(); Earth(); Things();
            Save("Road world", world, false); foreach (var r in world.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Map.Outdoors; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); }
            Lamps(); Alive(); Trees(); var o = world.gameObject.AddComponent<OpenAir>(); o.woods = world.GetComponentInChildren<Woods>(); o.sky = Sky(); o.look = Air(); o.night = Factory.NightSky(); o.dark = Factory.Dark(); level = old; cell = 13f; return world;
        }

        static void Things() { Street(); Poles(); Edges(); Town(); Gaps(); Front(); Signs(); FarTrees(); Grounds(); Drive(); }
        /// <summary>Only the pieces, for the check. Nothing is saved.</summary>
        public static void Draw(Transform on) { dice = new System.Random(417); world = on; solids = Body("Grounds", on); cell = 46f; posts.Clear(); Things(); cell = 13f; }

        // ---------- the ground ----------

        static readonly float[] across = { 0, 1.7f, 3.3f, 3.9f, 4.6f, 5.4f, 6.1f, 6.9f, 7.9f, 9.4f, 11.5f, 14.5f, 19f, 26f, 36f, 52f };
        /// <summary>Things a car can hit that are not trees: x, how thick, z.</summary>
        static readonly List<Vector3> posts = new List<Vector3>();
        /// <summary>Solid ground in front of the gate, for people on foot. It ends in an invisible wall, you came by car.</summary>
        static void Street() { Solid("Street", V(-9, -0.47f, -46), V(70, 1, 20.4f)); Solid("End of the street", V(-9, 2, -52), V(70, 5, 0.5f)); Solid("Side of the street", V(0, 2, -44), V(0.5f, 5, 17)); Solid("Side of the street", V(-20.4f, 2, -48.1f), V(0.5f, 5, 8.8f)); Solid("Side of the street", V(-20.4f, 2, -38.6f), V(0.5f, 5, 5.2f)); }

        static void Ground()
        {
            string path = Root + "/Prefabs/Road ground.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Road ground" }, path); var all = Body("Ground", world); var m = Skin();
            var side = across.Skip(1).Reverse().Select(q => -q).Concat(across).ToArray(); int w = side.Length; const float step = 2.5f, piece = 60f;
            Vector3 At(float s, float a) { var p = Road.At(s, out var t); var q = p + t * Vector3.right * a; q.y = p.y + Road.Ground(s, a); return q; }
            for (float from = Road.Before; from < Road.Length - 0.01f; from += piece)
            {
                float to = Mathf.Min(from + piece, Road.Length); int n = Mathf.CeilToInt((to - from) / step); var v = new List<Vector3>(); var nn = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var tri = new List<int>();
                for (int i = 0; i <= n; i++) { float s = Mathf.Lerp(from, to, i / (float)n); foreach (var a in side) { v.Add(At(s, a)); uv.Add(new Vector2(a, s)); var dx = At(s, a + 0.3f) - At(s, a - 0.3f); var dz = At(Mathf.Min(s + 0.5f, Road.Length), a) - At(s - 0.5f, a); nn.Add(Vector3.Cross(dz, dx).normalized); var r = dx.normalized; t.Add(new Vector4(r.x, r.y, r.z, -1)); } }
                for (int i = 0; i < n; i++) for (int k = 0; k < w - 1; k++) { int q = i * w + k; tri.AddRange(new[] { q, q + w, q + 1, q + 1, q + w, q + w + 1 }); }
                var mesh = new Mesh { name = "Ground " + from }; mesh.SetVertices(v); mesh.SetNormals(nn); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path); var g = Body(mesh.name, all).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = m; g.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        // ---------- everything beyond the forest ----------

        /// <summary>How far a point is from the road, and for the land behind the factory how far from its walls.</summary>
        static float Off(Vector3 p, out float s, out float side)
        {
            s = Road.Near(p); if (p.z > Road.Gate.z - 0.5f) { float dx = Mathf.Max(0, Mathf.Abs(p.x + 9) - 77), dz = Mathf.Max(0, p.z - 82); side = Mathf.Sign(p.x + 9) * 52; return 52 + Mathf.Sqrt(dx * dx + dz * dz); }
            var c = Road.At(s, out _); side = Road.Side(p, s); return Mathf.Sqrt((p.x - c.x) * (p.x - c.x) + (p.z - c.z) * (p.z - c.z));
        }
        static float High(Vector3 p, out float s, out float far)
        {
            far = Off(p, out s, out float side); s = Mathf.Clamp(s, Road.Before, Road.Length); float edge = Road.At(s, out _).y + Road.Ground(s, Mathf.Clamp(side, -52, 52)); float rise = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(62, 200, far));
            return Mathf.Lerp(edge - (far < 50 ? 1.4f : 0.12f), 0, rise * 0.6f) + rise * (9 + 34 * Mathf.PerlinNoise(p.x * 0.0085f + 40, p.z * 0.0085f + 90)) + Mathf.InverseLerp(56, 90, far) * 1.6f * (Mathf.PerlinNoise(p.x * 0.06f + 7, p.z * 0.06f + 3) - 0.4f);
        }
        /// <summary>The land goes on past the strip beside the road and rises into hills. So there is never an edge, only a dark line against the sky.</summary>
        static void Land()
        {
            const float cell = 12, block = 10, wide = 235; float x0 = 1e9f, x1 = -1e9f, z0 = 1e9f; for (float s = Road.Before; s <= Road.Length; s += 5) { var p = Road.At(s, out _); x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.z); } x0 -= wide; x1 += wide; z0 -= 20; const float z1 = 200;
            string path = Root + "/Prefabs/Land.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Land" }, path); var all = Body("Land", world); var m = Skin(); int nx = Mathf.CeilToInt((x1 - x0) / cell), nz = Mathf.CeilToInt((z1 - z0) / cell); var at = new Vector3[nx + 1, nz + 1]; var far = new float[nx + 1, nz + 1]; var along = new float[nx + 1, nz + 1];
            for (int i = 0; i <= nx; i++) for (int k = 0; k <= nz; k++) { var p = new Vector3(x0 + i * cell, 0, z0 + k * cell); p.y = High(p, out along[i, k], out far[i, k]); at[i, k] = p; }
            Vector3 Up(int i, int k) { int a = Mathf.Max(i - 1, 0), b = Mathf.Min(i + 1, nx), c = Mathf.Max(k - 1, 0), d = Mathf.Min(k + 1, nz); return Vector3.Cross(at[i, d] - at[i, c], at[b, k] - at[a, k]).normalized; }
            for (int bi = 0; bi < nx; bi += (int)block) for (int bk = 0; bk < nz; bk += (int)block)
            {
                var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var tri = new List<int>(); var map = new Dictionary<(int, int), int>();
                int V(int i, int k) { if (map.TryGetValue((i, k), out int q)) return q; map[(i, k)] = q = v.Count; v.Add(at[i, k]); var u = Up(i, k); n.Add(u); var r = Vector3.Cross(u, Vector3.forward).normalized; t.Add(new Vector4(r.x, r.y, r.z, -1)); uv.Add(new Vector2(Mathf.Max(far[i, k], 20), Mathf.Min(along[i, k], 600))); return q; }
                for (int i = bi; i < Mathf.Min(bi + block, nx); i++) for (int k = bk; k < Mathf.Min(bk + block, nz); k++)
                {
                    float near = Mathf.Min(Mathf.Min(far[i, k], far[i + 1, k]), Mathf.Min(far[i, k + 1], far[i + 1, k + 1])), most = Mathf.Max(Mathf.Max(far[i, k], far[i + 1, k]), Mathf.Max(far[i, k + 1], far[i + 1, k + 1])); if (most < 46 || near > wide) continue; if (at[i, k].z > -39 && most <= 52.01f) continue;
                    int a = V(i, k), b = V(i, k + 1), c = V(i + 1, k), d = V(i + 1, k + 1); tri.AddRange(new[] { a, b, c, c, b, d });
                }
                if (tri.Count == 0) continue; var mesh = new Mesh { name = "Land " + bi + " " + bk }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path); var g = Body(mesh.name, all).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        /// <summary>The forest farther away than anybody can go: pictures of trees in three rows, the last one along the hills.</summary>
        static void FarTrees()
        {
            var rnd = new System.Random(88); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); var m = Mat("Treeline"); const float w = 64, h = 16; int count = 0;
            void Card(Vector3 p, Vector3 look, float size) { p.y = High(p, out _, out float far); if (far < 50) return; var r = Vector3.Cross(look, Vector3.up).normalized; using (Track("backdrop trees")) Face(m, p + Vector3.up * (h * size * 0.5f - 1.6f), r * w * size, Vector3.up * h * size, p, 0, true); count++; }
            foreach (var (d0, d1, step, size) in new[] { (57f, 64f, 30f, 0.86f), (84f, 98f, 38f, 1.02f), (128f, 150f, 46f, 1.2f) })
                for (float s = Road.Before; s < Road.Length - 6; s += step) foreach (var q in new[] { -1f, 1f })
                {
                    float d = R(d0, d1); var c = Road.At(s + R(-5, 5), out var t); var p = c + t * Vector3.right * d * q; bool town = s > 640; if (town && d < 80) p += t * Vector3.right * q * 22; if (Off(p, out _, out _) < d - 6) continue; Card(p, c - p, size * R(0.92f, 1.1f));
                }
            // Behind the factory, for whoever looks up from the yard.
            for (float a = -100; a <= 100; a += 14) foreach (var d in new[] { 104f, 150f }) { var dir = Quaternion.Euler(0, a, 0) * Vector3.forward; var p = V(-9, 0, -8) + dir * d; Card(p, -dir, d < 120 ? 1 : 1.25f); }
            // Where the straight street ends, for whoever looks back along it: the road bends away and the forest closes behind the bend.
            foreach (var side in new[] { 0f, -52f, 52f }) for (float d = 205; d < 268; d += 3)
            {
                var p = V(-9 + side, 0, -36 - d); bool free = true; for (float x = -32; x <= 32; x += 8) if (Off(p + Vector3.right * x, out _, out _) < 11) free = false; if (!free) continue;
                p.y = High(p, out _, out _); using (Track("backdrop trees")) Face(m, p + Vector3.up * 6.6f, Vector3.left * 64, Vector3.up * 16, p, 0, true); count++; Debug.Log("[MonsterSuit] end of the street closed at " + p); break;
            }
            Debug.Log("[MonsterSuit] far forest: " + count + " pictures");
        }

        static Material Skin()
        {
            var m = Saved("road ground", "Monster Suit/Road"); Texture2D S(string n) => Tex("Surfaces/" + n); m.SetTexture("_TarColor", S("asphalt_02_color")); m.SetTexture("_TarNormal", S("asphalt_02_normal")); m.SetTexture("_TarMask", S("asphalt_02_arm")); m.SetTexture("_SoilColor", S("forrest_ground_03_color")); m.SetTexture("_SoilNormal", S("forrest_ground_03_normal")); m.SetTexture("_StoneColor", S("gravel_floor_color")); m.SetTexture("_StoneNormal", S("gravel_floor_normal")); m.SetTexture("_LeafColor", S("forest_leaves_03_color")); EditorUtility.SetDirty(m); return m;
        }
        static Material Sky() { var m = Saved("night sky", "Monster Suit/Night sky"); EditorUtility.SetDirty(m); return m; }
        static Volume Air()
        {
            var v = Body("Air", world).gameObject.AddComponent<Volume>(); v.isGlobal = true; v.priority = 5; string path = Root + "/Settings/Open air.asset"; var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path); if (p == null) { p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path); }
#if VOLUMETRIC_FOG
            if (!p.TryGet<FogVolumeComponent>(out var fog)) { fog = p.Add<FogVolumeComponent>(); AssetDatabase.AddObjectToAsset(fog, p); } fog.volumetricFogDensity.Override(0.022f); fog.cutoffDistance.Override(60f); fog.analyticFogDensity.Override(0.0135f); fog.analyticFogColor.Override(new Color(0.0135f, 0.0195f, 0.0285f)); EditorUtility.SetDirty(fog);
#endif
            EditorUtility.SetDirty(p); v.sharedProfile = p; return v;
        }

        // ---------- along the road ----------

        static void Poles()
        {
            Vector3? last = null; Quaternion lastTurn = default; int k = 0;
            for (float s = Road.Before + 8; s < 688; s += 41f, k++)
            {
                var p = Road.At(s, -7.9f, out var t); float lean = D(-3f, 3f); var up = Quaternion.AngleAxis(lean, t * Vector3.forward) * Vector3.up; var top = p + up * 7.4f; Tube("pole", new[] { p - up * 0.4f, top }, 0.13f, 9, 0); var arm = t * Quaternion.Euler(0, 0, lean); Beam("pole", p + up * 6.9f, new Vector3(1.7f, 0.11f, 0.12f), arm); foreach (var x in new[] { -0.75f, 0.1f, 0.75f }) Lathe("insulator", p + up * 6.96f + arm * Vector3.right * x, up, Line(0, 0.02f, 0.03f, 0.035f, 0.1f, 0.045f, 0.13f, 0.02f, 0.15f, 0), 8, 0);
                posts.Add(new Vector3(p.x, 0.16f, p.z)); if (k % 3 == 1) Beam("redpaint", p + up * 1.7f + t * new Vector3(0.122f, 0, 0), new Vector3(0.01f, 0.16f, 0.22f), arm, 0);
                if (last != null) foreach (var x in new[] { -0.75f, 0.1f, 0.75f }) { var a = last.Value + lastTurn * Vector3.right * x; var b = p + up * 7.08f + arm * Vector3.right * x; float sag = 1.1f + (x + 1) * 0.2f; var line = Enumerable.Range(0, 9).Select(i => { float f = i / 8f; return Vector3.Lerp(a, b, f) + Vector3.down * sag * 4 * f * (1 - f); }).ToArray(); Tube("cable", line, 0.014f, 3, 0, 0); }
                last = p + up * 7.08f; lastTurn = arm;
            }
        }

        static void Edges()
        {
            // Small white posts with a reflector, the way country roads have them.
            for (float s = Road.Before + 20; s < 670; s += 24f) foreach (var q in new[] { -1f, 1f }) { if (D(0, 1) < 0.22f) continue; var p = Road.At(s + D(-1, 1), q * 4.25f, out var t); var r = t * Quaternion.Euler(D(-9, 9), 0, D(-9, 9)); if (s > 652 || q > 0 && s > 228 && s < 265) continue; Beam("whitepaint", p + r * Vector3.up * 0.4f, new Vector3(0.1f, 0.95f, 0.07f), r); Beam("black", p + r * Vector3.up * 0.72f, new Vector3(0.104f, 0.16f, 0.074f), r, 0); Beam("reflector", p + r * new Vector3(0, 0.72f, -0.04f), new Vector3(0.05f, 0.1f, 0.01f), r, 0); }
            // Fallen things lie the way the ground slopes.
            void Lie(string n, float s, float side, float yaw, float sink = 0.05f, float size = 1) { Vector3 G(float ds, float da) { var g = Road.At(s + ds, out var q); float y = g.y + Road.Ground(s + ds, side + da); g += q * Vector3.right * (side + da); g.y = y; return g; } var p = G(0, 0); Road.At(s, out var t); float reach = n.StartsWith("dead") ? 1.9f : 0.7f; var up = Vector3.Cross(G(reach, 0) - G(-reach, 0), G(0, reach) - G(0, -reach)).normalized; Put(n, p - up * sink, Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0, t.eulerAngles.y + yaw, 0), Vector3.one * size); }
            foreach (var (s, side, yaw) in new[] { (64f, 9.6f, 70f), (212f, -10.4f, 20f), (396f, 9.2f, 110f), (533f, -9.4f, 160f) }) Lie(D(0, 1) < 0.5f ? "dead_tree_trunk" : "dead_tree_trunk_02", s, side, yaw, 0.12f, 1.25f);
            foreach (var (s, side) in new[] { (28f, -9f), (118f, 8.8f), (165f, -11f), (258f, 9.4f), (322f, -8.6f), (441f, 10.5f), (487f, -10f), (601f, 9f) }) Lie(D(0, 1) < 0.5f ? "tree_stump_01" : "tree_stump_02", s, side, D(0, 360), 0.06f, D(0.9f, 1.4f));
            // It came down right behind the car. Nobody goes back this way tonight.
            { var p = Road.At(-51.5f, 9.4f, out var t); Put("Fir1_0", p + Vector3.up * 0.42f, t * Quaternion.Euler(0, 7, 0) * Quaternion.Euler(0, 0, 88.5f), Vector3.one * 1.12f); for (float a = -9.5f; a <= 9.4f; a += 0.7f) { var q = Road.At(-51.5f - (9.4f - a) * -0.12f, a, out _); posts.Add(new Vector3(q.x, 0.5f, q.z)); } Lie("tree_stump_02", -50.6f, 10.6f, 40, 0.1f, 1.3f); }
            // A guard rail where the bank drops, bent where somebody did not make the turn.
            foreach (var (a, b, side) in new[] { (292f, 340f, 4.9f), (500f, 540f, -4.9f) }) { Vector3? was = null; for (float s = a; s <= b; s += 4f) { var p = Road.At(s, side, out var t); float bent = Mathf.Exp(-(s - (a + b) / 2 - 4) * (s - (a + b) / 2 - 4) / 14f); var q = p + t * Vector3.right * Mathf.Sign(side) * bent * 1.1f; Beam("rust", q + Vector3.up * 0.3f, new Vector3(0.09f, 0.95f, 0.12f), t * Quaternion.Euler(0, 0, -Mathf.Sign(side) * bent * 38)); var c = q + Vector3.up * (0.62f - bent * 0.2f) - t * Vector3.right * Mathf.Sign(side) * 0.08f; if (was != null) { var d = c - was.Value; var turn = Quaternion.LookRotation(d); foreach (var (y, z) in new[] { (-0.1f, 0f), (0.1f, 0f), (0f, 0.03f) }) Beam("rail", (c + was.Value) / 2 + turn * new Vector3(z * Mathf.Sign(side), y, 0), new Vector3(0.035f, 0.1f, d.magnitude + 0.04f), turn); } was = c; } }
        }

        static void Signs()
        {
            void Board(string sign, float s, float side, float w, float h, float up, float yaw = 0, float lean = 0)
            {
                var p = Road.At(s, side, out var t); var r = t * Quaternion.Euler(0, yaw, lean); foreach (var x in new[] { -1, 1 }) Tube("pole", new[] { p + r * new Vector3(x * w * 0.38f, -0.3f, 0.06f), p + r * new Vector3(x * w * 0.38f, up + h * 0.5f, 0.06f) }, 0.05f, 7, 0); var c = p + r * new Vector3(0, up, 0); Beam("wood", c + r * Vector3.forward * 0.016f, new Vector3(w, h, 0.03f), r); Face(Mat(sign), c - r * Vector3.forward * 0.004f, r * Vector3.right * w, r * Vector3.up * h, c, 0, true);
            }
            Board("Road_Works", 176, 6.2f, 2.5f, 1.25f, 1.75f, 6, -4); Board("Road_End", 548, 5.6f, 1.05f, 0.7f, 1.9f, 4, 5); Board("Road_Area", 638, 6.4f, 2.8f, 1.1f, 2.0f, 5, 2);
        }

        // ---------- the industrial area ----------

        /// <summary>A long hall beside the road. The front looks at the road, so only that side has windows and doors.</summary>
        static void Hall(string wall, string trim, float x, float z0, float z1, float deep, float h, int roof, bool glass, int door, int seed)
        {
            using var track_ = Track("house");
            // toward the road, away from it
            float q = x > Road.Gate.x ? -1 : 1, mid = (z0 + z1) / 2, L = z1 - z0; Vector3 o = V(q, 0, 0), along = V(0, 0, q); var room = V(x, 2, mid); var rnd = new System.Random(seed); float R() => (float)rnd.NextDouble();
            Face(Mat(wall), V(x, h / 2, mid), along * L, Vector3.up * h, room); foreach (var s in new[] { -1, 1 }) { float z = s < 0 ? z0 : z1; Face(Mat(wall), V(x - q * deep / 2, h / 2, z), V(-s * deep, 0, 0), Vector3.up * h, room); }
            Beam("wall slab", V(x + q * 0.05f, 0.3f, mid), new Vector3(0.14f, 0.7f, L + 0.1f), null, 0, room); Beam(trim, V(x + q * 0.08f, h - 0.1f, mid), new Vector3(0.34f, 0.32f, L + 0.3f), null, 1, room);
            int n = Mathf.Max(2, Mathf.RoundToInt(L / 5f)); float bay = L / n;
            for (int i = 0; i <= n; i++) Beam(trim, V(x + q * 0.1f, h / 2, z0 + i * bay), new Vector3(0.24f, h, 0.42f), null, 1, room);
            for (int i = 0; i < n; i++)
            {
                float z = z0 + (i + 0.5f) * bay;
                if (i == door) { Beam("shutter", V(x + q * 0.06f, 1.9f, z), new Vector3(0.1f, 3.8f, 3.4f), null, 1, room); foreach (var s in new[] { -1, 1 }) Beam("yellow", V(x + q * 0.13f, 1.95f, z + s * 1.78f), new Vector3(0.2f, 3.9f, 0.16f), null, 0, room); Beam("yellow", V(x + q * 0.13f, 3.95f, z), new Vector3(0.24f, 0.26f, 3.8f), null, 0, room); continue; }
                if (!glass) { if (R() < 0.4f) Tube("rust", new[] { V(x + q * 0.2f, 0, z + 1.6f), V(x + q * 0.2f, h, z + 1.6f) }, 0.07f, 7, 0); continue; }
                foreach (var (y0, y1) in h > 8.5f ? new[] { (1.5f, 3.9f), (5.2f, h - 1.3f) } : new[] { (1.7f, h - 1.6f) })
                {
                    float w = bay - 1.5f; Window(V(x + q * 0.02f, (y0 + y1) / 2, z), o, w, y1 - y0, R() < 0.24f ? 2 : R() < 0.45f ? 1 : 0, room, rnd);
                }
            }
            float top = h; if (roof == 0) { Face(Mat("roof felt"), V(x - q * deep / 2, h - 0.25f, mid), V(deep, 0, 0), V(0, 0, L), room, 0); return; }
            if (roof == 1) { foreach (var s in new[] { -1, 1 }) { var a = V(x - q * deep / 2, top + deep * 0.16f, mid); var b = V(x - q * deep / 2 + s * (deep / 2 + 0.5f), top - 0.05f, mid); Face(Mat("wall sheet"), (a + b) / 2, V(0, 0, s * (L + 0.8f)), a - b, room); } foreach (var s in new[] { -1, 1 }) Gable(wall, V(x - q * deep / 2, top, s < 0 ? z0 : z1), deep, deep * 0.16f, s, room); }
            else { int teeth = Mathf.Max(2, Mathf.RoundToInt(L / 6f)); float t = L / teeth; for (int i = 0; i < teeth; i++) Tooth(x, q, z0 + i * t, t, deep, top - 0.1f, 2.1f, wall, room); }
        }
        static void Gable(string wall, Vector3 at, float wide, float high, int s, Vector3 room) => Three(Mat(wall), at + V(-wide / 2, 0, 0), at + V(wide / 2, 0, 0), at + V(0, high, 0), V(0, 0, s), room);
        /// <summary>One tooth of a saw roof: a slope and an upright window.</summary>
        static void Tooth(float x, float q, float z, float t, float deep, float y, float up, string wall, Vector3 room)
        {
            var c = V(x - q * deep / 2, y, z); Face(Mat("roof felt"), c + V(0, up / 2, t / 2), V(deep, 0, 0), V(0, -up, t), room); Face(Mat("night glass"), c + V(0, up / 2, 0), V(deep, 0, 0), V(0, up, 0), room); foreach (var s in new[] { -1, 1 }) { float e = x - q * deep / 2 + s * deep / 2; Three(Mat(wall), V(e, y, z), V(e, y, z + t), V(e, y + up, z), V(s, 0, 0), room); }
            for (float u = 1.5f; u < deep; u += 1.6f) Beam("iron", V(x - q * u, y + up / 2, z - 0.03f), new Vector3(0.07f, up, 0.06f), null, 0, room); Beam("iron", c + V(0, up, 0), new Vector3(deep + 0.2f, 0.12f, 0.16f), null, 1, room);
        }
        static void Three(Material m, Vector3 a, Vector3 b, Vector3 c, Vector3 n, Vector3 room) { if (Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0) (a, b) = (b, a); Corner(m, a, b, c, n, room); }
        /// <summary>A factory window with many small panes. State: 0 whole, 1 some panes gone, 2 boarded up.</summary>
        static void Window(Vector3 c, Vector3 outward, float w, float h, int state, Vector3 room, System.Random rnd)
        {
            var right = Vector3.Cross(Vector3.up, -outward); var turn = Quaternion.LookRotation(-outward); float R() => (float)rnd.NextDouble(); Face(Mat("night glass"), c + outward * 0.012f, right * w, Vector3.up * h, room, 0); Beam("wall slab", c + Vector3.down * (h / 2 + 0.07f) + outward * 0.1f, new Vector3(w + 0.3f, 0.14f, 0.3f), turn, 0, room); foreach (var s in new[] { -1, 1 }) Beam("iron", c + right * s * w / 2 + outward * 0.03f, new Vector3(0.08f, h, 0.08f), turn, 0, room); Beam("iron", c + Vector3.up * h / 2 + outward * 0.03f, new Vector3(w, 0.08f, 0.08f), turn, 0, room);
            int nx = Mathf.Max(2, Mathf.RoundToInt(w / 0.75f)), ny = Mathf.Max(2, Mathf.RoundToInt(h / 0.7f)); for (int i = 1; i < nx; i++) Beam("iron", c + right * (i / (float)nx - 0.5f) * w + outward * 0.025f, new Vector3(0.04f, h, 0.04f), turn, 0, room); for (int i = 1; i < ny; i++) Beam("iron", c + Vector3.up * (i / (float)ny - 0.5f) * h + outward * 0.025f, new Vector3(w, 0.04f, 0.04f), turn, 0, room);
            if (state == 1) for (int i = 0; i < nx; i++) for (int k = 0; k < ny; k++) if (R() < 0.3f) Face(Mat("black"), c + right * ((i + 0.5f) / nx - 0.5f) * w + Vector3.up * ((k + 0.5f) / ny - 0.5f) * h + outward * 0.016f, right * w / nx, Vector3.up * h / ny, room, 0);
            if (state == 2) for (float y = -h / 2 + 0.2f; y < h / 2; y += 0.36f + R() * 0.2f) Beam("board", c + Vector3.up * y + outward * 0.069f, new Vector3(w * (0.9f + R() * 0.16f), 0.22f, 0.03f), turn * Quaternion.Euler(0, 0, R() * 10 - 5), 0, room);
        }

        static void Fence(Vector3 a, Vector3 b, bool broken = false)
        {
            var d = b - a; float L = d.magnitude; int n = Mathf.Max(1, Mathf.RoundToInt(L / 2.6f)); var u = d / L; for (int i = 0; i <= n; i++) { var p = a + d * i / n; Tube("rust", new[] { p + Vector3.down * 0.25f, p + Vector3.up * 2.15f, p + Vector3.up * 2.45f + Vector3.Cross(u, Vector3.up) * 0.22f }, 0.032f, 6, 0.04f); }
            for (int i = 0; i < n; i++) { if (broken && i % 5 == 3) continue; var c = a + d * (i + 0.5f) / n; Face(Mat("Chainlink"), c + Vector3.up * 1.08f, u * L / n, Vector3.up * 2.1f, c, 1); } Tube("rust", new[] { a + Vector3.up * 2.1f, b + Vector3.up * 2.1f }, 0.018f, 5, 0); for (int k = 0; k < 2; k++) { var o = Vector3.up * (2.25f + k * 0.14f) + Vector3.Cross(u, Vector3.up) * (0.073f + k * 0.103f); Tube("cable", new[] { a + o, b + o }, 0.008f, 3, 0, 0); }
        }

        static void Town()
        {
            // East side of the road.
            Hall("wall corrugated", "rust", 3f, -78, -46, 22, 8.2f, 1, false, 2, 3); Hall("wall old brick", "wall slab", 2.4f, -120, -86, 20, 7.4f, 2, true, 5, 11); Hall("wall brick", "wall brick", 4.5f, -192, -150, 24, 10.4f, 0, true, 1, 7);
            for (int i = 0; i < 3; i++) Silo(V(9.5f + (i % 2) * 1.5f, 0, -126.5f - i * 7.6f), 3.1f, 12.5f + i % 2); Fence(V(1.2f, 0, -121), V(1.2f, 0, -149), true); Fence(V(3.5f, 0, -193), V(3.5f, 0, -222));
            // West side.
            Hall("wall old brick", "wall brick", -20.6f, -84, -48, 24, 7.8f, 2, true, 3, 5); Hall("wall sheet", "rust", -21.5f, -116, -92, 18, 6.2f, 1, false, 1, 9); Hall("wall slab", "wall slab", -22f, -194, -150, 26, 11.4f, 0, true, 6, 13); Fence(V(-19.6f, 0, -118), V(-19.6f, 0, -148)); Fence(V(-20.5f, 0, -196), V(-20.5f, 0, -226), true);
            Chimney(V(-37, 0, -66), 27, 1.9f); Chimney(V(17, 0, -171), 22, 1.5f);
            // Containers behind the fence.
            foreach (var (x, y, z, yaw, c) in new[] { (-25f, 0f, -124f, 90f, "band red"), (-25.2f, 0f, -131f, 88f, "band blue"), (-25f, 2.6f, -124.6f, 93f, "band green"), (-26f, 0f, -141f, 70f, "band green") }) Container(V(x, y, z), yaw, c);
            // Kerbs on both sides, with gaps where trucks drove in.
            foreach (var q in new[] { -1f, 1f }) for (float z = -205; z < -39; z += 3f) { if (D(0, 1) < 0.16f) continue; Beam("wall slab", V(Road.Gate.x + q * 4.35f, -0.06f + D(-0.03f, 0.03f), z + 1.5f), new Vector3(0.24f, 0.42f, 2.94f), Quaternion.Euler(D(-1, 1), D(-1, 1), D(-3, 3)), 1); }
            void S(string n, float x, float z, float yaw, float y = 0, float size = 1) => Put(n, V(x, y, z), yaw, size);
            S("concrete_road_barrier", -14.6f, -146, 84); S("concrete_road_barrier", -14.9f, -143.2f, 97); S("concrete_road_barrier_02", -3.6f, -148, 100); S("concrete_road_barrier", -3.2f, -82.4f, 92); S("concrete_road_barrier_02", -15f, -88.4f, 80); S("barrel_03", -1.4f, -80.6f, 0); S("Barrel_01", -0.8f, -81.3f, 40); S("Barrel_02", -18.6f, -85.6f, 0); S("old_tyre", -17.6f, -86.8f, 60); S("wooden_crate_02", 0.6f, -62.4f, 30); S("wooden_crate_01", 0.4f, -62.3f, 50, 0.46f); S("wooden_military_crate", 0.9f, -64.2f, 80); S("trashbag", -18.9f, -60.4f, 0); S("trashbag", -19.2f, -61.2f, 120); S("metal_trash_can", -19.1f, -59f, 0); S("cement_bag", 0.7f, -100.4f, 20); S("cement_bag", 0.8f, -101.3f, 100); S("propane_tank", 1.2f, -115f, 0);
            void Pallet(float x, float z, float yaw) { var r = Quaternion.Euler(0, yaw, 0); for (int i = 0; i < 5; i++) Beam("board", V(x, 0.13f, z) + r * V(-0.5f + i * 0.25f, 0, 0), new Vector3(0.12f, 0.022f, 0.95f), r); foreach (var k in new[] { -0.42f, 0, 0.42f }) Beam("board", V(x, 0.06f, z) + r * V(0, 0, k), new Vector3(1.12f, 0.1f, 0.08f), r); } Pallet(-19.4f, -104, 12); Pallet(1f, -90.6f, 80); Pallet(1.1f, -66.4f, 40);
        }
        /// <summary>What closes the openings between the halls, so that no look ends in nothing: walls with gates, fences, containers, and a second row of halls behind them.</summary>
        static void Gaps()
        {
            float Under(float x, float z) { var p = V(x, 0, z); float s = Road.Near(p), side = Road.Side(p, s); return Road.At(s, out _).y + Road.Ground(s, side); }
            // The second row. It stands wall to wall.
            foreach (var (look, trim, x, z0, z1, deep, h, roof, glass, seed) in new[] {
                ("wall slab", "wall slab", 31f, -99f, -37.5f, 16f, 9.6f, 0, true, 21), ("wall corrugated", "rust", 32f, -162f, -99f, 18f, 10.8f, 1, false, 22), ("wall old brick", "wall slab", 34f, -238f, -162f, 18f, 12.6f, 0, true, 23),
                ("wall brick", "wall slab", -50f, -101f, -37.5f, 16f, 10.4f, 0, true, 24), ("wall sheet", "rust", -48f, -160f, -101f, 18f, 9.4f, 1, false, 25), ("wall old brick", "wall brick", -51f, -238f, -160f, 18f, 13f, 0, true, 26) }) Hall(look, trim, x, z0, z1, deep, h, roof, glass, -1, seed);
            // A yard wall with piers and a closed gate. Gate says where the middle of the gate is, as a z.
            void Wall(string look, float x, float z0, float z1, float h, float gate, bool ajar = false)
            {
                using var track_ = Track("house wall"); float q = x > Road.Gate.x ? -1 : 1; var room = V(x, 2, (z0 + z1) / 2); void Part(float a, float b) { if (b - a < 0.05f) return; Beam(look, V(x, h / 2, (a + b) / 2), new Vector3(0.3f, h, b - a), null, 1, room); Beam("wall slab", V(x, h + 0.06f, (a + b) / 2), new Vector3(0.44f, 0.14f, b - a), null, 1, room); }
                if (gate == 0) Part(z0, z1); else { Part(z0, gate - 2f); Part(gate + 2f, z1); foreach (var s in new[] { -1, 1 }) { Beam(look, V(x, h / 2 + 0.15f, gate + s * 2.2f), new Vector3(0.6f, h + 0.3f, 0.6f), null, 1, room); Beam("wall slab", V(x, h + 0.36f, gate + s * 2.2f), new Vector3(0.74f, 0.14f, 0.74f), null, 1, room); var hinge = V(x, 0, gate + s * 1.93f); var turn = Quaternion.Euler(0, (s < 0 ? 0 : 180) + (ajar && s < 0 ? -58 : 0), 0); Vector3 L(float o, float y) => hinge + turn * V(o * q * -s, y, 0.95f); Beam("wall sheet", L(0.02f, 1.36f), new Vector3(0.07f, 2.6f, 1.9f), turn, 1, room); foreach (var y in new[] { 0.3f, 1.4f, 2.5f }) Beam("rust", L(0.07f, y), new Vector3(0.05f, 0.09f, 1.88f), turn, 0, room); } if (!ajar) Beam("rust", V(x + q * 0.12f, 1.25f, gate), new Vector3(0.05f, 0.1f, 1.1f), null, 0, room); }
            }
            Wall("wall old brick", 3.4f, -46.2f, -36.2f, 3.4f, -41.4f); Wall("wall brick", -20.4f, -48.2f, -36.2f, 3.5f, -42.6f, true); Wall("wall slab", 3f, -86.2f, -77.8f, 3f, -82f); Wall("wall slab", -21f, -92.2f, -83.8f, 2.8f, 0);
            Wall("wall slab", 15.8f, -150, -120, 3.6f, 0); Wall("wall brick", -31f, -150, -116, 3.4f, 0);
            // Containers, one or two high.
            void Stack(float x, float z, float yaw, int high, int c) { string[] looks = { "band red", "band blue", "band green", "rust" }; float low = 9; foreach (var (dx, dz) in new[] { (-2.9f, -1.2f), (2.9f, -1.2f), (-2.9f, 1.2f), (2.9f, 1.2f) }) low = Mathf.Min(low, Under(x + dx, z + dz)); low = Mathf.Min(0, low + 0.012f); for (int i = 0; i < high; i++) Container(V(x + (i * 0.14f), low + i * 2.59f, z + i * 0.2f), yaw + i * 2.4f, looks[(c + i * 3) % 4]); }
            Stack(8.6f, -82f, 1, 2, 0); Stack(-27f, -88f, 91, 2, 1);
            Stack(-26f, -147.4f, 84, 2, 3); Stack(-25f, -134.6f, 90, 1, 3); Stack(-25.4f, -118.4f, 92, 2, 0);
            Stack(8f, -196.5f, 90, 2, 1); Stack(8.4f, -200f, 88, 1, 0); Stack(8f, -206.4f, 93, 2, 2); Stack(8.6f, -213f, 90, 1, 3); Stack(8.2f, -219.4f, 87, 2, 0); Stack(-26f, -198f, 90, 2, 2); Stack(-26.4f, -204.6f, 92, 1, 1); Stack(-26f, -211.4f, 88, 2, 0); Stack(-26.6f, -218f, 90, 2, 3); Stack(-26f, -224.4f, 93, 1, 1);
            Fence(V(3.5f, 0, -222), V(4.6f, 0, -238), true); Fence(V(-20.5f, 0, -226), V(-21.4f, 0, -238));
        }
        static void Silo(Vector3 at, float r, float h)
        {
            Lathe("wall corrugated", at + Vector3.up * 2.4f, Vector3.up, Line(-1.5f, 0.5f, 0, r, h - 2.4f, r, h - 1.1f, 0.5f, h - 0.9f, 0.5f, h - 0.9f, 0), 22); for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; var p = at + V(Mathf.Cos(a), 0, Mathf.Sin(a)) * (r - 0.1f); Girder("rust", p, p + Vector3.up * 3f, 0.18f, 0.16f); } for (float y = 3.4f; y < h - 0.4f; y += 2.2f) Lathe("rust", at + Vector3.up * y, Vector3.up, Line(0, r, 0, r + 0.05f, 0.09f, r + 0.05f, 0.09f, r), 22, 0);
            var l = at + V(-r - 0.12f, 0, 0); foreach (var s in new[] { -0.22f, 0.22f }) Tube("rust", new[] { l + V(0, 0.2f, s), l + V(0, h, s) }, 0.02f, 5, 0, 0); for (float y = 3.44f; y < h - 1.2f; y += 4.4f) foreach (var s in new[] { -0.22f, 0.22f }) Beam("rust", at + V(-r - 0.03f, y, s), new Vector3(0.24f, 0.04f, 0.04f), null, 0); for (float y = 0.4f; y < h; y += 0.36f) Tube("rust", new[] { l + V(0, y, -0.22f), l + V(0, y, 0.22f) }, 0.013f, 4, 0, 0);
        }
        static void Chimney(Vector3 at, float h, float r) { Lathe("wall old brick", at, Vector3.up, Line(0, r * 1.15f, 1.6f, r * 1.12f, 1.6f, r, h - 1.6f, r * 0.66f, h - 1.6f, r * 0.76f, h - 0.7f, r * 0.8f, h - 0.7f, r * 0.7f, h, r * 0.7f, h, r * 0.5f), 18); for (float y = 5; y < h - 2; y += 5) Lathe("rust", at + Vector3.up * y, Vector3.up, Line(0, Mathf.Lerp(r, r * 0.66f, y / h), 0, Mathf.Lerp(r, r * 0.66f, y / h) + 0.04f, 0.12f, Mathf.Lerp(r, r * 0.66f, y / h) + 0.04f, 0.12f, 0.5f), 18, 0); }
        /// <summary>A shipping container, see ArtSource/Costume Works/container.py. Red, blue, green or rust.</summary>
        static void Container(Vector3 at, float yaw, string look, bool far = false) => Put("Container_" + look.Replace("band ", "") + (far ? "_far" : ""), at, yaw);

        // ---------- the front of the factory ----------

        static void Front()
        {
            // The yard wall from the street, and the same wall going on to both sides.
            var room = V(-9, 2, -40); void Wall(float x0, float x1, float h, string look) { Face(Mat(look), V((x0 + x1) / 2, h / 2, -36.15f), V(x1 - x0, 0, 0), Vector3.up * h, V((x0 + x1) / 2, 2, -40), 2); Beam("wall slab", V((x0 + x1) / 2, h + 0.06f, -36f), new Vector3(x1 - x0, 0.14f, 0.5f), null, 1, V((x0 + x1) / 2, 2, -40)); for (float x = x0 + 2.4f; x < x1 - 1; x += 4.2f) Beam(look, V(x, h / 2, -36.2f), new Vector3(0.5f, h, 0.2f), null, 1, V((x0 + x1) / 2, 2, -40)); }
            Wall(-24.4f, -11.9f, 4.2f, "wall brick"); Wall(-6.1f, 6.4f, 4.2f, "wall brick"); Wall(6.4f, 68, 3.4f, "wall old brick"); Wall(-86, -31.2f, 3.4f, "wall old brick"); Wall(-28.2f, -24.4f, 3.4f, "wall old brick");
            foreach (var s in new[] { -1, 1 }) { float x = -9 + s * 2.95f; Beam("wall brick", V(x, 2.4f, -36), new Vector3(0.8f, 4.8f, 0.8f), null, 1, room); Beam("wall slab", V(x, 4.88f, -36), new Vector3(1.0f, 0.18f, 1.0f), null, 1, room); Lathe("wall slab", V(x, 4.96f, -36), Vector3.up, Line(0, 0.3f, 0.12f, 0.36f, 0.3f, 0.3f, 0.45f, 0.12f, 0.48f, 0), 14); }
            // The name of the company in iron over the gate.
            Girder("iron", V(-11.6f, 5.05f, -36), V(-6.4f, 5.05f, -36), 0.16f, 0.12f); Girder("iron", V(-11.6f, 5.85f, -36), V(-6.4f, 5.85f, -36), 0.12f, 0.1f); foreach (var x in new[] { -11.6f, -10.3f, -7.7f, -6.4f }) Beam("iron", V(x, 5.45f, -36), new Vector3(0.07f, 0.8f, 0.07f), null, 1, room); Beam("sign back", V(-9, 5.45f, -36), new Vector3(4.6f, 0.66f, 0.05f), null, 1, room); Face(Mat("Gate_Name"), V(-9, 5.45f, -36.03f), V(4.6f, 0, 0), V(0, 0.66f, 0), room, 0, true);
            Beam("floor plate", V(-9, -0.004f, -36.02f), V(5.1f, 0.03f, 0.46f), null, 0, room);
            // Two open gates of iron bars.
            foreach (var s in new[] { -1, 1 }) { var hinge = V(-9 + s * 2.5f, 0, -35.8f); var turn = Quaternion.Euler(0, s < 0 ? -78 : 78 + 180 - 180, 0); var dir = Quaternion.Euler(0, s * 12, 0) * Vector3.forward; for (int i = 0; i <= 11; i++) { var p = hinge + dir * (0.08f + i * 0.21f); Tube("iron", new[] { p + Vector3.up * 0.12f, p + Vector3.up * (2.7f + 0.25f * Mathf.Sin(i / 11f * 1.5f)) }, i == 0 || i == 11 ? 0.03f : 0.014f, 6, 0); } foreach (var y in new[] { 0.2f, 1.3f, 2.6f }) Beam("iron", hinge + dir * 1.24f + Vector3.up * y, new Vector3(0.035f, 0.06f, 2.4f), Quaternion.LookRotation(dir), 1, room); }
            Beam("wood", V(-13.4f, 1.9f, -36.235f), new Vector3(1.31f, 0.96f, 0.16f), null, 1, room); Face(Mat("Road_Closed"), V(-13.4f, 1.9f, -36.32f), V(1.25f, 0, 0), V(0, 0.9f, 0), room, 0, true);
            // The factory above the yard: tall dead windows, brick piers, the big painted name and a saw roof.
            var up = V(-9, 9, -23); Face(Mat("wall brick"), V(-5.5f, 8.8f, -21.15f), V(38, 0, 0), V(0, 3.8f, 0), up, 2); Face(Mat("wall brick"), V(9.8f, 3.45f, -21.15f), V(7.4f, 0, 0), V(0, 6.9f, 0), up, 2); Beam("wall slab", V(-5.5f, 10.72f, -21.2f), new Vector3(38.4f, 0.24f, 0.6f), null, 1, up); Beam("wall slab", V(-5.5f, 7.0f, -21.25f), new Vector3(38.2f, 0.2f, 0.26f), null, 1, up); var rnd = new System.Random(77);
            for (int i = 0; i <= 10; i++) Beam("wall brick", V(-24 + i * 3.75f, 7.3f, -21.27f), new Vector3(0.5f, 6.8f, 0.26f), null, 1, up);
            for (int i = 0; i < 10; i++) { float x = -24 + (i + 0.5f) * 3.75f; Window(V(x, 5.45f, -21.16f), Vector3.back, 2.5f, 2.2f, i == 7 ? 2 : i % 3 == 1 ? 1 : 0, up, rnd); if (i < 2 || i > 6) Window(V(x, 8.8f, -21.16f), Vector3.back, 2.5f, 2.3f, i == 8 ? 0 : 1, up, rnd); }
            Beam("sign back", V(-8.05f, 8.85f, -21.45f), new Vector3(15.4f, 2.7f, 0.12f), null, 1, up); Face(Mat("Front_Name"), V(-8.05f, 8.85f, -21.52f), V(15.2f, 0, 0), V(0, 2.5f, 0), up, 0, true);
            for (int i = 0; i < 6; i++) { float x0 = -24 + i * 6.25f; Slope(x0, 6.25f, -21f, -11.5f, 10.4f, 2.3f, up); }
            // The boiler house and its chimney.
            Face(Mat("wall old brick"), V(20.5f, 4.75f, -17.2f), V(15, 0, 0), V(0, 9.5f, 0), up, 2); Face(Mat("wall old brick"), V(13.2f, 4.75f, -19.2f), V(0, 0, 4f), V(0, 9.5f, 0), up, 2); Beam("wall slab", V(20.5f, 9.5f, -17.2f), new Vector3(15.3f, 0.2f, 0.5f), null, 1, up); Chimney(V(20.5f, 5.0f, -12f), 24, 1.7f);
        }
        /// <summary>One tooth of the saw roof on top of the factory, seen from the yard.</summary>
        static void Slope(float x, float w, float z0, float z1, float y, float up, Vector3 room)
        {
            float d = z1 - z0; Three(Mat("wall brick"), V(x, y, z0), V(x + w, y, z0), V(x, y + up, z0), Vector3.back, room); Three(Mat("wall brick"), V(x, y, z1), V(x + w, y, z1), V(x, y + up, z1), Vector3.forward, room); Face(Mat("roof felt"), V(x + w / 2, y + up / 2, (z0 + z1) / 2), V(w, -up, 0), V(0, 0, d), room); Face(Mat("night glass"), V(x, y + up / 2, (z0 + z1) / 2), V(0, 0, -d), V(0, up, 0), room, 0); Beam("iron", V(x, y + up, (z0 + z1) / 2), new Vector3(0.16f, 0.12f, d + 0.2f), null, 1, room);
        }

        static void Lamps()
        {
            var was = Shell.lamps; Shell.lamps = Body("Street lamps", world); int i = 0;
            foreach (var (z, q) in new[] { (-52f, 1f), (-88f, -1f), (-124f, 1f), (-160f, -1f), (-196f, 1f) })
            {
                float x = Road.Gate.x + q * 5.3f; var p = V(x, 0, z); var head = V(x - q * 2.2f, 7.15f, z); posts.Add(new Vector3(p.x, 0.16f, p.z)); Tube("iron", new[] { p, p + Vector3.up * 7.3f, head + Vector3.up * 0.15f }, 0.075f, 9, 1.1f); Beam("iron", head + Vector3.up * 0.06f, new Vector3(0.75f, 0.13f, 0.3f)); Lathe("iron", p, Vector3.up, Line(0, 0.17f, 0.5f, 0.15f, 0.6f, 0.08f), 10); bool burns = i == 0 || i == 3; i++;
                if (!burns) { Face(Mat("black"), head + Vector3.down * 0.01f, V(0.6f, 0, 0), V(0, 0, -0.22f), head, 0); continue; }
                var l = Shell.Make("Road lamp", head, Vector3.down, Lamp.Kind.Always, new Color(1f, 0.72f, 0.42f), 42, 19, 128, true, i == 4 ? 1.6f : 0.25f, V(0, -0.015f, 0), V(0.6f, 0.03f, 0.22f), "lamp on"); l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; l.glass.renderingLayerMask = Map.Outdoors;
            }
            GroundLamps(); var t = Body("Lamp posts", world); Save("Road lamp posts", t, false); foreach (var r in t.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Map.Outdoors; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } Shell.lamps = was;
        }

        // ---------- the forest ----------

        static void Trees()
        {
            var w = Body("Woods", world).gameObject.AddComponent<Woods>(); var kinds = new List<Woods.Kind>(); string keep = Root + "/Prefabs/Woods.asset"; AssetDatabase.DeleteAsset(keep); AssetDatabase.CreateAsset(new Mesh { name = "Woods" }, keep);
            int Kind(string name, float[] until, bool shadow, params string[] models)
            {
                var k = new Woods.Kind { name = name, until = until, shadow = shadow, meshes = new Mesh[models.Length], skins = new Material[models.Length * 2] };
                for (int i = 0; i < models.Length; i++) { var f = Asset(models[i]).GetComponentInChildren<MeshFilter>(); var mesh = f.sharedMesh; var m = f.transform.localToWorldMatrix; if (!m.isIdentity) { var c = new CombineInstance[mesh.subMeshCount]; for (int s = 0; s < c.Length; s++) c[s] = new CombineInstance { mesh = mesh, subMeshIndex = s, transform = m }; var n = new Mesh { name = models[i] }; n.CombineMeshes(c, false, true); AssetDatabase.AddObjectToAsset(n, keep); mesh = n; } k.meshes[i] = mesh; var mats = f.GetComponent<MeshRenderer>().sharedMaterials; for (int s = 0; s < mats.Length && s < 2; s++) k.skins[i * 2 + s] = Mat(mats[s].name); }
                kinds.Add(k); return kinds.Count - 1;
            }
            var firs = Enumerable.Range(0, 4).Select(i => Kind("Fir" + i, new[] { 17f, 52f, 200f }, true, "Fir" + i + "_0", "Fir" + i + "_1", "Fir" + i + "_2")).ToArray(); int G(string n, float far) => Kind(n, new[] { far }, false, n);
            int[] ferns = { G("Fern0", 44), G("Fern1", 44) }, grass = { G("Grass0", 26), G("Grass1", 26), G("Tuft0", 34) }, bush = { G("Shrub0", 62), G("Shrub1", 62), G("Shrub2", 62) }, herbs = { G("Herb0", 28), G("Weed0", 28) }, rocks = Enumerable.Range(0, 5).Select(i => G("RockA" + i, 90)).Concat(Enumerable.Range(0, 4).Select(i => G("RockB" + i, 60))).ToArray();
            var list = new List<(float s, Vector4 p, float size, byte kind)>(); var trunks = new List<Vector3>();
            bool Free(Vector3 p, float s, float keepOff) { float n = Road.Near(p); return Mathf.Abs(Road.Side(p, n)) > keepOff && (Mathf.Abs(n - s) < 25 || Mathf.Abs(Road.Side(p, n)) > 12); }
            bool Add(int kind, float s, float side, float size, float sink = 0) { var p = Road.At(s, side, out _); float turn = D(0, 360); if (Clear(s, side, kinds[kind].until.Length < 3)) return false; list.Add((s, new Vector4(p.x, p.y - sink, p.z, turn), size, (byte)kind)); return true; }
            // Trees: a loose edge, then a dark wall of trunks. They end where the industrial area begins.
            for (float s = Road.Before + 1; s < 706; s += 3.9f) foreach (var q in new[] { -1f, 1f }) for (float a = 8.4f; a < 50; a += a < 20 ? 3.9f : 5f)
            {
                float ss = s + D(-1.8f, 1.8f), side = q * (a + D(-1.6f, 1.6f)); float open = Mathf.PerlinNoise(ss * 0.031f + 5, a * 0.05f + (q > 0 ? 9 : 40)); if (open < 0.24f || ss > 660 && D(0, 1) < (ss - 660) / 45) continue; if (a < 9 && D(0, 1) < 0.35f || D(0, 1) < 0.12f) continue; var p = Road.At(ss, side, out _); if (q < 0 && a < 9.5f && Mathf.Abs(Mathf.Repeat(ss - Road.Before - 8 + 20.5f, 41) - 20.5f) < 2.2f) continue; if (!Free(p, ss, 7.4f) || ss > -56 && ss < -47 && Mathf.Abs(side) < 13) continue;
                int kind = a < 11 && D(0, 1) < 0.5f || D(0, 1) < 0.16f ? 3 : dice.Next(3); float size = D(0.82f, 1.22f); if (Add(firs[kind], ss, side, size, 0.12f) && Mathf.Abs(side) < 16) trunks.Add(new Vector3(p.x, kind == 3 ? 0.12f : 0.26f * size, p.z));
            }
            // The two that caught the float.
            foreach (var (ds, a, k, size) in new[] { (-0.6f, -13.1f, 0, 1.15f), (2.6f, -12.7f, 2, 1.05f), (-3.4f, -14.2f, 1, 1.1f) }) { var p = Road.At(treeFloat + ds, a, out _); list.Add((treeFloat + ds, new Vector4(p.x, p.y - 0.12f, p.z, a * 77), size, (byte)firs[k])); trunks.Add(new Vector3(p.x, 0.26f * size, p.z)); }
            // What grows between them, thick beside the road where there is light.
            for (float s = Road.Before + 1; s < 720; s += 1.25f) foreach (var q in new[] { -1f, 1f })
            {
                for (int i = 0; i < 4; i++) { float a = 5.2f + Mathf.Pow(D(0, 1), 1.6f) * 13f, ss = s + D(-0.6f, 0.6f); float patch = Mathf.PerlinNoise(ss * 0.09f + 70, a * 0.14f + q * 8); var p = Road.At(ss, q * a, out _); if (!Free(p, ss, 4.7f)) continue; if (patch > 0.56f) { if (D(0, 1) < 0.55f) Add(ferns[dice.Next(2)], ss, q * Mathf.Max(a, 5.9f), D(0.8f, 1.5f), 0.02f); } else if (patch < 0.42f) Add(grass[dice.Next(3)], ss, q * a, D(1f, 1.9f), 0.01f); else if (D(0, 1) < 0.4f) Add(herbs[dice.Next(2)], ss, q * a, D(0.9f, 1.6f), 0.01f); }
                if (D(0, 1) < 0.13f) Add(bush[dice.Next(3)], s, q * D(7.6f, 17), D(0.6f, 1.05f), 0.05f); if (D(0, 1) < 0.075f) Add(rocks[dice.Next(5)], s, q * D(8.6f, 20), D(0.35f, 0.95f), 0.25f); if (D(0, 1) < 0.1f) Add(rocks[5 + dice.Next(4)], s, q * D(5.6f, 12), D(0.2f, 0.6f), 0.08f);
            }
            // Weeds along the walls of the industrial area.
            for (float s = 706; s < 896; s += 0.9f) foreach (var q in new[] { -1f, 1f }) { if (D(0, 1) < 0.62f) Add(grass[dice.Next(3)], s, q * (D(0, 1) < 0.6f ? D(4.6f, 6f) : D(8.5f, 11f)), D(0.9f, 1.7f), 0.01f); if (D(0, 1) < 0.1f) Add(herbs[dice.Next(2)], s, q * D(4.8f, 11), D(1f, 1.8f)); }
            foreach (var (s, side, k) in new[] { (716f, 14f, 0), (722f, 19f, 2), (712f, -15f, 1), (724f, -18f, 0), (708f, 9.5f, 3), (842f - 60, 17f, 3) }) Add(firs[k], s, side, D(0.8f, 1), 0.1f);
            Grow((kind, p, size) => list.Add((Road.Length + p.z - Road.Gate.z, new Vector4(p.x, p.y, p.z, D(0, 360)), size, (byte)kind)), firs, grass, ferns, bush, herbs, rocks); var sorted = list.OrderBy(q => q.s).ToList(); w.from = Road.Before - 10; int pieces = Mathf.CeilToInt((Road.Length + 160 - w.from) / Woods.Piece) + 2; w.starts = new int[pieces]; int at = 0; for (int i = 0; i < pieces; i++) { while (at < sorted.Count && sorted[at].s < w.from + i * Woods.Piece) at++; w.starts[i] = at; } w.starts[pieces - 1] = sorted.Count;
            w.kinds = kinds.ToArray(); w.places = sorted.Select(q => q.p).ToArray(); w.sizes = sorted.Select(q => q.size).ToArray(); w.kind = sorted.Select(q => q.kind).ToArray(); foreach (var (x, z, r) in new[] { (-14.6f, -146f, 0.7f), (-14.9f, -143.2f, 0.7f), (-3.6f, -148f, 0.7f), (-3.2f, -82.4f, 0.7f), (-15f, -88.4f, 0.7f), (-1.2f, -81f, 0.6f) }) posts.Add(new Vector3(x, r, z)); w.trunks = trunks.Concat(posts).ToArray(); Debug.Log("[MonsterSuit] forest: " + sorted.Count(q => q.kind < 4) + " trees, " + sorted.Count(q => q.kind >= 4) + " plants and rocks");
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>The four graphics qualities of the engine: Low, Medium, High and Ultra, each with its own render pipeline settings.</summary>
    public static class Setup
    {
        const string Dir = Art.Root + "/Settings";
        public static readonly string[] names = { "Low", "Medium", "High", "Ultra" };

        public static UniversalRenderPipelineAsset Pipeline(int level) => AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Dir + "/" + names[level] + ".asset");

        public static void Run()
        {
            Art.Folder(Dir); Layers();
            var renderer = Renderer();
            for (int i = 0; i < 4; i++)
            {
                string path = Dir + "/" + names[i] + ".asset";
                var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
                if (a == null) { a = UniversalRenderPipelineAsset.Create(renderer); AssetDatabase.CreateAsset(a, path); }
                var s = new SerializedObject(a);
                void B(string n, bool v) => Prop(s, n).boolValue = v; void I(string n, int v) => Prop(s, n).intValue = v; void F(string n, float v) => Prop(s, n).floatValue = v;
                var list = Prop(s, "m_RendererDataList"); list.arraySize = 1; list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
                B("m_RequireDepthTexture", true); B("m_RequireOpaqueTexture", i > 0); B("m_SupportsHDR", true);
                I("m_MSAA", 1); F("m_RenderScale", new[] { 0.67f, 0.77f, 1f, 1f }[i]);
                I("m_UpscalingFilter", i < 2 ? (int)UpscalingFilterSelection.FSR : (int)UpscalingFilterSelection.Auto);
                B("m_MainLightShadowsSupported", true); I("m_MainLightShadowmapResolution", new[] { 1024, 2048, 2048, 4096 }[i]);
                I("m_AdditionalLightsRenderingMode", (int)LightRenderingMode.PerPixel); I("m_AdditionalLightsPerObjectLimit", 8); B("m_AdditionalLightShadowsSupported", true); I("m_AdditionalLightsShadowmapResolution", new[] { 1024, 2048, 2048, 4096 }[i]);
                I("m_AdditionalLightsShadowResolutionTierLow", 256); I("m_AdditionalLightsShadowResolutionTierMedium", i < 3 ? 512 : 1024); I("m_AdditionalLightsShadowResolutionTierHigh", 1024);
                F("m_ShadowDistance", new[] { 22f, 30f, 38f, 50f }[i]); I("m_ShadowCascadeCount", new[] { 2, 2, 2, 4 }[i]); B("m_SoftShadowsSupported", true); I("m_SoftShadowQuality", new[] { 1, 1, 2, 3 }[i]);
                F("m_ShadowDepthBias", 0.6f); F("m_ShadowNormalBias", 0.5f);
                B("m_ReflectionProbeBlending", true); B("m_ReflectionProbeBoxProjection", true); B("m_SupportsLightLayers", true); B("m_SupportsLightCookies", true); B("m_SupportsDynamicBatching", false);
                I("m_ColorGradingMode", (int)ColorGradingMode.HighDynamicRange); B("m_UseFastSRGBLinearConversion", false);
                I("m_LightProbeSystem", 1); B("m_SupportProbeVolumeScenarios", true); B("m_SupportProbeVolumeScenarioBlending", true); I("m_ProbeVolumeSHBands", 1);
                s.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a);
            }
            Quality(); AssetDatabase.SaveAssets();
        }

        /// <summary>One lamp layer for every room. The engine only looks at layers that have a name.</summary>
        public static void Layers()
        {
            var s = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var list = s.FindProperty("m_RenderingLayers"); if (list.arraySize < 31) list.arraySize = 31; list.GetArrayElementAtIndex(14).stringValue = "Moving";
            list.GetArrayElementAtIndex(15).stringValue = "Own body"; foreach (var r in Map.rooms) if (r.index != 14) list.GetArrayElementAtIndex(r.index > 14 ? r.index + 1 : r.index).stringValue = "Room " + r.name; s.ApplyModifiedPropertiesWithoutUndo();
        }

        static SerializedProperty Prop(SerializedObject s, string n) => s.FindProperty(n) ?? throw new System.Exception("no setting " + n);

        /// <summary>One renderer with every effect in it. An effect that a volume switches off costs nothing.</summary>
        static UniversalRendererData Renderer()
        {
            string path = Dir + "/Renderer.asset"; var r = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if (r == null)
            {
                string from = AssetDatabase.FindAssets("PC_Renderer t:UniversalRendererData").Select(AssetDatabase.GUIDToAssetPath).First();
                AssetDatabase.CopyAsset(from, path); r = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            }
            r.renderingMode = RenderingMode.ForwardPlus; r.depthPrimingMode = DepthPrimingMode.Auto; r.intermediateTextureMode = IntermediateTextureMode.Auto;
            Add<ScreenSpaceAmbientOcclusion>(r); Add<StyleFeature>(r).shader = AssetDatabase.LoadAssetAtPath<Shader>(Art.Root + "/Shaders/Style.shader");
#if VOLUMETRIC_FOG
            Add<VolumetricFogRendererFeature>(r);
#endif
            Add<ScreenSpaceReflectionRendererFeature>(r); var decal = Add<DecalRendererFeature>(r); Remove<SurfaceCacheGIRendererFeature>(r);
            var s = new SerializedObject(decal); var set = s.FindProperty("m_Settings"); set.FindPropertyRelative("technique").intValue = 1; set.FindPropertyRelative("maxDrawDistance").floatValue = 30; s.ApplyModifiedPropertiesWithoutUndo();
            foreach (var f in r.rendererFeatures) EditorUtility.SetDirty(f); EditorUtility.SetDirty(r); AssetDatabase.SaveAssets(); return r;
        }

        static void Remove<T>(UniversalRendererData r) where T : ScriptableRendererFeature
        {
            int at = r.rendererFeatures.FindIndex(q => q is T); if (at < 0) return; var f = r.rendererFeatures[at]; var s = new SerializedObject(r); var list = s.FindProperty("m_RendererFeatures"); var map = s.FindProperty("m_RendererFeatureMap");
            list.GetArrayElementAtIndex(at).objectReferenceValue = null; list.DeleteArrayElementAtIndex(at); if (at < map.arraySize) map.DeleteArrayElementAtIndex(at); s.ApplyModifiedPropertiesWithoutUndo(); Object.DestroyImmediate(f, true);
        }

        static T Add<T>(UniversalRendererData r) where T : ScriptableRendererFeature
        {
            var f = r.rendererFeatures.OfType<T>().FirstOrDefault(); if (f != null) return f;
            f = ScriptableObject.CreateInstance<T>(); f.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(f, r); AssetDatabase.TryGetGUIDAndLocalFileIdentifier(f, out string _, out long id);
            var s = new SerializedObject(r); var list = s.FindProperty("m_RendererFeatures"); var map = s.FindProperty("m_RendererFeatureMap");
            list.arraySize++; list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = f; map.arraySize++; map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id; s.ApplyModifiedPropertiesWithoutUndo(); return f;
        }

        static void Quality()
        {
            var o = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]; var s = new SerializedObject(o); var list = s.FindProperty("m_QualitySettings");
            for (int i = 0; i < 4; i++)
            {
                int at = -1; for (int k = 0; k < list.arraySize; k++) if (list.GetArrayElementAtIndex(k).FindPropertyRelative("name").stringValue == names[i]) at = k;
                if (at < 0) { at = list.arraySize; list.InsertArrayElementAtIndex(at); }
                var q = list.GetArrayElementAtIndex(at); q.FindPropertyRelative("name").stringValue = names[i]; q.FindPropertyRelative("customRenderPipeline").objectReferenceValue = Pipeline(i);
                q.FindPropertyRelative("vSyncCount").intValue = 0; q.FindPropertyRelative("skinWeights").intValue = i == 0 ? 2 : 4; q.FindPropertyRelative("globalTextureMipmapLimit").intValue = i == 0 ? 1 : 0; q.FindPropertyRelative("anisotropicTextures").intValue = 1;
                q.FindPropertyRelative("realtimeReflectionProbes").boolValue = false; q.FindPropertyRelative("streamingMipmapsActive").boolValue = true; q.FindPropertyRelative("streamingMipmapsMemoryBudget").floatValue = new[] { 400f, 700f, 1100f, 1800f }[i]; q.FindPropertyRelative("lodBias").floatValue = new[] { 0.7f, 1f, 1.5f, 2f }[i];
            }
            // The first two levels belong to the new project template. They stay in the file, the game only uses its own four.
            s.FindProperty("m_CurrentQuality").intValue = Index(2, list); s.ApplyModifiedPropertiesWithoutUndo();
            QualitySettings.SetQualityLevel(System.Array.IndexOf(QualitySettings.names, "High"), true);
        }
        static int Index(int level, SerializedProperty list) { for (int k = 0; k < list.arraySize; k++) if (list.GetArrayElementAtIndex(k).FindPropertyRelative("name").stringValue == names[level]) return k; return 0; }

        /// <summary>The camera look, one profile for every quality.</summary>
        /// <summary>The look that is there already, without making it again.</summary>
        public static VolumeProfile Now(int level) => AssetDatabase.LoadAssetAtPath<VolumeProfile>(Dir + "/Look " + names[level] + ".asset");
        public static VolumeProfile Look(int level)
        {
            string path = Dir + "/Look " + names[level] + ".asset"; AssetDatabase.DeleteAsset(path);
            var p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path);
            T Add<T>() where T : VolumeComponent { var c = p.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); c.SetAllOverridesTo(false); return c; }
            var tone = Add<Tonemapping>(); tone.mode.Override(TonemappingMode.AgX);
            var bloom = Add<Bloom>(); bloom.threshold.Override(1.1f); bloom.intensity.Override(0.4f); bloom.scatter.Override(0.68f); bloom.highQualityFiltering.Override(level > 1);
            var color = Add<ColorAdjustments>(); color.postExposure.Override(1.5f); color.contrast.Override(8f); color.saturation.Override(4f);
            var split = Add<SplitToning>(); split.shadows.Override(new Color(0.42f, 0.5f, 0.55f)); split.highlights.Override(new Color(0.56f, 0.51f, 0.44f)); split.balance.Override(-10f);
            var lift = Add<LiftGammaGain>(); lift.gamma.Override(new Vector4(1f, 1f, 1f, 0.1f));
            var edge = Add<Vignette>(); edge.intensity.Override(0.26f); edge.smoothness.Override(0.45f);
            var grain = Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Thin1); grain.intensity.Override(0.2f); grain.response.Override(0.8f);
            var lens = Add<ChromaticAberration>(); lens.intensity.Override(0f);
            var bend = Add<LensDistortion>(); bend.intensity.Override(0f);
            var blur = Add<MotionBlur>(); blur.intensity.Override(0f); blur.quality.Override(level > 2 ? MotionBlurQuality.High : MotionBlurQuality.Medium); blur.clamp.Override(0.03f);
            // Reads the bounced light a little in front of a wall, never behind it: no bright patches from the room next door.
            var bounce = Add<ProbeVolumesOptions>(); bounce.normalBias.Override(0.3f); bounce.viewBias.Override(0.3f);
            var ex = Add<ExposureVolume>(); ex.fixedExposure.Override(0f);
#if VOLUMETRIC_FOG
            var fog = Add<FogVolumeComponent>(); fog.analyticFogEnabled.Override(level == 0); fog.analyticFogColor.Override(new Color(0.018f, 0.022f, 0.026f)); fog.analyticFogDensity.Override(0.03f);
            fog.volumetricFogEnabled.Override(level > 0); fog.volumetricFogDensity.Override(0.045f); fog.volumetricFogAlbedo.Override(new Color(0.62f, 0.66f, 0.7f)); fog.anisotropy.Override(0.6f); fog.cutoffDistance.Override(34f); fog.volumeSliceCount.Override(new[] { 32, 40, 64, 96 }[level]); fog.screenResolutionPercentage.Override(new[] { 8f, 9f, 12.5f, 20f }[level]); fog.enableLightCookies.Override(level > 1); fog.volumetricFogMaximumHeight.Override(60f);
#endif
            var ssr = Add<ScreenSpaceReflectionVolumeSettings>(); ssr.mode.Override(level > 1 ? ScreenSpaceReflectionVolumeSettings.ReflectionMode.OpaquesOnly : ScreenSpaceReflectionVolumeSettings.ReflectionMode.Disabled); ssr.minimumSmoothness.Override(0.45f); ssr.smoothnessFadeStart.Override(0.62f); ssr.maxRayLength.Override(14f); ssr.maxRaySteps.Override(level > 2 ? 48 : 24); ssr.objectThickness.Override(0.12f); ssr.clampReflectedColor.Override(true); ssr.maxColorValue.Override(4f);
            EditorUtility.SetDirty(p); return p;
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The part of the building where the show was made: theater, stage, backstage, what lies under them, and the pipe that leads there.</summary>
    public static partial class Shell
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        /// <summary>The smooth slope under steps, or a ramp.</summary>
        static void Slope(Vector3 a, Vector3 b, float w) { var d = b - a; var q = Quaternion.LookRotation(new Vector3(d.x, 0, d.z)); var up = Vector3.Cross(d, q * Vector3.right).normalized; Solid("Slope", (a + b) / 2 - up * 0.1f, new Vector3(w, 0.2f, d.magnitude), Quaternion.LookRotation(d, up)); }
        /// <summary>The four sides of a hole between two floors, seen from inside.</summary>
        static void Shaft(string look, float x0, float x1, float z0, float z1, float y0, float y1, Vector3 room)
        {
            float w = x1 - x0, d = z1 - z0, h = y1 - y0, y = (y0 + y1) / 2, x = (x0 + x1) / 2, z = (z0 + z1) / 2; var up = Vector3.up * h;
            Face(Mat(look), V(x0, y, z), Vector3.forward * d, up, room, 2); Face(Mat(look), V(x1, y, z), Vector3.back * d, up, room, 2); Face(Mat(look), V(x, y, z0), Vector3.left * w, up, room, 2); Face(Mat(look), V(x, y, z1), Vector3.right * w, up, room, 2);
        }
        /// <summary>Heavy cloth in folds, seen from both sides.</summary>
        public static void Drape(string look, Vector3 a, Vector3 b, float bottom, float top, float fold = 0.17f, float deep = 0.075f, Vector3? room = null)
        { using var track_ = Track("drape " + look);
            var d = b - a; int n = Mathf.Max(2, Mathf.RoundToInt(d.magnitude / fold)); var side = Vector3.Cross(Vector3.up, d.normalized) * deep; var up = Vector3.up * (top - bottom); float y = (top + bottom) / 2;
            for (int i = 0; i < n; i++) { var p0 = Vector3.Lerp(a, b, i / (float)n) + side * (i % 2 == 0 ? 1 : -1); var p1 = Vector3.Lerp(a, b, (i + 1) / (float)n) + side * (i % 2 == 0 ? -1 : 1); var c = (p0 + p1) / 2; c.y = y; p0.y = p1.y = 0; Face(Mat(look), c, p1 - p0, up, room ?? c, 2); Face(Mat(look), c, p0 - p1, up, room ?? c, 0); }
        }

        static void Theater()
        {
            const float top = 8f, up = 4f;
            foreach (var x in new[] { -9.8f, 9.8f }) foreach (var z in new[] { 33.6f, 37.2f }) { Tube("wood", new[] { V(x, 0, z), V(x, top, z) }, 0.15f, 14, 0); Lathe("brass", V(x, 0, z), Vector3.up, Line(0, 0.23f, 0.1f, 0.23f, 0.16f, 0.16f), 18); Lathe("brass", V(x, top, z), Vector3.down, Line(0, 0.26f, 0.12f, 0.24f, 0.3f, 0.155f), 18); Solid("Column", V(x, 2, z), V(0.3f, 4, 0.3f)); }
            foreach (var z in new[] { 33.6f, 37.2f, 40.2f }) Girder("wood", V(-12, top - 0.17f, z), V(12, top - 0.17f, z), 0.32f, 0.2f);
            // The balcony hangs over the last rows.
            var room = V(0, 1, 35); Face(Mat("floor wood"), V(0, up, 30.58f), Vector3.right * 23.7f, Vector3.forward * 2.86f, room, 2); Face(Mat("ceiling"), V(0, up - 0.15f, 30.58f), Vector3.right * 23.7f, Vector3.back * 2.86f, room, 0); Solid("Walk", V(0, up - 0.08f, 30.58f), V(23.7f, 0.16f, 2.86f));
            Beam("wood", V(0, up - 0.08f, 32.03f), V(23.7f, 0.26f, 0.08f), null, 1, room); Beam("wall red", V(-0.72f, up + 0.52f, 31.95f), V(22.2f, 0.92f, 0.1f), null, 1, room); Beam("wood", V(-0.72f, up + 1.0f, 31.95f), V(22.26f, 0.07f, 0.2f), null, 1, room); Tube("brass", new[] { V(-11.82f, up + 1.08f, 31.95f), V(10.38f, up + 1.08f, 31.95f) }, 0.022f, 8); Solid("Parapet", V(-0.72f, up + 0.55f, 31.95f), V(22.2f, 1.1f, 0.14f));
            foreach (var x in new[] { -9.8f, -3.5f, 3.5f, 9.8f }) { Tube("wood", new[] { V(x, 0, 31.85f), V(x, up - 0.15f, 31.85f) }, 0.085f, 12, 0); Lathe("brass", V(x, 0, 31.85f), Vector3.up, Line(0, 0.14f, 0.07f, 0.14f, 0.11f, 0.09f), 14); Solid("Post", V(x, 2, 31.85f), V(0.18f, 3.9f, 0.18f)); }
            Stairs(V(11.1f, 0, 39f), V(11.1f, up, 32f), 1.4f);
            // The frame around the stage.
            var front = V(0, 1, 39); foreach (var s in new[] { -1, 1 }) { Beam("wood", V(s * 10.32f, 3.25f, 40.74f), V(0.62f, 6.5f, 0.24f), null, 1, front); Tube("brass", new[] { V(s * 10.06f, 0.02f, 40.6f), V(s * 10.06f, 6.2f, 40.6f) }, 0.035f, 9); Tube("brass", new[] { V(s * 10.58f, 0.02f, 40.6f), V(s * 10.58f, 6.2f, 40.6f) }, 0.022f, 8); Solid("Frame", V(s * 10.32f, 3.25f, 40.74f), V(0.62f, 6.5f, 0.24f)); }
            Beam("wood", V(0, 6.52f, 40.74f), V(21.5f, 0.66f, 0.26f), null, 1, front); Tube("brass", new[] { V(-10.7f, 6.24f, 40.58f), V(10.7f, 6.24f, 40.58f) }, 0.035f, 9); Tube("brass", new[] { V(-10.7f, 6.8f, 40.58f), V(10.7f, 6.8f, 40.58f) }, 0.022f, 8);
            Beam("wood", V(0, 0.965f, 40.9f), V(20.3f, 0.08f, 0.36f), null, 1, front); foreach (var s in new[] { -1, 1 }) Beam("wood", V(s * 10.05f, 3.6f, 41.02f), V(0.12f, 5.3f, 0.36f), null, 1, front); Beam("wood", V(0, 6.25f, 41.02f), V(20.3f, 0.12f, 0.36f), null, 1, front);
            foreach (var s in new[] { -1, 1 }) { for (int i = 0; i < 5; i++) Beam("wood", V(s * 9f, 0.1f * (i + 1), 39.2f + 0.33f * (i + 0.5f)), V(1.6f, 0.2f * (i + 1), 0.33f), null, 1, front); Slope(V(s * 9f, 0, 39.1f), V(s * 9f, 1f, 40.86f), 1.6f); }
        }

        static void Stage()
        {
            var room = V(0, 2, 45);
            // The curtain is open. Its two halves hang at the sides, and black cloth hides the wings.
            foreach (var s in new[] { -1, 1 }) { foreach (var z in new[] { 43.6f, 47.2f }) Drape("cloth black", V(s * 11.8f, 0, z), V(s * 9.9f, 0, z), 1.03f, 7.4f, 0.24f, 0.05f, room); }
            Drape("cloth red", V(-9.95f, 0, 41.2f), V(9.95f, 0, 41.2f), 5.35f, 6.4f, 0.26f, 0.08f, room); Drape("cloth black", V(-11.7f, 0, 48.55f), V(11.7f, 0, 48.55f), 1.03f, 7.6f, 0.3f, 0.06f, room);
            foreach (var z in new[] { 42.3f, 43.6f, 45.4f, 47.2f, 48.55f }) { Tube("iron", new[] { V(-11.9f, 7.62f, z), V(11.9f, 7.62f, z) }, 0.03f, 8); foreach (var x in new[] { -9f, -3f, 3f, 9f }) Tube("cable", new[] { V(x, 7.62f, z), V(x, 9f, z) }, 0.007f, 4, 0, 0); }
            // The square hole of the lift.
            Shaft("wall concrete", -1.2f, 1.2f, 44.8f, 47.2f, -0.3f, 1f, room); foreach (var s in new[] { -1, 1 }) { Solid("Shaft", V(s * 1.27f, 0.2f, 46), V(0.14f, 1f, 2.7f)); Solid("Shaft", V(0, 0.2f, 46 + s * 1.27f), V(2.7f, 1f, 0.14f)); Beam("yellow", V(s * 1.25f, 1.002f, 46), V(0.09f, 0.012f, 2.6f), null, 0, room); Beam("yellow", V(0, 1.002f, 46 + s * 1.25f), V(2.42f, 0.012f, 0.09f), null, 0, room); }
        }

        static void Backstage()
        {
            // From the stage door a landing and a ramp, wide enough for a float.
            Beam("ply", V(13.08f, 0.5f, 45.55f), V(1.85f, 1f, 2.9f)); Solid("Landing", V(13.08f, 0.5f, 45.55f), V(1.85f, 1f, 2.9f)); var a = V(13.08f, 0, 40.4f); var b = V(13.08f, 1f, 44.1f); Beam("ply", (a + b) / 2 + V(0, -0.045f, 0), V(1.85f, 0.07f, (b - a).magnitude), Quaternion.LookRotation(b - a)); foreach (var z in new[] { 41.9f, 43.2f }) Beam("wood", V(13.08f, (z - 40.4f) / 3.7f / 2 - 0.05f, z), V(1.7f, (z - 40.4f) / 3.7f - 0.06f, 0.08f)); Slope(a, b, 1.85f);
            Handrail(V(13.97f, 1, 44.1f), V(13.97f, 1, 47f)); Handrail(V(12.2f, 1, 46.97f), V(13.97f, 1, 46.97f)); Handrail(V(13.97f, 0, 40.5f), V(13.97f, 1, 44.1f));
            // The stairs into the cellar.
            Shaft("floor worn", 12.15f, 13.85f, 32.6f, 37.8f, -0.3f, 0f, V(17, 1, 40)); Handrail(V(13.95f, 0, 32.6f), V(13.95f, 0, 37.86f)); Handrail(V(12.2f, 0, 37.9f), V(13.95f, 0, 37.9f));
        }

        /// <summary>Everything below the floor.</summary>
        static void Under()
        {
            Stairs(V(13, -3, 37.6f), V(13, 0, 32.6f), 1.66f, false); Tube("yellow", new[] { V(12.22f, -2.05f, 37.6f), V(12.22f, 0.95f, 32.6f) }, 0.02f, 7); foreach (var k in new[] { 0.1f, 0.5f, 0.9f }) { var p = Vector3.Lerp(V(12.22f, -2.05f, 37.6f), V(12.22f, 0.95f, 32.6f), k); Tube("iron", new[] { p, p + V(-0.12f, -0.03f, 0) }, 0.012f, 5, 0); }
            foreach (var x in new[] { -4.6f, 4.6f, 8.6f }) foreach (var z in new[] { 41.4f, 45.6f }) { Girder("girder", V(x, -3, z), V(x, -0.42f, z), 0.2f, 0.2f); Beam("iron", V(x, -2.97f, z), V(0.36f, 0.06f, 0.36f)); Solid("Column", V(x, -1.7f, z), V(0.24f, 2.6f, 0.24f)); }
            foreach (var z in new[] { 41.4f, 45.6f }) { Girder("girder", V(-8, -0.42f, z), V(-1.32f, -0.42f, z), 0.24f, 0.18f); Girder("girder", V(1.32f, -0.42f, z), V(12, -0.42f, z), 0.24f, 0.18f); } foreach (var z in new[] { 44.72f, 47.28f }) Girder("girder", V(-1.5f, -0.4f, z), V(1.5f, -0.4f, z), 0.2f, 0.12f);
            // What the lift runs in.
            foreach (var x in new[] { -1.28f, 1.28f }) foreach (var z in new[] { 44.72f, 47.28f }) { Beam("iron", V(x, -1.65f, z), V(0.09f, 2.7f, 0.09f)); Solid("Guide", V(x, -1.65f, z), V(0.12f, 2.7f, 0.12f)); } Beam("hazard red", V(0, -2.994f, 46), V(2.4f, 0.012f, 2.4f), null, 0);
        }

        /// <summary>The pipe from Merry's mouth to the cellar, seen from inside, and what closes it off at both ends.</summary>
        static void Throat()
        {
            Shaft("black", -0.9f, 0.9f, 3.9f, 6.1f, -0.3f, 0f, V(0, 0.5f, 3));
            var ring = new List<Vector3>(); float end = 0; while (Slide.At(end, out _).z < Slide.Mouth + 0.12f) end += 0.05f; for (float d = 0.55f; d < end; d += 0.5f) ring.Add(Slide.At(d, out _) + Vector3.up * (Slide.Radius - 0.06f)); ring.Add(Slide.At(end, out _) + Vector3.up * (Slide.Radius - 0.06f)); Gut("redpaint", ring, Slide.Radius, 18);
            // The other end: a round mouth in the wall of the cellar.
            var m = V(0, -2.02f, 38.17f); Holed("redpaint", m, Vector3.forward, 1.28f, m + V(0, -0.02f, 0), Slide.Radius - 0.01f); var lip = new List<Vector3>(); for (int i = 0; i <= 28; i++) { float a = i * Mathf.PI * 2 / 28; lip.Add(m + V(Mathf.Cos(a) * (Slide.Radius + 0.05f), Mathf.Sin(a) * (Slide.Radius + 0.05f), 0.03f)); } Tube("cloth red", lip, 0.1f, 9, 0);
            Solid("Rail", V(0, -2f, 38.1f), V(1.8f, 1.9f, 0.1f)).gameObject.layer = 2;
        }
        /// <summary>A pipe seen from inside, with ribs.</summary>
        static void Gut(string look, IList<Vector3> path, float radius, int sides)
        { using var track_ = Track("gut");
            Vector3 side = Vector3.right; float L = 0; Vector3[] last = null, lastN = null; float lastL = 0;
            for (int i = 0; i < path.Count; i++)
            {
                var d = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized; side = (side - d * Vector3.Dot(side, d)).normalized; var up = Vector3.Cross(side, d); if (i > 0) L += (path[i] - path[i - 1]).magnitude; float r = radius * (i % 2 == 0 ? 1f : 0.955f);
                var p = new Vector3[sides + 1]; var n = new Vector3[sides + 1]; for (int k = 0; k <= sides; k++) { float a = k * Mathf.PI * 2 / sides; var o = side * Mathf.Cos(a) + up * Mathf.Sin(a); p[k] = path[i] + o * r; n[k] = -o; }
                if (last != null) Skin(look, last, lastN, p, n, lastL, L, d, path[i]); last = p; lastN = n; lastL = L;
            }
        }

        static void Film() { }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>Walls, floors, roofs, stairs, the rail and the lamps. The furniture comes from Furnish.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Shell
    {
        public const float Half = 0.15f;

        public class Gap
        {
            /// <summary>True when the wall runs along x, so line is a z.</summary>
            public bool alongX; public float line, at, w, y, h; public string kind;
            public Vector3 Center => alongX ? new Vector3(at, y, line) : new Vector3(line, y, at);
            public float Yaw => alongX ? 0f : 90f;
        }
        static Gap X(string kind, float x, float z, float w = 1.3f, float h = 2.25f, float y = 0) => new Gap { alongX = true, line = z, at = x, w = w, h = h, y = y, kind = kind };
        static Gap Z(string kind, float x, float z, float w = 1.3f, float h = 2.25f, float y = 0) => new Gap { alongX = false, line = x, at = z, w = w, h = h, y = y, kind = kind };

        public static readonly Gap[] gaps =
        {
            X("door", -17, -1), X("door", -15.5f, -9), Z("arch", -12, 1, 2.6f, 2.8f), X("door", -19, 3), Z("door", -12, 6),
            X("gate", -7, 9, 2.4f, 3.6f), X("door", -1, 9), X("door", 7.5f, 9), Z("gate", 12, -1, 2.4f, 3.6f), Z("door", 12, -6), X("arch", -5, -9, 3f, 3f), X("door", 7, -9), X("window", 10.2f, -9, 2.4f, 1.3f, 1.1f),
            Z("gate", 12, 11, 2.4f, 3.6f), X("door", 20, -3), Z("gate", 2, 14, 2.4f, 3.6f), Z("door", 12, -13), Z("door", 2, -15), X("shutter", -9, -21, 3.4f, 3.4f),
            Z("door", -12, -1.2f, 1.2f, 2.2f, 4), Z("door", -12, 4, 1.2f, 2.2f, 4), X("door", -18, 0, 1.2f, 2.2f, 4), Z("window", -12, -5.8f, 4f, 1.5f, 5f),
            // The way in from the yard, and the gate the car drives through.
            X("door", -21, -9, 1.2f), X("staff", -21, -21, 1.2f), X("open", -9, -36, 5f, 4.2f),
            // North of the old rooms: the foyer, the theater and everything around it. The rail runs through the five gates.
            X("gate", -7, 23, 2.4f, 3.4f), X("gate", -7, 29, 2.4f, 3.4f), X("gate", 7, 19, 2.4f, 3.6f), X("gate", 7, 23, 2.4f, 3.4f), X("gate", 7, 29, 2.4f, 3.4f),
            X("door", -13.4f, 9, 1.2f), Z("door", -12, 25), X("gate", 22.8f, 13, 2f, 3f), X("window", 19.75f, 13, 2.8f, 1.2f, 1.2f), X("gate", 16, 29, 2.4f, 3.2f), Z("door", 12, 26), Z("gate", 12, 45.5f, 2.4f, 3f, 1),
            X("door", -13.5f, 9, 1.2f, 2.2f, 4), Z("door", -12, 30.6f, 1.2f, 2.2f, 4), X("door", -3.5f, 29, 1.2f, 2.2f, 4), X("window", 0, 29, 3f, 1.1f, 5.2f), X("open", 0, 41, 20f, 5.2f, 1),
            // Under the stage.
            Z("arch", 12, 39, 1.5f, 2.2f, -3), Z("door", 12, 44, 1.2f, 2.2f, -3), X("mouth", 0, 38, 1.8f, 1.8f, -2.9f),
            // Out to the scrapyard in the west and the floats in the east.
            Z("door", -22, 16.5f), Z("door", -12, 35), Z("door", 26, 17.5f), Z("door", 22, 45.5f),
        };

        class Skin { public string floor, low, high, top, foot = "iron"; public float band; }
        static Skin S(string floor, string low, float band, string high, string top, string foot = "iron") => new Skin { floor = floor, low = low, band = band, high = high, top = top, foot = foot };
        static readonly Dictionary<string, Skin> skins = new Dictionary<string, Skin>
        {
            { "Hall", S("floor hall", "wall green brick", 1.7f, "wall brick", "ceiling sheet") }, { "Break", S("floor lino", "wall wood", 1.1f, "wall plaster", "ceiling", "wood") }, { "Clock", S("floor tiles", "wall green brick", 1.5f, "wall plaster", "ceiling") }, { "Wash", S("floor wash", "wall tile", 2.1f, "wall plaster", "ceiling") },
            { "Store", S("floor worn", "wall old brick", 0, "wall old brick", "ceiling concrete") }, { "Fitting", S("floor wood", "wall red", 1.4f, "wall peeling", "ceiling concrete", "wood") }, { "Dye", S("floor painted", "wall square", 2.4f, "wall concrete", "ceiling concrete") }, { "Boiler", S("floor worn", "wall concrete", 0, "wall concrete", "ceiling concrete") },
            { "Pattern", S("floor wood", "wall wood", 1.1f, "wall factory", "ceiling concrete", "wood") }, { "Dock", S("floor dock", "wall yellow", 1.2f, "wall slab", "ceiling sheet") }, { "Office", S("floor wood", "wall wood", 1.2f, "wall plaster", "ceiling", "wood") }, { "Records", S("floor lino", "wall green brick", 1.2f, "wall factory", "ceiling") },
            { "Yard", S("floor dock", "wall brick", 0, "wall brick", null) }, { "Entry", S("floor tiles", "wall green brick", 1.3f, "wall peeling", "ceiling") },
            { "Theater", S("floor wood", "wall red", 2.6f, "wall peeling", "ceiling concrete", "wood") }, { "Stage", S("floor wood", "wall old brick", 0, "wall old brick", "ceiling sheet") }, { "Backstage", S("floor worn", "wall wood", 1.4f, "wall old brick", "ceiling sheet") }, { "Foyer", S("floor tiles", "wall red", 1.3f, "wall plaster", "ceiling", "wood") },
            { "Heads", S("floor painted", "wall yellow", 1.4f, "wall factory", "ceiling sheet") }, { "Laundry", S("floor wash", "wall tile", 1.9f, "wall plaster", "ceiling concrete") }, { "Film", S("floor lino", "wall wood", 1.1f, "wall plaster", "ceiling", "wood") }, { "Booth", S("floor wood", "wall wood", 1.1f, "wall peeling", "ceiling", "wood") },
            { "Machines", S("floor worn", "wall concrete", 0, "wall concrete", "ceiling concrete") }, { "Hidden", S("floor wood", "wall wood", 1.1f, "wall plaster", "ceiling concrete", "wood") }, { "Cellar", S("floor worn", "wall old brick", 0, "wall old brick", "ceiling concrete") }, { "Cloak", S("floor wood", "wall red", 1.4f, "wall plaster", "ceiling concrete", "wood") },
        };
        /// <summary>Roof windows: room, from and to on z, from and to on x.</summary>
        static (string, float, float, float, float)[] skylights => Map.Skylights;
        /// <summary>Holes in floors, and in roofs that lie under a floor: room, true for the roof, from and to on x, from and to on z.</summary>
        static readonly (string room, bool roof, float x0, float x1, float z0, float z1)[] holes = { ("Hall", false, -0.9f, 0.9f, 3.9f, 6.1f), ("Backstage", false, 12.15f, 13.85f, 32.6f, 37.8f), ("Cellar", true, 12.15f, 13.85f, 32.6f, 37.8f), ("Stage", false, -1.2f, 1.2f, 44.8f, 47.2f), ("Machines", true, -1.2f, 1.2f, 44.8f, 47.2f) };
        /// <summary>What is left of a floor or a roof around its hole.</summary>
        static IEnumerable<(float x0, float x1, float z0, float z1)> Left(Map.Room r, bool roof)
        {
            var h = holes.FirstOrDefault(q => q.room == r.name && q.roof == roof); if (h.room == null) { yield return (r.x0, r.x1, r.z0, r.z1); yield break; }
            yield return (r.x0, r.x1, r.z0, h.z0); yield return (r.x0, r.x1, h.z1, r.z1); yield return (r.x0, h.x0, h.z0, h.z1); yield return (h.x1, r.x1, h.z0, h.z1);
        }
        /// <summary>Under the sky, but not in the yard, which has walls of its own.</summary>
        static bool Out(Vector3 p) { var r = Map.At(p); return r == null || r.open && r.name != "Yard"; }

        public static void Build()
        {
            foreach (var r in Map.rooms) if (skins.TryGetValue(r.name, out var s)) Room(r, s);
            foreach (var g in gaps) if (g.kind != "open" && g.kind != "mouth") Frame(g);
            Hall(); Rail(); Theater(); Stage(); Backstage(); Under(); Throat(); Film();
        }

        static void Room(Map.Room r, Skin s)
        {
            Vector3 mid = r.Center + Vector3.up; float w = r.x1 - r.x0, d = r.z1 - r.z0;
            // Floor and roof reach under the walls, so no line of light shows.
            foreach (var (x0, x1, z0, z1) in Left(r, false)) if (x1 - x0 > 0.01f && z1 - z0 > 0.01f) { var c = new Vector3((x0 + x1) / 2, r.y, (z0 + z1) / 2); Face(Mat(s.floor), c, Vector3.right * (x1 - x0), Vector3.forward * (z1 - z0), mid, 2); Solid("Floor " + r.name, c + Vector3.down * 0.15f, new Vector3(x1 - x0, 0.3f, z1 - z0)); }
            if (s.top != null) Roof(r, s.top, mid);
            Side(r, s, mid, true, r.z0, 1); Side(r, s, mid, true, r.z1, -1); Side(r, s, mid, false, r.x0, 1); Side(r, s, mid, false, r.x1, -1);
        }

        static void Roof(Map.Room r, string look, Vector3 mid)
        {
            float top = r.y + r.h; var holes = skylights.Where(q => q.Item1 == r.name).OrderBy(q => q.Item2).ToList(); float z = r.z0;
            void Part(float x0, float x1, float z0, float z1) { if (x1 - x0 > 0.01f && z1 - z0 > 0.01f) Face(Mat(look), new Vector3((x0 + x1) / 2, top, (z0 + z1) / 2), Vector3.right * (x1 - x0), Vector3.back * (z1 - z0), mid, 2); }
            if (Shell.holes.Any(q => q.room == r.name && q.roof)) { foreach (var (x0, x1, z0, z1) in Left(r, true)) Part(x0, x1, z0, z1); return; }
            foreach (var (_, a, b, x0, x1) in holes)
            {
                Part(r.x0, r.x1, z, a); Part(r.x0, x0, a, b); Part(x1, r.x1, a, b); z = b;
                float up = 0.5f; const float low = 0.025f; var c = new Vector3((x0 + x1) / 2, top + (up - low) / 2, (a + b) / 2);
                foreach (var q in new[] { -1, 1 }) { Beam("iron", c + new Vector3(0, 0, q * (b - a) / 2), new Vector3(x1 - x0 + 0.1f, up + low, 0.08f), null, 2, mid); Beam("iron", c + new Vector3(q * (x1 - x0) / 2, 0, 0), new Vector3(0.08f, up + low - 0.004f, b - a), null, 2, mid); }
                int n = Mathf.RoundToInt((x1 - x0) / 1.2f);
                for (int i = 1; i < n; i++) Beam("iron", new Vector3(Mathf.Lerp(x0, x1, i / (float)n), top + up, c.z), new Vector3(0.06f, 0.08f, b - a), null, 1, mid);
                Beam("iron", new Vector3(c.x, top + up, c.z), new Vector3(x1 - x0, 0.09f, 0.07f), null, 1, mid);
                Face(Mat("glass dirty"), new Vector3(c.x, top + up + 0.02f, c.z), Vector3.right * (x1 - x0), Vector3.back * (b - a), mid, 0);
            }
            Part(r.x0, r.x1, z, r.z1);
        }

        /// <summary>One wall seen from inside a room, with its doors and windows cut out.</summary>
        static void Side(Map.Room r, Skin s, Vector3 mid, bool alongX, float line, int inward)
        {
            float a = alongX ? r.x0 : r.z0, b = alongX ? r.x1 : r.z1, face = line + inward * Half, low = r.y, top = r.y + (r.name == "Yard" ? 4.2f : r.h);
            if (r.name == "Yard" && alongX && line > -25) { top = 7f; }
            var mine = gaps.Where(g => g.alongX == alongX && Mathf.Abs(g.line - line) < 0.01f && g.at > a && g.at < b && g.y + g.h > low && g.y < top).ToList();
            var cuts = new List<float> { a, b }; foreach (var g in mine) { cuts.Add(g.at - g.w / 2); cuts.Add(g.at + g.w / 2); } cuts = cuts.Distinct().OrderBy(q => q).ToList();
            Vector3 P(float u, float y, float off = 0) => alongX ? new Vector3(u, y, face + inward * off) : new Vector3(face + inward * off, y, u);
            Vector3 right = alongX ? Vector3.right * -inward : Vector3.forward * inward;
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float u0 = cuts[i], u1 = cuts[i + 1], c = (u0 + u1) / 2, w = u1 - u0; if (w < 0.01f) continue;
                var solid = new List<(float, float)>(); float y = low;
                foreach (var g in mine.Where(q => Mathf.Abs(q.at - c) < q.w / 2).OrderBy(q => q.y)) { if (g.y > y) solid.Add((y, g.y)); y = Mathf.Max(y, g.y + g.h); }
                if (y < top) solid.Add((y, top));
                foreach (var (y0, y1) in solid)
                {
                    float band = low + s.band;
                    void Wall(string look, float v0, float v1) { if (v1 - v0 > 0.005f) Face(Mat(look), P(c, (v0 + v1) / 2), right * w, Vector3.up * (v1 - v0), mid, 0); }
                    if (s.band > 0) { Wall(s.low, y0, Mathf.Min(y1, band)); Wall(s.high, Mathf.Max(y0, band), y1); } else Wall(s.high, y0, y1);
                    if (s.band > 0 && y0 < band && y1 > band) Beam(s.foot, P(c, band, 0.012f), alongX ? new Vector3(w, 0.05f, 0.03f) : new Vector3(0.03f, 0.05f, w), null, 0, mid);
                    if (y0 <= low + 0.01f && r.name != "Yard") Beam(s.foot, P(c, low + 0.07f, 0.014f), alongX ? new Vector3(w, 0.14f, 0.028f) : new Vector3(0.028f, 0.14f, w), null, 0, mid);
                    // Invisible blocks inside the wall and on top of it. They keep moonlight out, the thin faces alone let a line through.
                    bool Open(float u) => Out(P(u, (y0 + y1) / 2, -Half)); float e0 = i == 0 ? (Open(a - 0.4f) ? 0.7f : Half) : 0, e1 = i + 2 == cuts.Count ? (Open(b + 0.4f) ? 0.7f : Half) : 0, long_ = w + e0 + e1, at = c + (e1 - e0) / 2, under = y0 <= low + 0.01f ? 0.4f : 0f;
                    float deep = Open(c) && Out(P(c, (y0 + y1) / 2, -0.6f)) ? 0.3f : 0.19f, back = -0.08f - deep / 2; Beam("black", P(at, (y0 - under + y1) / 2, back), alongX ? new Vector3(long_, y1 - y0 + under, deep) : new Vector3(deep, y1 - y0 + under, long_), null, 3, mid);
                    if (y1 >= top - 0.01f && r.name != "Yard") { float thick = r.y < 0 ? 0.18f : 0.36f; Beam("black", P(at, top + 0.02f + thick / 2, 0.1f), alongX ? new Vector3(long_, thick, 0.5f) : new Vector3(0.5f, thick, long_), null, 3, mid); }
                    var box = P(c, (y0 + y1) / 2, -Half / 2); Solid("Wall", box, alongX ? new Vector3(w, y1 - y0, Half) : new Vector3(Half, y1 - y0, w));
                }
            }
        }

        static void Frame(Gap g)
        {
            // A frame is seen from both sides, so both rooms count it as their own.
            var way = g.alongX ? Vector3.forward : Vector3.right; int Room(Vector3 p) => Map.At(p)?.index ?? 0; between = (Room(g.Center + Vector3.up * 0.3f - way * 0.5f), Room(g.Center + Vector3.up * 0.3f + way * 0.5f)); try { Frame_(g); } finally { between = null; }
        }
        static void Frame_(Gap g)
        {
            var q = Quaternion.Euler(0, g.Yaw, 0); var c = g.Center; string look = g.kind == "gate" || g.kind == "shutter" ? "yellow" : g.kind == "window" ? "iron" : "girder"; float t = 0.09f, deep = Half * 2 + 0.06f;
            foreach (var s in new[] { -1, 1 }) Beam(look, c + q * new Vector3(s * (g.w / 2 - t / 2 + 0.02f), g.h / 2, 0), new Vector3(t, g.h, deep), q, 1, c + Vector3.up * 0.1f);
            Beam(look, c + Vector3.up * (g.h - t / 2 + 0.02f), new Vector3(g.w + 0.04f, t, deep), q, 1, c + Vector3.up * 0.1f);
            if (g.kind == "window")
            {
                Beam(look, c + Vector3.up * t / 2, new Vector3(g.w, t, deep + 0.12f), q);
                int n = Mathf.RoundToInt(g.w / 0.8f); for (int i = 1; i < n; i++) Beam(look, c + q * new Vector3(-g.w / 2 + g.w * i / n, g.h / 2, 0), new Vector3(0.035f, g.h, 0.05f), q);
                Beam(look, c + Vector3.up * g.h * 0.55f, new Vector3(g.w, 0.035f, 0.05f), q);
                Face(Mat("glass dirty"), c + Vector3.up * g.h / 2, q * Vector3.right * g.w, Vector3.up * g.h, c, 0); Solid("Window", c + Vector3.up * g.h / 2, new Vector3(g.w, g.h, 0.1f), q);
            }
            else Beam("floor plate", c + Vector3.up * 0.004f, new Vector3(g.w, 0.02f, deep + 0.2f), q, 0);
        }

        // ---------- the sewing hall: columns, trusses, catwalk and stairs ----------

        static void Hall()
        {
            const float top = 7.5f, walk = 4f;
            foreach (var x in new[] { -8.4f, -2.8f, 2.8f, 8.4f })
            {
                foreach (var z in new[] { -5.6f, 3.6f })
                {
                    if (x < -8 && z < 0) continue;
                    var p = new Vector3(x, 0, z); Girder("girder", p, p + Vector3.up * (top - 0.6f), 0.26f, 0.24f); Beam("iron", p + Vector3.up * 0.04f, new Vector3(0.5f, 0.08f, 0.5f)); Solid("Column", p + Vector3.up * 2, new Vector3(0.3f, 4, 0.3f));
                    Beam("yellow", p + Vector3.up * 0.7f, new Vector3(0.275f, 0.5f, 0.29f));
                }
                // Roof trusses.
                Girder("girder", new Vector3(x, top - 0.18f, -9), new Vector3(x, top - 0.18f, 9), 0.26f); Girder("girder", new Vector3(x, top - 1.1f, -9), new Vector3(x, top - 1.1f, 9), 0.18f, 0.14f);
                for (int i = 0; i < 12; i++) { float z0 = -9 + i * 1.5f; Girder("girder", new Vector3(x, i % 2 == 0 ? top - 1.05f : top - 0.25f, z0), new Vector3(x, i % 2 == 0 ? top - 0.25f : top - 1.05f, z0 + 1.5f), 0.09f, 0.09f); }
            }
            // Catwalk: along the west wall from the stairs to the corner, then along the north wall to the east.
            Walk(-11.85f, -10f, -2.2f, 8.85f); Walk(-10f, 11.85f, 6.9f, 8.85f);
            void Walk(float x0, float x1, float z0, float z1)
            {
                var c = new Vector3((x0 + x1) / 2, walk, (z0 + z1) / 2); var room = new Vector3(c.x, 1, c.z);
                Face(Mat("floor grid"), c, Vector3.right * (x1 - x0), Vector3.forward * (z1 - z0), room, 2); Face(Mat("floor grid"), c + Vector3.down * 0.05f, Vector3.right * (x1 - x0), Vector3.back * (z1 - z0), room, 0);
                Solid("Walk", c + Vector3.down * 0.08f, new Vector3(x1 - x0, 0.16f, z1 - z0));
            }
            Girder("girder", new Vector3(-10, walk - 0.16f, -2.2f), new Vector3(-10, walk - 0.16f, 6.9f), 0.24f); Girder("girder", new Vector3(-10, walk - 0.16f, 6.9f), new Vector3(11.85f, walk - 0.16f, 6.9f), 0.24f);
            for (float x = -8.4f; x < 12; x += 2.8f) { Girder("girder", new Vector3(x, walk - 0.13f, 6.9f), new Vector3(x, walk - 0.13f, 8.9f), 0.16f, 0.1f); if (x > -6 && x < 10 && Mathf.Abs(x) > 1) { var p = new Vector3(x, 0, 6.9f); Girder("girder", p, p + Vector3.up * (walk - 0.28f), 0.16f, 0.16f); Solid("Post", p + Vector3.up * 2, new Vector3(0.18f, 4, 0.18f)); } }
            Handrail(new Vector3(-10, walk, -2.2f), new Vector3(-10, walk, 6.9f)); Handrail(new Vector3(-10, walk, 6.9f), new Vector3(10.4f, walk, 6.9f));
            Stairs(new Vector3(-11.1f, 0, -7.2f), new Vector3(-11.1f, walk, -2.2f), 1.4f); Stairs(new Vector3(11.1f, 0, 0.7f), new Vector3(11.1f, walk, 6.9f), 1.4f);
        }

        public static void Handrail(Vector3 a, Vector3 b, bool solid = true)
        {
            var d = b - a; float L = new Vector2(d.x, d.z).magnitude; int n = Mathf.Max(1, Mathf.RoundToInt(L / 1.3f)); var up = Vector3.up;
            Tube("yellow", new[] { a + up * 1.02f, b + up * 1.02f }, 0.022f, 7); Tube("yellow", new[] { a + up * 0.55f, b + up * 0.55f }, 0.016f, 6);
            for (int i = 0; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); Tube("yellow", new[] { p, p + up * 1.02f }, 0.02f, 6); }
            if (solid) { var q = Quaternion.LookRotation(d); Solid("Rail", (a + b) / 2 + up * 0.6f, new Vector3(0.06f, 1.2f, d.magnitude - (Mathf.Abs(d.y) > 0.5f ? 0.85f : 0f)), q).gameObject.layer = 2; }
            Beam("iron", (a + b) / 2 + up * 0.06f, new Vector3(0.012f, 0.12f, d.magnitude), Quaternion.LookRotation(d));
        }

        static void Stairs(Vector3 a, Vector3 b, float w, bool rails = true)
        {
            var d = b - a; var flat = new Vector3(d.x, 0, d.z); int n = Mathf.RoundToInt(d.y / 0.2f); var q = Quaternion.LookRotation(flat);
            for (int i = 0; i < n; i++) Beam("floor grid", a + flat * ((i + 0.5f) / n) + Vector3.up * (d.y * (i + 1) / n - 0.02f), new Vector3(w, 0.04f, flat.magnitude / n + 0.03f), q, 1, a + Vector3.up);
            foreach (var s in new[] { -1, 1 }) { var o = q * Vector3.right * (s * (w / 2 + 0.03f)); Beam("girder", (a + b) / 2 + o - Vector3.up * 0.1f, new Vector3(0.05f, 0.26f, d.magnitude), Quaternion.LookRotation(d), 1, a + Vector3.up); if (rails && Map.At(a + o * 1.4f + Vector3.up) != null) Handrail(a + o + Vector3.up * 0.05f, b + o + Vector3.up * 0.05f, Mathf.Abs((a + o).x) < 11.2f); }
            // People and monsters walk on a smooth slope under the steps.
            var up = Vector3.Cross(d, q * Vector3.right).normalized; Solid("Slope", (a + b) / 2 - up * 0.1f, new Vector3(w, 0.2f, d.magnitude), Quaternion.LookRotation(d, up));
        }

        // ---------- the overhead rail ----------

        static void Rail()
        {
            var p = Map.RailPath;
            for (int i = 0; i < p.Count; i++)
            {
                Vector3 a = p[i], b = p[(i + 1) % p.Count]; var up = Vector3.up * 0.09f; float L = Vector3.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(L / 4f));
                for (int k = 0; k < n; k++) Girder("yellow", Vector3.Lerp(a, b, k / (float)n) + up, Vector3.Lerp(a, b, (k + 1) / (float)n) + up, 0.15f, 0.09f);
            }
            for (float d = 1.2f; d < Map.RailLength; d += 2.9f)
            {
                var at = Map.Rail(d, out var dir); var r = Map.At(new Vector3(at.x, 1, at.z)); if (r == null) continue; float top = r.y + r.h;
                if (gaps.Any(g => (g.Center - new Vector3(at.x, g.y, at.z)).magnitude < 0.6f)) continue;
                // Under the catwalk the rail hangs from the catwalk.
                if (r.name == "Hall" && (at.z > 6.8f)) top = 3.9f; if (r.name == "Theater" && at.z < 32f) top = 3.84f;
                Tube("iron", new[] { at + Vector3.up * 0.16f, new Vector3(at.x, top, at.z) }, 0.018f, 6); Beam("iron", at + Vector3.up * 0.18f, new Vector3(0.16f, 0.05f, 0.1f), Quaternion.LookRotation(dir));
            }
        }

        // ---------- lamps ----------

        public static Transform lamps;
        static Color warm => Styles.Lamp; static Color cold => Styles.Strip; static Color red => Styles.Emergency;

        public static Lamp Make(string name, Vector3 at, Vector3 aim, Lamp.Kind kind, Color c, float power, float range, float angle, bool shadow, float broken, Vector3 glass, Vector3 glassSize, string on, bool fog = true)
        {
            var t = Body(name, lamps); t.position = at; var l = Body("Light", t).gameObject.AddComponent<Light>(); l.transform.rotation = Quaternion.LookRotation(aim, Mathf.Abs(aim.y) > 0.9f ? Vector3.forward : Vector3.up);
            l.type = angle > 170 ? LightType.Point : LightType.Spot; if (l.type == LightType.Spot) { l.spotAngle = angle; l.innerSpotAngle = angle * 0.45f; }
            l.color = c; l.intensity = power; l.range = range; l.shadows = shadow ? LightShadows.Soft : LightShadows.None; l.lightmapBakeType = LightmapBakeType.Mixed; l.bounceIntensity = 2f; l.shadowNearPlane = 0.2f; l.shadowStrength = 1f;
            var data = l.gameObject.AddComponent<UniversalAdditionalLightData>(); var r = Map.At(at); data.renderingLayers = (r != null ? Map.Layer(r.index) : 0u) | 1u; data.customShadowLayers = false; data.softShadowQuality = SoftShadowQuality.UsePipelineSettings;
#if VOLUMETRIC_FOG
            data.affectsVolumetricFog = fog;
#endif
           
            var lamp = t.gameObject.AddComponent<Lamp>(); lamp.kind = kind; lamp.bulb = l; lamp.broken = broken; lamp.mayShadow = shadow; lamp.on = Mat(on); lamp.off = Mat("black");
            if (glassSize != Vector3.zero)
            {
                var g = GameObject.CreatePrimitive(glassSize.x > glassSize.y * 4 && glassSize.x < glassSize.z * 1.5f ? PrimitiveType.Cylinder : PrimitiveType.Cube); g.name = "Glass"; Object.DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(t, false); g.transform.localPosition = glass; g.transform.localScale = glassSize; g.transform.localRotation = Quaternion.identity;
                lamp.glass = g.GetComponent<Renderer>(); lamp.glass.sharedMaterial = lamp.off; lamp.glass.shadowCastingMode = ShadowCastingMode.Off;
            }
            return lamp;
        }

        /// <summary>A factory lamp on a chain. Drop is how far under the ceiling the shade hangs.</summary>
        public static void Hang(float x, float z, float ceiling, float drop, float power, bool shadow = true, float broken = 0, Lamp.Kind kind = Lamp.Kind.Main)
        {
            var top = new Vector3(x, ceiling, z); float roof = Art.Over(x, z, ceiling - 0.02f, ceiling + 1.6f) ?? ceiling; if (roof > ceiling + 0.004f) Tube("cable", new[] { top + Vector3.down * 0.02f, new Vector3(x, roof + 0.06f, z) }, 0.012f, 5, 0, 0); if (drop > 1.36f) Tube("cable", new[] { top, top + Vector3.down * (drop - 1.3f) }, 0.012f, 5, 0, 0);
            Put("hanging_industrial_lamp", top + (drop > 1.36f ? Vector3.down * (drop - 1.36f) : Vector3.up * 0.018f), (x * 37 + z * 61) % 360, 1, false, At.Top); var at = top + Vector3.down * (drop - 0.08f);
            Make("Hanging lamp", at, Vector3.down, kind, warm, power, drop + 9f, 118, shadow, broken, new Vector3(0, 0.1f, 0), new Vector3(0.2f, 0.02f, 0.2f), "lamp on");
        }

        /// <summary>A strip light. Long side along x, or along z with turn.</summary>
        public static void Tubes(float x, float y, float z, bool turn, float power, bool shadow = false, float broken = 0, Lamp.Kind kind = Lamp.Kind.Main, float ceiling = 0)
        {
            var at = new Vector3(x, y, z); var q = Quaternion.Euler(0, turn ? 90 : 0, 0); Beam("whitepaint", at + Vector3.up * 0.05f, new Vector3(1.35f, 0.07f, 0.16f), q, 0); foreach (var s in new[] { -1, 1 }) Beam("whitepaint", at + q * new Vector3(s * 0.65f, 0, 0), new Vector3(0.05f, 0.09f, 0.17f), q, 0);
            if (ceiling > y + 0.12f) foreach (var s in new[] { -1, 1 }) Tube("cable", new[] { at + q * new Vector3(s * 0.5f, 0.08f, 0), at + q * new Vector3(s * 0.5f, ceiling - y, 0) }, 0.008f, 4, 0, 0);
            else foreach (var s in new[] { -1, 1 }) { var up = at + q * new Vector3(s * 0.5f, 0.07f, 0); float roof = Art.Over(up.x, up.z, up.y + 0.02f, up.y + 1.2f) ?? up.y; if (roof > up.y) Tube("iron", new[] { up, new Vector3(up.x, roof + 0.01f, up.z) }, 0.012f, 5, 0, 0); }
            var l = Make("Strip light", at, Vector3.down, kind, cold, power, 9f, 150, shadow, broken, Vector3.zero, new Vector3(1.22f, 0.035f, 0.09f), "lamp cold"); l.transform.rotation = q; l.bulb.transform.rotation = Quaternion.LookRotation(Vector3.down);
        }

        /// <summary>The red wall lamp that burns while the power is off.</summary>
        public static void Red(float x, float y, float z, float yaw, float power = 5f)
        {
            var q = Quaternion.Euler(0, yaw, 0); var at = new Vector3(x, y, z); Put("industrial_wall_lamp", at, yaw, 1, false, At.Back);
            var l = Make("Emergency lamp", at + q * new Vector3(0, 0, 0.09f), q * new Vector3(0, -0.35f, 1), Lamp.Kind.Emergency, red, power, 11f, 160, true, 0, Vector3.zero, new Vector3(0.09f, 0.2f, 0.06f), "lamp red"); l.transform.rotation = q; l.bulb.transform.rotation = Quaternion.LookRotation(q * new Vector3(0, -0.35f, 1)); l.bulb.transform.position += q * Vector3.forward * 0.16f;
        }

        /// <summary>
        /// Soft light that only exists while the bounced light is worked out: the night sky that leaks in everywhere, and the light of the lamps that comes back from everything.
        /// It ends up in the probes, so walls, doors, suits and people all get it, and the game pays nothing. The objects themselves are left out of the built game.
        /// </summary>
        public static void Fill(bool lampsOn, Color c, float power)
        {
            var all = Body(lampsOn ? "Fill power on" : "Fill power off", null); all.tag = "EditorOnly";
            foreach (var r in Map.rooms)
            {
                if (r.open || r.name == "Throat") continue; var l = Body(r.name, all).gameObject.AddComponent<Light>(); l.type = LightType.Rectangle; l.lightmapBakeType = LightmapBakeType.Baked; l.areaSize = new Vector2((r.x1 - r.x0) * 0.8f, (r.z1 - r.z0) * 0.8f);
                l.transform.SetPositionAndRotation(r.Center + Vector3.up * (r.h - 0.35f), Quaternion.Euler(90, 0, 0)); l.color = c; l.intensity = power * Mathf.Lerp(1.1f, 2.2f, Mathf.InverseLerp(3.4f, 7f, r.h)); l.bounceIntensity = 1; l.range = 30; l.shadows = LightShadows.Soft; l.gameObject.tag = "EditorOnly";
            }
        }

        public static Lamp Glow(string name, Vector3 at, Color c, float power, float range, Lamp.Kind kind, bool shadow = false) => Make(name, at, Vector3.down, kind, c, power, range, 180, shadow, 0, Vector3.zero, Vector3.zero, "lamp on");
        public static Lamp Desk(Vector3 at, Vector3 aim, float power, Lamp.Kind kind = Lamp.Kind.Main) => Make("Desk lamp", at, aim, kind, warm, power, 5f, 100, false, 0, Vector3.zero, new Vector3(0.05f, 0.05f, 0.05f), "lamp on", false);
    }
}
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Puts every recording in the sound book: which volume slider it listens to, how far it carries, and its caption.</summary>
    public static class Sounds
    {
        // name | slider | volume | how far in metres | caption
        const string Table = @"
click|E|.7|8|
no|E|.6|8|
pick_small|E|.7|10|
pick_big|E|.8|14|
cloth|E|.7|10|
hook|E|.8|16|Metal hook
locker_open|E|.7|16|Locker opens
locker_shut|E|.75|18|Locker shuts
stitch|E|.9|10|Thread tears
struggle|E|.8|16|
door_open|E|.6|20|Door creaks
door_shut|E|.7|22|Door shuts
door_bang|E|1|34|Door bursts open
door_pound|M|1|34|Pounding on a door
step|E|.42|13|
step_suit|E|.5|11|
step_metal|E|.5|18|
land|E|.6|14|
zip_on|E|.8|8|
zip_off|E|.8|8|
suit_on|E|.7|9|
suit_off|E|.7|9|
breath_suit|E|.55|9|
cough|E|.9|20|Coughing
winded|E|.5|9|
heart|E|1|5|Heartbeat
scare|M|1|0|
dread|U|.75|0|
worker|M|.75|9|Whispering
worker_scream|M|1|42|A worker screams
dummy|M|.8|16|Wood creaks behind you
dummy_grab|M|1|20|
hooks|M|.95|34|Hooks scrape along the rail
hush_breath|M|.8|11|
hush_spot|M|1|46|Mr. Hush screams
hush_lost|M|.8|24|Mr. Hush growls
hush_notice|M|.9|26|Mr. Hush stops
hush_sniff|M|1|14|Sniffing
hush_land|M|1|34|Something heavy lands
hush_step|M|.85|24|Heavy steps
rail|E|.6|26|
sewing|E|.8|28|
power_hum|A|.35|0|
fuse|E|.8|16|
switch|E|.8|18|
power_on|E|1|60|The power comes back
trip|E|1|40|Fuse blows
valve|E|.7|18|
steam|E|.8|22|Steam hisses
drain|E|.7|18|
tape|E|.5|9|
tape_in|E|.7|12|
knock|E|1|16|Knock
dial|E|.6|9|
safe_open|E|.9|20|Safe opens
safe_no|E|.9|26|Safe stays shut
fire|E|.6|14|
bellows|E|.8|18|
burn|E|.9|24|
gate|E|.9|50|The gate rattles
main_line|E|1|50|
lamp_fail|E|.7|20|Lamp buzzes
clock_in|E|.95|0|Factory whistle
order_done|U|.8|0|
rage|M|1|0|Factory whistle, wrong and low
factory|A|.6|0|
music_menu|U|.75|0|
ui_move|E|.5|0|
ui_press|E|.7|0|
ui_back|E|.6|0|
end_won|U|.9|0|
end_lost|U|.95|0|
engine|E|.62|60|
engine_idle|E|.5|40|
tires|E|.42|34|
van_open|E|.8|22|
van_shut|E|.85|26|
horn|E|.8|70|Car horn
van_crank|E|.95|60|The engine tries to start
handbrake|E|.7|16|
radio|E|.4|6|
radio_static|E|.7|10|
radio_talk|E|.6|10|
night_forest|A|.8|0|
paper|E|.7|8|
van_bang|M|1|40|He hits the car
crash|E|.9|40|
fall|E|.8|16|Somebody falls over
bonk|E|.8|16|Bonk
honk|E|.75|22|Honk
speaker_off|E|.8|24|The speakers go quiet
pop|E|.8|16|Pop
tooth|E|.85|20|
sneeze|M|1|45|Merry sneezes
splash|E|.9|22|Splash
applause|M|.85|34|The empty seats applaud
boo|M|.8|34|Somebody boos
projector|E|.6|16|The projector runs
film_roll|E|.7|14|
hush_film|M|.9|34|Hush
bell_desk|E|.8|24|Desk bell
organ|E|.85|48|The organ on the float
drum|E|.6|18|
drum_stop|E|.8|22|The drum stops
found|U|.7|0|
squeak|E|.75|15|Squeak
cushion|E|.9|24|A rude noise
chime|A|.8|0|Ding dong
vend|E|.8|18|
disco|E|.85|36|Disco music
fanfare|E|.85|44|Fanfare
gravity|E|.8|34|Something lets go
boxes|E|.85|24|Boxes fall over
barrel|E|.7|20|Rolling barrel
wind|A|.6|0|
train|A|.7|0|A train far away
rain|A|.5|0|
rain_roof|A|.5|0|";

        [MenuItem("Monster Suit/Rebuild the sound book")]
        public static void Build()
        {
            string dir = Art.Root + "/Audio", path = Art.Root + "/Resources/SoundBook.asset"; var book = AssetDatabase.LoadAssetAtPath<SoundBook>(path); if (book == null) { book = ScriptableObject.CreateInstance<SoundBook>(); AssetDatabase.CreateAsset(book, path); }
            var all = Directory.GetFiles(dir, "*.wav").Select(f => f.Replace('\\', '/')).OrderBy(f => f).ToArray(); var used = new HashSet<string>(); var list = new List<SoundBook.Entry>();
            foreach (var line in Table.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0))
            {
                var c = line.Split('|'); var mine = all.Where(f => { var n = Path.GetFileNameWithoutExtension(f); return n == c[0] || n.StartsWith(c[0] + "_") && int.TryParse(n.Substring(c[0].Length + 1), out _); }).ToArray(); if (mine.Length == 0) Debug.LogError("[MonsterSuit] no recording for " + c[0]); foreach (var f in mine) used.Add(f);
                var e = new SoundBook.Entry { name = c[0], bus = c[1] == "M" ? Bus.Monsters : c[1] == "A" ? Bus.Ambience : c[1] == "U" ? Bus.Music : Bus.Effects, volume = float.Parse(c[2], System.Globalization.CultureInfo.InvariantCulture), range = float.Parse(c[3], System.Globalization.CultureInfo.InvariantCulture), caption = c[4], wobble = c[0] == "knock" || c[0].StartsWith("ui_") || c[0].StartsWith("end_") || c[0] == "order_done" || c[0] == "clock_in" || c[0] is "tooth" or "organ" or "disco" or "fanfare" or "chime" or "bell_desk" or "found" ? 0f : 0.05f };
                e.clips = mine.Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray(); list.Add(e);
            }
            foreach (var f in all) if (!used.Contains(f)) Debug.LogError("[MonsterSuit] recording without an entry: " + f); book.entries = list.ToArray(); EditorUtility.SetDirty(book); AssetDatabase.SaveAssets(); Debug.Log("[MonsterSuit] sound book: " + list.Count + " sounds, " + used.Count + " recordings");
        }
    }

    /// <summary>Long recordings are read from disk while they play, short ones sit ready in memory.</summary>
    class SoundImport : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Art.Root + "/Audio/")) return; var a = (AudioImporter)assetImporter; bool big = new FileInfo(assetPath).Length > 700000; var s = a.defaultSampleSettings; s.loadType = big ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = big ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM; s.quality = 0.62f; s.preloadAudioData = true; a.defaultSampleSettings = s; a.loadInBackground = big;
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Unity prepares a material for every mix of settings that could ever happen, which is thousands of versions and hours of waiting.
    /// This keeps only the mixes the four quality levels really use.
    /// </summary>
    class Strip : IPreprocessShaders, IPreprocessComputeShaders, IPostprocessBuildWithReport
    {
        public int callbackOrder => 1000;
        /// <summary>Set with -countshaders: nothing is compiled, the log says what would be.</summary>
        static readonly bool count = System.Environment.GetCommandLineArgs().Contains("-countshaders"); static readonly Dictionary<string, int> left = new Dictionary<string, int>();

        /// <summary>Features this game never switches on.</summary>
        static readonly string[] never = { "PROBE_VOLUMES_L2", "_SCREEN_SPACE_IRRADIANCE", "DOTS_INSTANCING_ON", "LOD_FADE_CROSSFADE", "_MAIN_LIGHT_SHADOWS", "_MAIN_LIGHT_SHADOWS_SCREEN", "LIGHTMAP_ON", "DYNAMICLIGHTMAP_ON", "SHADOWS_SHADOWMASK" };
        /// <summary>Features that every quality level has on, so the version without them is never seen.</summary>
        static readonly string[] always = { "PROBE_VOLUMES_L1", "_MAIN_LIGHT_SHADOWS_CASCADE", "_SHADOWS_SOFT", "_LIGHT_COOKIES", "_VOLUMETRIC_FOG" };

        static readonly string[] offCompute = { "_LIGHT_FALLOFF_QUADRATIC" };

        public void OnProcessShader(Shader shader, ShaderSnippetData pass, IList<ShaderCompilerData> data)
        {
            if (data.Count == 0) return; int before = data.Count; var platform = data[0].shaderCompilerPlatform; var space = shader.keywordSpace;
            LocalKeyword[] Known(string[] names) => names.Select(n => space.FindKeyword(n)).Where(k => k.isValid && ShaderUtil.PassHasKeyword(shader, pass.pass, k, pass.shaderType, platform)).ToArray();
            var off = Known(never); var on = Known(always);
            // Never take the last version away: some passes only exist with or without a feature.
            void Drop(LocalKeyword k, bool with) { int n0 = data.Count(d => d.shaderKeywordSet.IsEnabled(k) == with); if (n0 == 0) return; if (n0 == data.Count) { Debug.Log("[Shaders] kept " + shader.name + " | " + pass.passName + " | " + pass.shaderType + " although " + k.name + (with ? " is on" : " is off")); return; } for (int i = data.Count - 1; i >= 0; i--) if (data[i].shaderKeywordSet.IsEnabled(k) == with) data.RemoveAt(i); }
            // Only the forest is drawn in bulk, and it uses nothing but plain lit surfaces.
            var bulk = Known(new[] { "INSTANCING_ON" }); if (shader.name != "Universal Render Pipeline/Lit") { foreach (var k in bulk) Drop(k, true); }
            else if (bulk.Length > 0) { var no = Known(new[] { "_EMISSION", "_SURFACE_TYPE_TRANSPARENT", "_PARALLAXMAP", "_DETAIL_MULX2", "_DETAIL_SCALED", "_SPECULAR_SETUP" }); for (int i = data.Count - 1; i >= 0; i--) if (data[i].shaderKeywordSet.IsEnabled(bulk[0]) && no.Any(q => data[i].shaderKeywordSet.IsEnabled(q))) data.RemoveAt(i); }
            foreach (var k in off) Drop(k, true); foreach (var k in on) Drop(k, false);
            string key = shader.name + " | " + pass.passName + " | " + pass.shaderType + " | " + platform; left.TryGetValue(key, out int n); left[key] = n + data.Count;
            if (!count) return; if (data.Count > 100) foreach (var k in space.keywords.Where(k => ShaderUtil.PassHasKeyword(shader, pass.pass, k, pass.shaderType, platform))) { int c = data.Count(d => d.shaderKeywordSet.IsEnabled(k)); if (c > 0) { string q = "  " + key + " : " + k.name + (c == data.Count ? " ALWAYS" : ""); left.TryGetValue(q, out int m); left[q] = m + c; } } data.Clear();
        }
        public void OnProcessComputeShader(ComputeShader shader, string kernel, IList<ShaderCompilerData> data)
        {
            string key = "compute " + shader.name + " | " + kernel; left.TryGetValue(key, out int n); for (int i = data.Count - 1; i >= 0; i--) { var set = data[i].shaderKeywordSet; if (offCompute.Any(q => set.IsEnabled(new ShaderKeyword(shader, q)))) data.RemoveAt(i); } left[key] = n + data.Count; if (!count) return; if (data.Count > 40) foreach (var k in shader.keywordSpace.keywords) { int c = data.Count(d => d.shaderKeywordSet.IsEnabled(k)); if (c > 0) { string q = "  " + key + " : " + k.name + (c == data.Count ? " ALWAYS" : ""); left.TryGetValue(q, out int m); left[q] = m + c; } } data.Clear();
        }
        public void OnPostprocessBuild(BuildReport report) => Say();
        public static void Say() { Debug.Log("[Shaders] " + left.Where(p => !p.Key.StartsWith("  ")).Sum(p => p.Value) + " versions\n" + string.Join("\n", left.Where(p => p.Value > 24 || p.Key.StartsWith("  ")).OrderByDescending(p => p.Value).Select(p => p.Value + "  " + p.Key))); left.Clear(); }
    }
}
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// "Last matinee", the art style of every map: a theater after closing. Real things, painted by colored stage lights.
    /// The palette, the colors of the lamps and the volume settings are here and nowhere else. The guide is Docs/STYLE.md.
    /// </summary>
    public static class Styles
    {
        static Color C(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }

        /// <summary>Lamps: gold where people work, pale teal in corridors, curtain red when the power is gone, stage blue from outside.</summary>
        public static readonly Color Lamp = C("FFB36B"), Strip = C("9FE0D8"), Emergency = C("FF3B4E"), Moon = C("7FA8FF");

        /// <summary>Surfaces in the colors of the palette: the color, how much of it, and how bright against the photo.</summary>
        static readonly Dictionary<string, (string color, float amount, float light)> palette = new Dictionary<string, (string, float, float)>
        {
            { "wall brick", ("8E2A32", 0.7f, 1.1f) }, { "wall red", ("8E2A32", 0.7f, 1.1f) }, { "wall green brick", ("1F5560", 0.7f, 1.1f) }, { "band green", ("1F5560", 0.6f, 1.1f) }, { "girder", ("245A66", 0.7f, 1.2f) }, { "yellow", ("D89A30", 0.6f, 1.2f) },
            { "cloth red", ("B0182A", 0.8f, 1.6f) }, { "wall peeling", ("3E7C7A", 0.5f, 1f) }, { "wall sheet", ("2C5468", 0.6f, 1.1f) }, { "door red", ("A02030", 0.7f, 1.3f) }, { "door green", ("1F5C62", 0.7f, 1.3f) },
        };
        static float Lum(Color c) => c.r * 0.21f + c.g * 0.72f + c.b * 0.07f;
        public static Color Dye(string surface, Color tint)
        {
            if (surface.EndsWith(" thin")) surface = surface.Substring(0, surface.Length - 5); if (!palette.TryGetValue(surface, out var p)) return tint;
            Color was = tint.linear, c = C(p.color).linear; float k = Lum(was) / Mathf.Max(0.001f, Lum(c)) * p.light; var to = new Color(Mathf.Min(1, c.r * k), Mathf.Min(1, c.g * k), Mathf.Min(1, c.b * k), was.a); return Color.Lerp(was, to, p.amount).gamma;
        }
        /// <summary>Nothing in this game shines like metal. Glass, water, wet dye and mirrors keep their shine.</summary>
        public static float Shine(string surface, float alpha) => alpha < 1 || surface == "mirror" || surface == "water" || surface.StartsWith("dye ") ? 1f : 0.8f;

        public static VolumeProfile Make()
        {
            string at = Art.Root + "/Settings/Last matinee.asset"; AssetDatabase.DeleteAsset(at); var p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, at);
            T Part<T>() where T : VolumeComponent { var c = p.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); c.SetAllOverridesTo(false); return c; }
            var s = Part<StyleVolume>(); s.dark.Override(C("173A5E")); s.darkAmount.Override(0.45f); s.bright.Override(C("FFB46A")); s.brightAmount.Override(0.28f); s.contrast.Override(1.12f); s.colorful.Override(1.2f); s.night.Override(0.06f);
            var b = Part<Bloom>(); b.intensity.Override(0.9f); b.scatter.Override(0.8f); b.tint.Override(C("FFD9C0"));
            EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); return p;
        }
        /// <summary>The volume that lays the style over a map.</summary>
        public static Volume Over(Transform look) { var v = new GameObject("Last matinee").AddComponent<Volume>(); v.transform.SetParent(look, false); v.isGlobal = true; v.priority = 110; v.sharedProfile = Make(); return v; }
    }
}
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>Photographs the game's own firs as one long row. The forest on the horizon is made of this picture.</summary>
    public static class Treeline
    {
        [MenuItem("Monster Suit/Photograph the row of trees")]
        public static void Photograph()
        {
            const int W = 2048, H = 512; if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.8f, 0.8f, 0.8f); RenderSettings.fog = false; var rnd = new System.Random(12); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble());
            // Trees that reach over one end come in again at the other, so rows can stand side by side.
            for (int i = 0; i < 58; i++) { var x = i * 64f / 58 + R(-0.8f, 0.8f); float size = R(0.62f, 1.02f) * (i % 9 == 4 ? 1.08f : 1f), z = R(0, 10), yaw = R(0, 360); int kind = rnd.Next(4); foreach (var o in new[] { -64f, 0f, 64f }) { if (x + o < -8 || x + o > 72) continue; var t = Art.Model("Fir" + kind + "_1", null, new Vector3(x + o, 0, z), yaw, size, false); float tall = t.GetComponentsInChildren<Renderer>().Max(r => r.bounds.max.y); if (tall > 15.4f) t.localScale *= 15.4f / tall; } }
            var cam = new GameObject("Eye").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 8; cam.aspect = 4; cam.transform.position = new Vector3(32, 8, -30); cam.farClipPlane = 80; cam.clearFlags = CameraClearFlags.SolidColor; cam.allowHDR = false; cam.allowMSAA = false; var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.antialiasing = AntialiasingMode.None;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; Color[] Take(Color back) { cam.backgroundColor = back; for (int i = 0; i < 4; i++) cam.Render(); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); return t.GetPixels(); }
            // Once in front of black and once in front of white: where both are the same, there is a tree.
            var a = Take(Color.black); var b = Take(Color.white); var mean = Color.black; int n = 0; var p = new Color[a.Length]; for (int i = 0; i < p.Length; i++) { float see = Mathf.Clamp01(1 - (b[i].g - a[i].g)); p[i] = a[i]; p[i].a = see > 0.5f ? 1 : 0; if (see > 0.5f) { mean += a[i]; n++; } } mean /= Mathf.Max(n, 1); for (int i = 0; i < p.Length; i++) if (p[i].a == 0) { p[i] = mean; p[i].a = 0; }
            var o2 = new Texture2D(W, H, TextureFormat.RGBA32, false); o2.SetPixels(p); string path = Art.ArtRoot + "Props/Treeline_color.png"; File.WriteAllBytes(path, o2.EncodeToPNG()); AssetDatabase.ImportAsset(path); Debug.Log("[MonsterSuit] row of trees: " + n * 100 / p.Length + "% covered, mean " + mean);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>Everything that makes the factory laugh at you: the voice, the show, the dancer, the toys, the machines, the things that fall over and the parade.</summary>
    public static partial class Works
    {
        static readonly Color[] crew = { new Color(1f, 0.93f, 0.8f), new Color(0.45f, 0.62f, 1f), new Color(0.5f, 1f, 0.55f), new Color(1f, 0.42f, 0.38f) };

        static void Fun() { Net<Intercom>(Art.Body("Intercom", root)); Stage_(); Dancer_(); Nonsense_(); Toys(); Machines_(); Piles(); Lost_(); Fans_(); }

        /// <summary>Paper in four colors.</summary>
        static ParticleSystem Confetti(string name, Transform parent, Vector3 at, int many, float fast, float angle, Quaternion turn)
        {
            var p = Puff(name, parent, at, Color.white, 1f, 0, 0.055f, 5f, false); p.transform.rotation = turn; var m = p.main; m.startSpeed = new ParticleSystem.MinMaxCurve(fast * 0.35f, fast); m.gravityModifier = 0.32f; m.maxParticles = many + 40; m.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.075f); m.startLifetime = new ParticleSystem.MinMaxCurve(3f, 6f); m.simulationSpace = ParticleSystemSimulationSpace.World;
            var mix = new Gradient { mode = GradientMode.Fixed }; mix.SetKeys(new[] { new GradientColorKey(new Color(0.8f, 0.12f, 0.1f), 0.25f), new GradientColorKey(new Color(0.95f, 0.72f, 0.2f), 0.5f), new GradientColorKey(new Color(0.2f, 0.45f, 0.75f), 0.75f), new GradientColorKey(new Color(0.93f, 0.89f, 0.8f), 1f) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) }); m.startColor = new ParticleSystem.MinMaxGradient(mix) { mode = ParticleSystemGradientMode.RandomColor };
            var e = p.emission; e.SetBursts(new[] { new ParticleSystem.Burst(0, (short)many) }); var s = p.shape; s.angle = angle; s.radius = 0.12f; var z = p.sizeOverLifetime; z.enabled = false; var o = p.colorOverLifetime; o.enabled = false; var l = p.limitVelocityOverLifetime; l.enabled = true; l.limit = 1.1f; l.dampen = 0.07f; var r = p.rotationOverLifetime; r.enabled = true; r.z = new ParticleSystem.MinMaxCurve(-4f, 4f); var n = p.noise; n.strength = 0.5f; var q = p.GetComponent<ParticleSystemRenderer>(); q.sharedMaterial = Paper(); return p;
        }
        static Material Paper() { string path = Root + "/Materials/Confetti.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Lit")); AssetDatabase.CreateAsset(m, path); } m.SetFloat("_Cull", 0); m.SetFloat("_Smoothness", 0.1f); EditorUtility.SetDirty(m); return m; }

        // ---------- the show ----------

        static void Stage_()
        {
            var t = Art.Body("Show", root); var s = Net<Show>(t); s.lamps = new Light[4]; s.rings = new Transform[4]; float[] from = { -4.5f, 4.5f, -1.6f, 1.6f };
            for (int i = 0; i < 4; i++)
            {
                int n = i; s.lamps[i] = Ray("Spot of player " + (i + 1), t, V(from[i], 7.1f, 38.6f), V(0, 1, 43.5f), crew[i], 95, 25, 16, false); var glow = Glass("Stage ring " + i, crew[i] * 0.8f, 1.5f);
                s.rings[i] = Part("Stage ring " + (i + 1), t, () => Ring("merry light", Vector3.up * 0.006f, 1.62f, 0.022f, Quaternion.Euler(90, 0, 0), 40)); foreach (var r in s.rings[i].GetComponentsInChildren<MeshRenderer>()) { r.sharedMaterial = glow; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            }
            s.wash = new[] { Ray("Wash left", t, V(-9.5f, 6.6f, 39.6f), V(-2, 1.5f, 46.5f), Color.red, 34, 74, 17, false), Ray("Wash right", t, V(9.5f, 6.6f, 39.6f), V(2, 1.5f, 46.5f), Color.blue, 34, 74, 17, false) };
            s.voice = Spot("Show voice", V(0, 2.6f, 42.2f), 180, t); s.back = Spot("His place", V(0, 0.02f, 30.9f), 0, t); s.confetti = Confetti("Confetti over the stage", t, V(0, 6.6f, 43.6f), 260, 4f, 80, Quaternion.Euler(90, 0, 0)); s.curtain = UnityEngine.Object.FindAnyObjectByType<Curtain>(FindObjectsInactive.Include);
            // Folding chairs along the side aisles, for those who come straight from work.
            s.seats = Furnish.SideSeats().Select((p, i) => Spot("Side seat " + i, p + V(0, 0, 0.02f), p.x < 0 ? 12 : -12, t)).ToArray();
        }

        // ---------- the dancer and the nonsense ----------

        static NavMeshAgent Legs(Transform t, float r, float h, float turn = 300) { t.gameObject.AddComponent<NetworkTransform>(); var a = t.gameObject.AddComponent<NavMeshAgent>(); a.radius = r; a.height = h; a.acceleration = 12; a.angularSpeed = turn; a.stoppingDistance = 0.1f; a.enabled = false; a.avoidancePriority = 60; return a; }

        static void Dancer_()
        {
            var t = Art.Body("Dancer", root); t.position = V(4, 0, -43.4f); t.gameObject.layer = 2; t.gameObject.AddComponent<NetworkObject>(); Legs(t, 0.32f, 1.9f); var d = t.gameObject.AddComponent<Dancer>(); d.puppet = Person("SuitRabbit", t); d.dance = d.puppet.gameObject.AddComponent<Dance>(); d.pop = Confetti("Pop", t, t.position + Vector3.up, 90, 3.4f, 60, Quaternion.Euler(-90, 0, 0));
        }

        static readonly Vector3[] march = { V(50.6f, 0, 48.9f), V(46.4f, 0, 49.4f), V(42.8f, 0, 46.6f), V(42.6f, 0, 41.4f), V(43.6f, 0, 36.6f), V(44f, 0, 31.4f), V(43.9f, 0, 27.4f), V(41.4f, 0, 23.8f), V(38.4f, 0, 21.6f), V(37.2f, 0, 17.8f), V(37.6f, 0, 13f), V(36.4f, 0, 8.6f), V(32.4f, 0, 7f), V(29.6f, 0, 9.6f) };
        static void Nonsense_()
        {
            var t = Art.Body("Nonsense", root); var n = Net<Nonsense>(t);
            // Things that can come alive. Each of them has its own idea of walking.
            var stands = new (string model, float x, float z, float yaw, float y)[] { ("plastic_monobloc_chair_01", -10.7f, -4.6f, 80, 0), ("dressform", 10.7f, 16.4f, 220, 0), ("metal_stool_01", 10.9f, -11.2f, 30, 0), ("dressform", 14.6f, 40.2f, 120, 0), ("plastic_monobloc_chair_01", -13.1f, 17.6f, 250, 0), ("metal_stool_02", -4.6f, 27.7f, 10, 0), ("folding_wooden_stool", -9.6f, 20.9f, 70, 0) };
            n.things = stands.Select((s, i) => { var g = Art.Body("Alive " + i + " " + s.model, t); g.SetPositionAndRotation(Top(s.x, s.y, s.z), Yaw(s.yaw)); g.gameObject.layer = 2; g.gameObject.AddComponent<NetworkObject>(); Legs(g, 0.26f, 1f, 420); var k = g.gameObject.AddComponent<Stroller>(); k.body = Art.Body("Body", g); Prop(s.model, k.body, Vector3.zero); var box = g.gameObject.AddComponent<CapsuleCollider>(); box.radius = 0.24f; box.height = 0.9f; box.center = V(0, 0.45f, 0); return k; }).ToArray();
            // What rises from the floor when the floor lets go.
            var small = new[]
            {
                Part("Loose spool", t, () => { Lathe("wood", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.03f, 0.008f, 0.03f, 0.012f, 0.014f, 0.068f, 0.014f, 0.072f, 0.03f, 0.08f, 0.03f, 0.08f, 0), 12); Lathe("cloth red", Vector3.zero, Vector3.up, Line2(0.014f, 0.024f, 0.066f, 0.024f), 12, 0); }), Part("Loose ball", t, () => { Ball("felt blue", V(0, 0.06f, 0), V(0.12f, 0.12f, 0.12f), 12, 8); Ring("bone", V(0, 0.06f, 0), 0.058f, 0.004f, Quaternion.Euler(30, 0, 20), 16); }), Part("Loose eye", t, () => { Ball("bone", V(0, 0.045f, 0), V(0.09f, 0.09f, 0.09f), 12, 8); Ball("black", V(0, 0.045f, 0.035f), V(0.045f, 0.045f, 0.03f), 9, 6); }), Part("Loose glove", t, () => { Ball("bone", V(0, 0.03f, 0), V(0.13f, 0.06f, 0.15f), 10, 7); for (int i = 0; i < 4; i++) Tube("bone", new[] { V(-0.045f + i * 0.03f, 0.03f, 0.06f), V(-0.055f + i * 0.037f, 0.03f, 0.14f) }, 0.015f, 7, 0); }), Part("Loose cup", t, () => Lathe("bone", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.032f, 0.09f, 0.04f, 0.09f, 0.036f, 0.012f, 0.029f, 0.012f, 0), 14)), Part("Loose nose", t, () => Ball("hazard red", V(0, 0.05f, 0), V(0.1f, 0.1f, 0.1f), 12, 8))
            };
            n.loose = Enumerable.Range(0, 16).Select(i => { var g = Copy(small[i % small.Length], t, V(0, -30, 0), Quaternion.identity); g.name = "Loose " + i; return g; }).ToArray(); foreach (var g in small.Concat(n.loose)) g.gameObject.SetActive(false); n.hat = PartyHat("Birthday hat", t).gameObject; n.hat.SetActive(false);
            // The parade goes once through the float graveyard, from behind the covered float to behind the moon.
            var p = Art.Body("Parade", root); var q = Net<Parade>(p); n.parade = q; var way = new List<Vector3>(); for (int i = 0; i + 1 < march.Length; i++) { Vector3 a = march[Mathf.Max(0, i - 1)], b = march[i], c = march[i + 1], d = march[Mathf.Min(march.Length - 1, i + 2)]; int parts = Mathf.CeilToInt(Vector3.Distance(b, c) / 1.1f); for (int k = 0; k < parts; k++) { float u = k / (float)parts; way.Add(0.5f * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u * u * u)); } } way.Add(march[march.Length - 1]);
            q.path = way.Select((w, i) => { var at = Physics.Raycast(new Vector3(w.x, 2.2f, w.z), Vector3.down, out var hit, 5f, 1) ? hit.point : w; if (Physics.CheckCapsule(at + Vector3.up * 0.6f, at + Vector3.up * 1.6f, 0.34f, 1)) Debug.LogError("[MonsterSuit] the parade walks into something at " + at); return Spot("March " + i, at, 0, p); }).ToArray();
            q.band = Enumerable.Range(0, 7).Select(i => Person(kinds[(i * 2 + 1) % 3], p, 1f)).ToArray(); q.steps = q.band.Select(b => b.gameObject.AddComponent<Dance>()).ToArray(); for (int i = 0; i < 7; i++) q.band[i].transform.position = q.path[0].position + V(0, 0, i * 0.01f);
            // The first one carries the drum. Nobody beats it.
            var drum = Part("Parade drum", q.band[0].transform, () => { Lathe("cloth red", V(0, 1.02f, 0.18f), Vector3.forward, Line2(0, 0.3f, 0.34f, 0.3f), 24, 0); foreach (var z in new[] { 0f, 0.34f }) { Ring("brass", V(0, 1.02f, 0.18f + z), 0.305f, 0.014f, Quaternion.identity, 24); Lathe("bone", V(0, 1.02f, 0.18f + z), z > 0 ? Vector3.forward : Vector3.back, Line2(0, 0.3f, 0.004f, 0), 24, 0); } }); foreach (var r in drum.GetComponentsInChildren<Renderer>()) r.renderingLayerMask = Moving;
        }
        static Transform PartyHat(string name, Transform parent) => Part(name, parent, () => { Lathe("dye yellow", Vector3.zero, Vector3.up, Line2(0, 0.088f, 0.22f, 0.004f), 18); for (int i = 1; i < 4; i++) Ring("cloth red", V(0, i * 0.052f, 0), 0.09f * (1 - i * 0.052f / 0.225f), 0.006f, Quaternion.Euler(90, 0, 0), 16); Ball("cloth red", V(0, 0.23f, 0), V(0.05f, 0.05f, 0.05f), 9, 6); });

        // ---------- toys and machines ----------

        static Item Toy(int kind, string extra = "") => Thing("Toy " + kind + extra, ItemKind.Toy, kind, Item.Toys[kind], false, b =>
        {
            Part("Toy " + kind, b, () =>
            {
                switch (kind)
                {
                    case 0: Lathe("felt pink", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.1f, 0.012f, 0.17f, 0.03f, 0.185f, 0.05f, 0.165f, 0.066f, 0.09f, 0.07f, 0), 22); Tube("felt pink", new[] { V(0, 0.03f, 0.16f), V(0, 0.03f, 0.27f) }, 0.03f, 9, 0); Beam("felt pink", V(0, 0.03f, 0.28f), V(0.1f, 0.018f, 0.05f)); break;
                    case 1: Ball("felt yellow", V(0, 0.07f, 0), V(0.17f, 0.14f, 0.23f), 16, 10); Ball("felt yellow", V(0, 0.18f, 0.06f), V(0.12f, 0.12f, 0.12f), 14, 9); Ball("dye red", V(0, 0.17f, 0.125f), V(0.07f, 0.024f, 0.07f), 10, 6); foreach (var s in new[] { -1, 1 }) Ball("black", V(s * 0.034f, 0.2f, 0.11f), V(0.018f, 0.022f, 0.014f), 7, 5); break;
                    case 2: Lathe("brass", V(0, 0.07f, 0), Vector3.forward, Line2(0.02f, 0.018f, 0.12f, 0.02f, 0.2f, 0.035f, 0.25f, 0.07f, 0.245f, 0.066f, 0.19f, 0.025f, 0.12f, 0.01f), 18); Ball("black", V(0, 0.07f, -0.04f), V(0.1f, 0.1f, 0.13f), 13, 9); break;
                    case 3: Ball("cloth red", V(0, 0.07f, 0.03f), V(0.17f, 0.12f, 0.34f), 14, 9, u => u.y < -0.55f); Ball("cloth red", V(0, 0.11f, -0.07f), V(0.15f, 0.16f, 0.15f), 12, 8, u => u.y > 0.6f); Beam("black", V(0, 0.018f, 0.02f), V(0.14f, 0.036f, 0.3f)); foreach (var z in new[] { 0.03f, 0.075f }) Tube("bone", new[] { V(-0.04f, 0.128f, z), V(0.04f, 0.128f, z) }, 0.006f, 5, 0, 0); break;
                    case 4: Lathe("steel", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.045f, 0.004f, 0.048f, 0.13f, 0.048f, 0.134f, 0.045f, 0.13f, 0.04f, 0.13f, 0), 20); Lathe("paper", Vector3.zero, Vector3.up, Line2(0.016f, 0.0487f, 0.118f, 0.0487f), 20, 0); break;
                    case 5: Lathe("glass", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.05f, 0.11f, 0.05f, 0.13f, 0.036f), 18, 0); Lathe("brass", V(0, 0.128f, 0), Vector3.up, Line2(0, 0.04f, 0.022f, 0.04f, 0.024f, 0), 18); Lathe("paper", Vector3.zero, Vector3.up, Line2(0.03f, 0.0508f, 0.085f, 0.0508f), 18, 0); break;
                    default: Ball("bone", V(0, 0.14f, -0.01f), V(0.17f, 0.17f, 0.24f), 16, 10); Ball("bone", V(0, 0.26f, 0.08f), V(0.09f, 0.11f, 0.09f), 12, 8); Ball("dye red", V(0, 0.325f, 0.075f), V(0.02f, 0.05f, 0.08f), 8, 6); Ball("dye yellow", V(0, 0.255f, 0.13f), V(0.03f, 0.025f, 0.05f), 8, 5); foreach (var s in new[] { -1, 1 }) { Ball("black", V(s * 0.034f, 0.275f, 0.11f), V(0.014f, 0.016f, 0.012f), 6, 5); Tube("dye yellow", new[] { V(s * 0.04f, 0.07f, 0), V(s * 0.04f, 0.008f, 0), V(s * 0.04f, 0.008f, 0.05f) }, 0.007f, 6, 0.01f); Ball("bone", V(s * 0.08f, 0.15f, -0.02f), V(0.03f, 0.09f, 0.16f), 9, 6); } Tube("brass", new[] { V(0.08f, 0.16f, 0.02f), V(0.13f, 0.16f, 0.02f) }, 0.008f, 7, 0); Beam("brass", V(0.14f, 0.16f, 0.02f), V(0.008f, 0.07f, 0.035f)); break;
                }
            }); if (kind == 4) Write(b, V(0, 0.067f, 0.0505f), 0, 0.034f, "MAYBE");
        }, V(0.24f, 0.2f, 0.24f), V(0.22f, -0.26f, 0.52f), V(0, 160, 0));

        static void Toys()
        {
            var t = Art.Body("Toybox", root); var b = Net<Toybox>(t); b.toys = new[] { Toy(0), Toy(0, " b"), Toy(0, " c"), Toy(0, " d"), Toy(1), Toy(1, " b"), Toy(1, " c"), Toy(2), Toy(3) };
            b.spots = Places("Toy places", (-6.2f, 0, 0.4f), (5.6f, 0, -4.2f), (10.2f, 0, 4.4f), (-13.4f, 0, -5.6f), (-17f, 0, 1f), (-2f, 0, 14.4f), (-6.9f, 0, 15f), (6.9f, 0, 12.6f), (19f, 0, 10f), (6f, 0, -13.6f), (-8f, 0, -17.2f), (0.2f, 0, 35.8f), (-7.4f, 0, 33.6f), (16.4f, 0, 43.6f), (14.4f, 0, 31.2f), (-2f, 0, 25f), (8.4f, 0, 26.4f), (15.2f, 0, 15.8f), (21.6f, 0, 21.2f), (-17.6f, 0, 15.2f), (7.8f, 0, 40f), (-6.6f, 1, 43.4f));
        }

        static void Machines_()
        {
            var v = Art.Body("Vending buttons", root); v.position = V(3.4f, 1.25f, 27.98f); var m = Net<Vending>(v); m.stock = new[] { Toy(3, " sold"), Toy(4), Toy(4, " b"), Toy(5), Toy(6) }; m.slot = Spot("Vending slot", V(3.3f, 0.1f, 27.55f), 180, v); m.lit = Dot("Vending light", v, V(0, 0.4f, -0.5f), new Color(1f, 0.85f, 0.62f), 1.6f, 3f);
            Write(v, V(0, 0.57f, 0.06f), 180, 0.11f, "THINGS"); Write(v, V(0, -0.72f, 0.06f), 180, 0.05f, "NO RETURNS. NO QUESTIONS.", "white");
            var c = Art.Body("Popcorn switch", root); c.position = V(-3.4f, 1.12f, 28.05f); var k = Net<Popcorn>(c); k.pops = Puff("Pops", c, V(-3.4f, 1.22f, 28.36f), new Color(1f, 0.96f, 0.84f), 1f, 26, 0.05f, 0.9f, true); { var pm = k.pops.main; pm.playOnAwake = false; pm.gravityModifier = 0.9f; pm.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 2.6f); pm.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.055f); var ps = k.pops.shape; ps.angle = 48; ps.radius = 0.05f; var pz = k.pops.sizeOverLifetime; pz.enabled = false; k.pops.GetComponent<ParticleSystemRenderer>().sharedMaterial = Paper(); }
            k.heap = Part("Popcorn heap", c, () => Heap("bone", Vector3.zero, 1.5f, 0.62f, 420, 0.06f, 11)); k.heap.position = V(-3.4f, 0.004f, 27.4f); k.heap.gameObject.SetActive(false);
            var g = Top(40.6f, 2f, 43.4f); var a = Art.Body("Confetti cannon", root); a.position = g + V(0, 0.935f, 0); a.rotation = Yaw(215); var w = Net<Cannon>(a); Part("Cannon wagon", a, () => { Beam("dye blue", V(0, -0.42f, -0.1f), V(0.5f, 0.2f, 1.3f)); foreach (var s in new[] { -1, 1 }) { Lathe("dye red", V(s * 0.32f, -0.55f, 0.1f), Vector3.right * s, Line2(0, 0.4f, 0.09f, 0.4f, 0.09f, 0.32f, 0.03f, 0.3f, 0.03f, 0.09f, 0.12f, 0.08f, 0.13f, 0), 24); Beam("dye blue", V(s * 0.2f, -0.18f, 0.05f), V(0.06f, 0.42f, 0.4f)); } Tube("iron", new[] { V(0.2f, -0.3f, -0.6f), V(0.3f, 0.05f, -0.72f) }, 0.018f, 8, 0); Ball("dye red", V(0.31f, 0.09f, -0.73f), V(0.08f, 0.08f, 0.08f), 10, 7); });
            w.barrel = Part("Cannon barrel", a, () => { Lathe("dye yellow", V(0, 0, -0.45f), Vector3.forward, Line2(-0.12f, 0, -0.1f, 0.12f, 0, 0.22f, 0.3f, 0.21f, 1.1f, 0.17f, 1.16f, 0.21f, 1.24f, 0.21f, 1.24f, 0.13f, 0.9f, 0.12f), 26); foreach (var z in new[] { 0.05f, 0.45f }) Ring("cloth red", V(0, 0, z - 0.45f + 0.1f), 0.215f, 0.016f, Quaternion.identity, 26); }); w.barrel.localRotation = Quaternion.Euler(-42, 0, 0); w.blast = Confetti("Blast", a, w.barrel.TransformPoint(V(0, 0, 0.85f)), 420, 13f, 16, w.barrel.rotation);
        }

        // ---------- belts, piles, and the last picture ----------

        static void Belts()
        {
            var t = Art.Body("Belts", root); var friend = Part("Head of a friend", t, () => { Ball("merry light", V(0, 0.15f, 0), V(0.21f, 0.28f, 0.24f), 18, 12); foreach (var s in new[] { -1, 1 }) { Ball("bone", V(s * 0.045f, 0.18f, 0.1f), V(0.045f, 0.05f, 0.03f), 9, 6); Ball("black", V(s * 0.045f, 0.18f, 0.114f), V(0.018f, 0.02f, 0.012f), 7, 5); } Ball("merry light", V(0, 0.145f, 0.12f), V(0.035f, 0.05f, 0.04f), 8, 6); Tube("black", new[] { V(-0.04f, 0.085f, 0.1f), V(0, 0.095f, 0.112f), V(0.04f, 0.085f, 0.1f) }, 0.005f, 5, 0.01f, 0); Ball("felt blue", V(0, 0.2f, -0.01f), V(0.25f, 0.22f, 0.27f), 18, 12, u => u.y < 0.05f); Beam("felt blue", V(0, 0.215f, 0.16f), V(0.17f, 0.014f, 0.12f)); });
            Conveyor Belt(string name, Vector3 a, Vector3 b, int many, float yaw, float pace) { var g = Art.Body(name, t); var c = g.gameObject.AddComponent<Conveyor>(); c.a = a; c.b = b; c.pace = pace; c.heads = Enumerable.Range(0, many).Select(i => { var h = Art.Body("On the belt " + i, g); h.SetPositionAndRotation(Vector3.Lerp(a, b, (i + 0.5f) / many), Yaw(yaw)); if (i == many / 2) { var f = Copy(friend, h, Vector3.zero, Quaternion.identity); f.localScale = Vector3.one * 1.25f; } else if (i % 3 == 1) One(Part(name + " giant " + i, h, () => Outside.Rest(i * 3 + many, Vector3.zero, Quaternion.identity, 0.52f, 14))); else Prop(kinds[i % 3] + "_Head", h, Vector3.zero); return h; }).ToArray(); return c; }
            Belt("Belt of heads", V(24.9f, 0.805f, 19.75f), V(24.9f, 0.805f, 27.55f), 7, 270, 0.32f); Belt("Belt behind the window", V(13.5f, 1.325f, 13.72f), V(21.1f, 1.325f, 13.72f), 6, 180, 0.42f).wide = 0; friend.gameObject.SetActive(false);
        }

        static void Piles()
        {
            var t = Art.Body("Piles", root); int n = 0;
            void Boxes(float x, float z, float yaw) { var g = Art.Body("Boxes " + n++, t); g.SetPositionAndRotation(Top(x, 0, z), Yaw(yaw)); var p = Net<Tumble>(g); var list = new List<Transform>(); foreach (var (a, b, c, turn) in new[] { (-0.3f, 0f, 0f, 4f), (0.3f, 0f, 0.03f, -7f), (-0.02f, 0.345f, 0.02f, 12f), (0.03f, 0.69f, 0f, -16f), (-0.01f, 1.035f, 0.02f, 30f) }) { var q = Art.Body("Box", g); q.localPosition = V(a, b, c); q.localRotation = Yaw(turn); Prop("cardboard_box_01", q, Vector3.zero); list.Add(q); } p.parts = list.ToArray(); p.way = g.forward; p.wide = 0.95f; var k = g.gameObject.AddComponent<BoxCollider>(); k.center = V(0, 0.6f, 0); k.size = V(1.0f, 1.2f, 0.44f); p.block = new Collider[] { k }; }
            void Barrels(float x, float z, float yaw, float far) { var g = Art.Body("Barrels " + n++, t); g.SetPositionAndRotation(Top(x, 0, z), Yaw(yaw)); var p = Net<Tumble>(g); p.rolls = true; p.way = g.forward; p.far = far; p.wide = 1.0f; var list = new List<Transform>(); foreach (var (y, w) in new[] { (0.3f, 0.32f), (0.3f, -0.32f), (0.82f, 0f) }) { var q = Art.Body("Barrel", g); q.localPosition = V(0, y, w); q.localRotation = Quaternion.Euler(0, 0, 90); Prop(w == 0 ? "Barrel_02" : "Barrel_01", q, V(0, -0.44f, 0)); list.Add(q); } p.parts = list.ToArray(); foreach (var s in new[] { -0.3f, 0.3f }) Beam("wood", g.TransformPoint(V(s, 0.05f, 0.62f)), V(0.09f, 0.1f, 0.16f), g.rotation); var k = g.gameObject.AddComponent<BoxCollider>(); k.center = V(0, 0.55f, 0); k.size = V(0.9f, 1.1f, 1.2f); p.block = new Collider[] { k }; }
            Boxes(-13.6f, -19.6f, 0); Boxes(-6.7f, 22.3f, 180); Boxes(19.6f, 44.6f, 90); Boxes(9.4f, -19.9f, 0); Barrels(-16.4f, -18.9f, 0, 5.2f); Barrels(28.6f, 20.4f, 90, 6.4f);
        }

        /// <summary>Red straps on the overhead rail, next to the way of the suits. One in every part of the ring.</summary>
        static void Straps()
        {
            var all = Art.Body("Rail straps", root); int n = 0; foreach (var near in new[] { V(-7, 0, 4.4f), V(19, 0, 4.6f), V(7, 0, 14.4f), V(3f, 0, 39.5f), V(-7, 0, 15.6f) })
            {
                var p = Map.Rail(Map.RailNear(near), out var dir); var side = Vector3.Cross(Vector3.up, dir); float yaw = Quaternion.LookRotation(dir).eulerAngles.y; var t = Art.Body("Strap " + n++, all); t.SetPositionAndRotation(V(p.x, 0, p.z) + side * 0.46f, Yaw(yaw)); var s = Net<Strap>(t); s.hook = true; s.inside = Spot("Inside", p + Vector3.down * Strap.Below, yaw, t); s.outside = Spot("Outside", V(p.x, 0.05f, p.z) + side * 0.2f, yaw, t);
                Part("Strap arm", t, () => { Beam("iron", V(-0.22f, Map.RailHeight + 0.02f, 0), V(0.5f, 0.04f, 0.05f)); Tube("iron", new[] { V(0, Map.RailHeight, 0), V(0, Map.RailHeight - 0.16f, 0) }, 0.014f, 7, 0); });
                s.grip = Part("Strap grip", t, () => { Beam("cloth red", V(0, Map.RailHeight - 0.5f, 0), V(0.05f, 0.72f, 0.014f)); Beam("brass", V(0, Map.RailHeight - 0.2f, 0), V(0.075f, 0.05f, 0.03f)); Ring("cloth red", V(0, Map.RailHeight - 0.99f, 0), 0.13f, 0.021f, Quaternion.identity, 18); }).gameObject;
            }
        }

        /// <summary>The five who want an autograph while the big door rises. Their places are searched here, so nobody stands in a crate.</summary>
        static void Fans_()
        {
            var t = Art.Body("Fans", root); var q = t.gameObject.AddComponent<Fans>(); q.exit = (ExitOrder)director.last; q.from = Spot("Fans come from", V(-5, 0, -7.2f), 180, t); bool Free(Vector3 p) => !Physics.CheckCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.6f, 0.3f, 1, QueryTriggerInteraction.Ignore); bool Way(Vector3 a, Vector3 b) { var d = b - a; return !Physics.CapsuleCast(a + Vector3.up * 0.5f, a + Vector3.up * 1.6f, 0.27f, d.normalized, d.magnitude, 1, QueryTriggerInteraction.Ignore); }
            var found = new List<Vector3>(); var middle = V(-8.6f, 0, -15.2f); var all = new List<Vector3>(); for (float x = -15; x < -1; x += 0.4f) for (float z = -18; z < -10.5f; z += 0.4f) all.Add(V(x, 0, z)); foreach (var p in all.OrderBy(p => Mathf.Abs(Vector3.Distance(p, middle) - 2.6f))) { if (found.Count == 5) break; if (p.x > -11f && p.x < -5.6f && p.z < -17f || found.Any(o => Vector3.Distance(o, p) < 1.5f) || !Free(p) || !Way(q.from.position, p)) continue; found.Add(p); }
            if (found.Count < 5) Debug.LogError("[MonsterSuit] only " + found.Count + " places for the fans"); q.spots = found.Select((p, i) => Spot("Fan stands " + i, p, 0, t)).ToArray(); q.fans = found.Select((p, i) => { var f = Person(kinds[(i + 1) % 3], t, 0.96f); f.transform.position = q.from.position; f.idle = "idle-subtle"; return f; }).ToArray();
            q.books = found.Select((p, i) => Part("Autograph book " + i, q.fans[i].transform, () => { Beam("cloth red", V(0, 0, 0), V(0.17f, 0.23f, 0.014f)); Beam("paper", V(0, 0.004f, -0.009f), V(0.15f, 0.2f, 0.008f)); Beam("brass", V(0.11f, 0.02f, -0.01f), V(0.012f, 0.15f, 0.012f), Quaternion.Euler(0, 0, 14)); }).gameObject).ToArray(); foreach (var b in q.books) foreach (var r in b.GetComponentsInChildren<Renderer>()) r.renderingLayerMask = Moving; foreach (var f in q.fans) f.gameObject.SetActive(false);
        }

        static void Lost_()
        {
            var t = Art.Body("Lost crew", root); var l = t.gameObject.AddComponent<LostCrew>(); l.eye = Art.Body("Eye", t); l.eye.position = V(0.3f, 2.15f, 41.3f); l.eye.rotation = Quaternion.LookRotation(V(0, 0.95f, 37.4f) - l.eye.position); l.bodies = new[] { -1.45f, 1.45f, 2.31f, -2.31f }.Select((x, i) => { var p = Person(kinds[i % 3], t); p.transform.SetPositionAndRotation(V(x, 0, 37.78f), Quaternion.identity); return p; }).ToArray(); foreach (var b in l.bodies) b.gameObject.SetActive(false); l.follow = Ray("Light on the lost crew", t, V(1.6f, 5.6f, 43.2f), V(0, 0.9f, 37.7f), Styles.Lamp, 120, 34, 16, true); l.follow.enabled = false;
            var van = UnityEngine.Object.FindAnyObjectByType<Van>(FindObjectsInactive.Include); if (van == null) return; var g = Art.Body("Passenger", van.shell); var q = g.gameObject.AddComponent<Passenger>(); q.body = Person("SuitGoat", g, 0.92f); q.body.transform.localPosition = van.shell.InverseTransformPoint(van.seats[3].position) + V(0.02f, -0.5f, -0.02f); q.body.gameObject.SetActive(false);
        }

        /// <summary>What golden buttons buy: it sits on the head that the others see.</summary>
        static GameObject[] Wears(Transform person)
        {
            var head = person.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head); var p = head.position; Transform Put_(Transform t, Vector3 at, Vector3 turn) { t.SetPositionAndRotation(p + at, Quaternion.Euler(turn)); foreach (var r in t.GetComponentsInChildren<Renderer>()) r.renderingLayerMask = Moving; t.gameObject.SetActive(false); return t; }
            // The mask, the goggles and the cap decide where a thing sits, so they are measured.
            var skin = new List<Vector3>(); foreach (var r in person.GetComponentsInChildren<SkinnedMeshRenderer>()) { var m = new Mesh(); r.BakeMesh(m, true); foreach (var v in m.vertices) skin.Add(r.transform.TransformPoint(v) - p); UnityEngine.Object.DestroyImmediate(m); } foreach (var r in person.GetComponentsInChildren<MeshFilter>()) foreach (var v in r.sharedMesh.vertices) skin.Add(r.transform.TransformPoint(v) - p);
            float Top_() => skin.Where(v => v.x * v.x + (v.z - 0.02f) * (v.z - 0.02f) < 0.0036f && v.y < 0.5f).Select(v => v.y).DefaultIfEmpty(0.22f).Max(); float Front(float a, float b, float wide) => skin.Where(v => v.y > a && v.y < b && Mathf.Abs(v.x) < wide && v.z < 0.5f).Select(v => v.z).DefaultIfEmpty(0.12f).Max(); float top = Top_(), nose = Front(0.02f, 0.09f, 0.05f), eyes = Front(0.1f, 0.15f, 0.08f); Debug.Log("[MonsterSuit] head: top " + top + " nose " + nose + " eyes " + eyes + " from " + skin.Count);
            return new[]
            {
                Put_(PartyHat("Wear hat", head), V(0, top - 0.03f, 0.015f), V(-8, 0, 9)), Put_(Part("Wear nose", head, () => Ball("hazard red", Vector3.zero, V(0.078f, 0.078f, 0.078f), 15, 10)), V(0, 0.06f, nose + 0.012f), Vector3.zero),
                Put_(Part("Wear glasses", head, () => { foreach (var s in new[] { -1, 1 }) { Ring("brass", V(s * 0.046f, 0, 0), 0.038f, 0.006f, Quaternion.identity, 20); Lathe("black", V(s * 0.046f, 0, -0.002f), Vector3.forward, Line2(0, 0.036f, 0.002f, 0), 18, 0); Tube("brass", new[] { V(s * 0.084f, 0, 0), V(s * 0.092f, 0, -0.12f) }, 0.003f, 6, 0); } Tube("brass", new[] { V(-0.009f, 0.006f, 0), V(0.009f, 0.006f, 0) }, 0.004f, 6, 0); }), V(0, 0.125f, eyes + 0.006f), Vector3.zero),
                Put_(Part("Wear crown", head, () => { Lathe("brass", Vector3.zero, Vector3.up, Line2(0, 0.098f, 0.055f, 0.102f, 0.055f, 0.097f, 0, 0.093f), 24); for (int i = 0; i < 7; i++) { var q = Yaw(i * 360f / 7); Tube("brass", new[] { q * V(0, 0.05f, 0.1f), q * V(0, 0.1f, 0.106f) }, 0.009f, 7, 0); Ball(i % 2 == 0 ? "dye red" : "dye blue", q * V(0, 0.115f, 0.107f), V(0.026f, 0.026f, 0.026f), 9, 6); } }), V(0, 0.2f, 0.015f), V(-6, 0, -6))
            }.Select(t => t.gameObject).ToArray();
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Makes a small map that already works in every way: rooms, doors, lockers, the rail, Mr. Hush, empty suits, three orders and a way out.
    /// It is in the room list, online and in the tests from the first second. Then you change it into whatever the new map should be.
    /// </summary>
    public static partial class Works
    {
        public static string Starter(string title, string id, int least = 1, int most = 4, bool hidden = false)
        {
            string scene = "Map_" + new string(title.Where(char.IsLetterOrDigit).ToArray()), path = Root + "/Scenes/" + scene + ".unity"; if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null && !hidden) return "There is already a map with this name.";
            pack = "Maps/" + scene + " "; try { Make(title, id, least, most, hidden, scene, path); } finally { pack = ""; Map.Use(null); } return null;
        }

        static void Make(string title, string id, int least, int most, bool hidden, string scene, string path)
        {
            Fresh(); Folder(Root + "/Scenes"); Folder(Root + "/Prefabs/Maps"); Folder(Root + "/Prefabs/Parts/Maps"); var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(s, path);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.02f, 0.024f, 0.03f); RenderSettings.skybox = null; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = AssetDatabase.LoadAssetAtPath<Cubemap>(Root + "/Prefabs/Dark.cubemap");
#if !VOLUMETRIC_FOG
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.03f; RenderSettings.fogColor = new Color(0.018f, 0.022f, 0.026f);
#endif
            level = new GameObject("Level").transform; Shell.lamps = Body("Lamps", level); root = Body("Works", null);

            // 1. The night, and the plan of the rooms. Everything that asks "where am I" reads it from here.
            var night = Body("Night", root); var plan = night.gameObject.AddComponent<MapPlan>(); director = Net<GameDirector>(night);
            plan.rooms = new[] { Room(1, "Hall", "Workshop", -10, -8, 10, 8, 5), Room(2, "Break", "Break room", -18, -8, -10, 0, 3.4f), Room(3, "Store", "Store", 10, -8, 18, 8, 4), Room(4, "Back", "Back room", -18, 0, -10, 8, 3.4f) }; plan.rail = new[] { new Vector2(-7, 5), new Vector2(-7, -5), new Vector2(7, -5), new Vector2(7, 5) }; plan.fitting = new Vector3(7, 0, 5); plan.watchFrom = new Vector3(-9, 4, -7); plan.watchTurn = new Vector3(20, 50, 0); Map.Use(plan);

            // 2. Floor, ceiling and walls. The solid boxes are what people walk on and bump into.
            foreach (var r in plan.rooms)
            {
                var mid = r.Center + Vector3.up; float wide = r.x1 - r.x0, deep = r.z1 - r.z0; Face(Mat("floor hall"), r.Center, Vector3.right * wide, Vector3.forward * deep, mid, 2); Face(Mat("ceiling sheet"), r.Center + Vector3.up * r.h, Vector3.right * wide, Vector3.back * deep, mid, 2); Solid("Floor " + r.name, r.Center + Vector3.down * 0.25f, new Vector3(wide, 0.5f, deep));
                Shell.Tubes(r.Center.x - wide / 4, r.h - 0.3f, r.Center.z, false, 22, true); Shell.Tubes(r.Center.x + wide / 4, r.h - 0.3f, r.Center.z, false, 22, false, r.index == 3 ? 0.6f : 0); Shell.Red(r.x0 + 0.12f, 2.6f, r.Center.z + 1.8f, 90, 7);
            }
            Wall(new Vector3(-18, 0, 8), new Vector3(18, 0, 8), 5); Wall(new Vector3(-18, 0, -8), new Vector3(18, 0, -8), 5, (15.5f, 3.2f, 2.9f)); Wall(new Vector3(-18, 0, -8), new Vector3(-18, 0, 8), 5); Wall(new Vector3(18, 0, -8), new Vector3(18, 0, 8), 5);
            Wall(new Vector3(-10, 0, -8), new Vector3(-10, 0, 8), 5, (-4, 1.1f, 2.2f), (4, 1.1f, 2.2f)); Wall(new Vector3(10, 0, -8), new Vector3(10, 0, 8), 5, (-4, 1.1f, 2.2f), (4, 2.4f, 2.6f)); Wall(new Vector3(-18, 0, 0), new Vector3(-10, 0, 0), 5, (-14, 1.1f, 2.2f));
            for (int i = 0; i < 4; i++) { var c = plan.rail[i]; var e = plan.rail[(i + 1) % 4]; Girder("iron", new Vector3(c.x, 3.16f, c.y), new Vector3(e.x, 3.16f, e.y), 0.16f, 0.12f); }

            // 3. Furniture is anything from Art/Props. Give it a solid box if people should not walk through it.
            void Thing_(string model, float x, float z, float yaw, Vector3 size) { Put(model, new Vector3(x, 0, z), yaw); Solid(model, new Vector3(x, size.y / 2, z), size, Yaw(yaw)); }
            foreach (float x in new[] { -4f, 0f, 4f }) { Thing_("sewing", x, 1.6f, 0, new Vector3(1.1f, 1.1f, 0.6f)); Thing_("sewing", x, -1.6f, 180, new Vector3(1.1f, 1.1f, 0.6f)); } Thing_("wooden_crate_01", 16.8f, 6.8f, 20, new Vector3(0.9f, 0.8f, 0.9f)); Thing_("wooden_crate_01", 12f, -6.9f, 70, new Vector3(0.9f, 0.8f, 0.9f));
            Solid("Outside", new Vector3(15.5f, -0.25f, -11), new Vector3(6, 0.5f, 6)); Face(Mat("floor hall"), new Vector3(15.5f, 0, -11), Vector3.right * 6, Vector3.forward * 6, new Vector3(15.5f, 1, -11), 2); foreach (float x in new[] { 12.4f, 18.6f }) Solid("Outside wall", new Vector3(x, 2, -11), new Vector3(0.2f, 4, 6)); Solid("Outside end", new Vector3(15.5f, 2, -14.1f), new Vector3(6, 4, 0.2f));
            Save("Maps/" + scene, level); Walkable("Maps/" + scene + " floor", new Bounds(new Vector3(0, 2, -2), new Vector3(44, 10, 30)));

            // 4. Doors and hiding places.
            Door_("Door 1", new Vector3(-10, 0, -4), 90); Door_("Door 2", new Vector3(-10, 0, 4), 90); Door_("Door 3", new Vector3(10, 0, -4), 90); Door_("Door 4", new Vector3(-14, 0, 0), 0);
            foreach (var (x, z, yaw) in new[] { (-17.5f, -4f, 90f), (-17.5f, 5f, 90f), (9.5f, 0f, 270f), (17.5f, 0f, 270f), (-2f, 7.5f, 180f) }) Locker_(x, z, yaw);
            RailSuits();

            // 5. The orders. One is first, one is last, the rest come by chance. They find their place in the night by themselves.
            var a = Order_<ChoreOrder>("Order power", "Bring back the power", "Nothing in here works without it.", "Look for the grey boxes on the walls."); a.turn = Turn.First; a.chores = new[] { Chore_(a, "Switch on the breakers", "Switch it on", 1.5f, "switch", (1, 2, 3, 3), (-13f, 7.8f, 180), (17.8f, 3f, 270), (6f, -7.8f, 0), (-6f, 7.8f, 180)) };
            var b = Order_<ChoreOrder>("Order machines", "Wake up the machines", "They have to run before the shift ends.", "The machines are in the workshop."); b.chores = new[] { Chore_(b, "Oil the machines", "Oil it", 2.5f, "tape_in", (2, 3, 4, 5), (-4f, 1.2f, 0), (0f, 1.2f, 0), (4f, 1.2f, 0), (-4f, -1.2f, 180), (0f, -1.2f, 180), (4f, -1.2f, 180)), Chore_(b, "Start the main belt", "Start the belt", 2f, "main_line", (1, 1, 1, 1), (9.8f, 7f, 270)) };
            var o = Order_<ChoreOrder>("Order store", "Count the store", "Somebody has taken things.", "The store is east of the workshop."); o.inOrder = false; o.chores = new[] { Chore_(o, "Count the crates", "Count them", 2f, "paper", (2, 2, 3, 3), (16.4f, 6f, 0), (12.4f, -6.2f, 0), (17.6f, -5f, 270)), Chore_(o, "Knock on the pipes", "Knock", 1f, "knock", (1, 2, 2, 3), (10.3f, 6.6f, 90), (17.8f, -2f, 270), (14f, 7.8f, 180)) };
            var w = Order_<WalkOutOrder>("Order out", "Get out", "All orders are done.", "The shutter is in the store."); var gate = Body("Gate place", w.transform); gate.position = new Vector3(15.5f, 0, -8); w.gate = Part("Gate", gate, () => Beam("shutter", new Vector3(0, 1.45f, 0), new Vector3(3.2f, 2.9f, 0.08f))); var gc = gate.gameObject.AddComponent<BoxCollider>(); gc.center = Vector3.up * 1.45f; gc.size = new Vector3(3.2f, 2.9f, 0.2f); w.gateWall = gc; w.exit = Spot("Exit", new Vector3(15.5f, 0, -11.5f), 180, w.transform); w.seconds = 20; Box_(w.transform, new Vector3(13.2f, 1.3f, -7.8f), 0); Work(w, 0, new Vector3(13.2f, 1.3f, -7.7f)); w.marks = new[] { Spot("Switch", new Vector3(13.2f, 1.3f, -7.7f), 0, w.transform) };

            // 6. The clock that starts the shift, where people begin, where they hang, and where empty suits work.
            Clock_(new Vector3(-17.85f, 1.35f, -6.4f), 90); director.starts = Enumerable.Range(0, 4).Select(i => Spot("Start " + i, new Vector3(-14.6f + i % 2 * 1.4f, 0.05f, -5.6f + i / 2 * 1.4f), 270)).ToArray(); director.hooks = Enumerable.Range(0, 4).Select(i => Spot("Hook " + i, new Vector3(5.6f + i * 0.9f, 0.5f, 7.4f), 180)).ToArray();
            director.stations = new[] { (-4f, 2.6f, 180f), (0f, 2.6f, 180f), (4f, 2.6f, 180f), (-4f, -2.6f, 0f), (4f, -2.6f, 0f), (-8f, 6f, 90f), (8f, -6f, 270f), (14f, 5f, 0f), (14f, -3f, 180f), (-14f, 5f, 0f), (-12f, 2f, 90f), (0f, -6.5f, 0f) }.Select((q, i) => Spot("Station " + i, new Vector3(q.Item1, 0, q.Item2), q.Item3)).ToArray(); var f = new GameObject("Spark").AddComponent<Light>(); f.transform.SetParent(root); f.type = LightType.Point; f.range = 9; f.color = new Color(0.7f, 0.85f, 1f); f.enabled = false; director.flash = f;

            // 7. Who walks around. Another monster is its own class that inherits from Monster. Put it here instead of Mr. Hush.
            Foreman(); Crowd(6); director.playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Player.prefab");
            Factory.Volumes(true); var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); Factory.Eye(cam); cam.transform.SetPositionAndRotation(plan.watchFrom, Quaternion.Euler(plan.watchTurn)); EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s, path);

            // 8. The card. From now on the map is in the game.
            string cardPath = "Assets/MonsterSuit/Resources/Maps/" + scene.Substring(4) + ".asset"; Folder("Assets/MonsterSuit/Resources/Maps"); var card = AssetDatabase.LoadAssetAtPath<MapCard>(cardPath); if (card == null) { card = ScriptableObject.CreateInstance<MapCard>(); AssetDatabase.CreateAsset(card, cardPath); } card.id = id; card.title = title; card.scene = scene; card.job = "NEW JOB"; card.owner = "Nobody knows who called."; card.about = "A new map. Write here what waits for the crew."; card.place = hidden ? 99 : 10 + Resources.LoadAll<MapCard>("Maps").Length; card.least = least; card.most = most; card.hidden = hidden; EditorUtility.SetDirty(card); AssetDatabase.SaveAssets(); Interface.Scenes(); Debug.Log("[MonsterSuit] new map: " + path);
        }

        static Map.Room Room(int i, string name, string title, float x0, float z0, float x1, float z1, float h) => new Map.Room { index = i, name = name, title = title, x0 = x0, z0 = z0, x1 = x1, z1 = z1, y = 0, h = h };
        /// <summary>A straight wall with holes in it. A hole is where it is along the wall, how wide and how high.</summary>
        static void Wall(Vector3 a, Vector3 b, float h, params (float at, float w, float h)[] holes)
        {
            bool x = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z); float from = x ? a.x : a.z, to = x ? b.x : b.z, fix = x ? a.z : a.x; void Block(float p, float q, float y0, float y1) { if (q - p < 0.02f || y1 - y0 < 0.02f) return; var mid = x ? new Vector3((p + q) / 2, (y0 + y1) / 2, fix) : new Vector3(fix, (y0 + y1) / 2, (p + q) / 2); var size = x ? new Vector3(q - p, y1 - y0, 0.2f) : new Vector3(0.2f, y1 - y0, q - p); Beam("wall brick", mid, size, null, 2, new Vector3(0, -50, 0)); Solid("Wall", mid, size); }
            float at = from; foreach (var g in holes.OrderBy(q => q.at)) { Block(at, g.at - g.w / 2, 0, h); Block(g.at - g.w / 2, g.at + g.w / 2, g.h, h); at = g.at + g.w / 2; } Block(at, to, 0, h);
        }
        static T Order_<T>(string name, string title, string reason, string tip) where T : WorkOrder { var o = Net<T>(Body(name, root)); o.title = title; o.reason = reason; o.tip = tip; o.marks = new Transform[0]; return o; }
        static Chore Chore_(ChoreOrder o, string text, string prompt, float seconds, string sound, (int, int, int, int) many, params (float x, float z, float yaw)[] at)
        {
            return new Chore { text = text, prompt = prompt, seconds = seconds, sound = sound, one = many.Item1, two = many.Item2, three = many.Item3, four = many.Item4, places = at.Select((q, i) => { var p = new Vector3(q.x, 1.2f, q.z); if (sound == "switch" || sound == "main_line") Box_(o.transform, p, q.yaw); return Work(o, i, p + Yaw(q.yaw) * Vector3.forward * 0.12f); }).ToArray() };
        }
        static void Box_(Transform parent, Vector3 at, float yaw) { var b = Part("Switch box", parent, () => { Beam("panel", Vector3.zero, new Vector3(0.42f, 0.6f, 0.12f)); Beam("hazard red", new Vector3(0, 0.05f, 0.08f), new Vector3(0.06f, 0.24f, 0.05f)); }); b.SetPositionAndRotation(at, Yaw(yaw)); }
        static void Door_(string name, Vector3 at, float yaw)
        {
            const float w = 1.04f, h = 2.12f; var t = Body(name, root); t.SetPositionAndRotation(at, Yaw(yaw)); var d = Net<Door>(t); d.hinge = Body("Hinge", t); d.hinge.localPosition = new Vector3(-w / 2, 0.01f, 0); Part("Plain door", d.hinge, () => { Beam("door green", new Vector3(w / 2, h / 2, 0), new Vector3(w, h, 0.05f)); foreach (var s in new[] { -1f, 1f }) Beam("brass", new Vector3(w - 0.11f, 1.02f, s * 0.04f), new Vector3(0.05f, 0.18f, 0.04f)); }); var c = t.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, h / 2, 0); c.size = new Vector3(w, h, 0.09f); d.panel = c;
        }
        static void Locker_(float x, float z, float yaw) { var t = Body("Locker", root); t.SetPositionAndRotation(new Vector3(x, 0, z), Yaw(yaw)); Prop("locker", t, Vector3.zero); var c = t.gameObject.AddComponent<BoxCollider>(); c.center = Vector3.up; c.size = new Vector3(1.32f, 2, 0.46f); var h = Net<Hide>(t); h.inside = Spot("Inside", t.TransformPoint(0, 0.02f, 0.02f), yaw, t); h.outside = Spot("Outside", t.TransformPoint(0, 0.05f, 0.85f), yaw, t); }
        static void Clock_(Vector3 at, float yaw) { var t = Body("Time clock", root); t.SetPositionAndRotation(at, Yaw(yaw)); Part("Time clock plain", t, () => { Beam("wood", Vector3.zero, new Vector3(0.44f, 0.72f, 0.2f)); Beam("panel", new Vector3(0, -0.02f, 0.105f), new Vector3(0.34f, 0.16f, 0.02f)); }); var c = Net<TimeClock>(t); c.point = Spot("Slot", t.TransformPoint(0, 0, 0.15f), yaw, t); }
    }

    /// <summary>The small window behind the menu item.</summary>
    public class NewMap : EditorWindow
    {
        string title_ = "", problem = ""; int least = 1, most = 4;
        [MenuItem("Monster Suit/Make a new map...")] static void Open() { var w = GetWindow<NewMap>(true, "A new map"); w.minSize = new Vector2(420, 190); }
        void OnGUI()
        {
            EditorGUILayout.HelpBox("Makes a small map that already works alone and online. Then change it into yours. Docs/NEW-MAP.md explains every part.", MessageType.Info); title_ = EditorGUILayout.TextField("Name of the map", title_); least = EditorGUILayout.IntSlider("Players at least", least, 1, 4); most = EditorGUILayout.IntSlider("Players at most", most, least, 4); string id = new string(title_.ToLowerInvariant().Select(c => c >= 'a' && c <= 'z' || c >= '0' && c <= '9' ? c : '-').ToArray()).Trim('-'); if (problem.Length > 0) EditorGUILayout.HelpBox(problem, MessageType.Error);
            using (new EditorGUI.DisabledScope(id.Length < 3)) if (GUILayout.Button("Make it", GUILayout.Height(30)) && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) { problem = Works.Starter(title_.Trim(), id, least, most) ?? ""; if (problem.Length == 0) Close(); }
        }
        /// <summary>The hidden one that the automatic tests play, to prove that a map made this way works online.</summary>
        public static void Test() { string p = Works.Starter("Test Yard", "test-yard", 1, 4, true); if (p != null) Debug.LogError("[MonsterSuit] " + p); }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The jobs that belong to the show: Merry's face, the curtain, the audience, the films, the heads, the cake, the drums, the coats, and everything on the side.</summary>
    public static partial class Works
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static List<Vector2> Line2(params float[] v) { var l = new List<Vector2>(); for (int i = 0; i + 1 < v.Length; i += 2) l.Add(new Vector2(v[i], v[i + 1])); return l; }
        /// <summary>A lamp that lights the theater and the stage, and everything that moves.</summary>
        static Light Ray(string name, Transform parent, Vector3 at, Vector3 aim, Color c, float power, float angle, float range, bool shadow)
        {
            var l = new GameObject(name).AddComponent<Light>(); l.transform.SetParent(parent, false); l.transform.SetPositionAndRotation(at, Quaternion.LookRotation(aim - at)); l.type = LightType.Spot; l.spotAngle = angle; l.innerSpotAngle = angle * 0.82f; l.range = range; l.intensity = power; l.color = c; l.shadows = shadow ? LightShadows.Soft : LightShadows.None; l.gameObject.AddComponent<UniversalAdditionalLightData>().renderingLayers = Map.Layer(15) | Map.Layer(16) | Map.Outdoors; return l;
        }
        static Light Dot(string name, Transform parent, Vector3 at, Color c, float power, float range) { var l = new GameObject(name).AddComponent<Light>(); l.transform.SetParent(parent, false); l.transform.localPosition = at; l.type = LightType.Point; l.range = range; l.intensity = power; l.color = c; l.shadows = LightShadows.None; return l; }
        /// <summary>A material of one color that can glow by itself.</summary>
        static Material Glass(string name, Color c, float glow)
        {
            string path = Root + "/Materials/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); } m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.35f); if (glow > 0) { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; m.SetColor("_EmissionColor", c * glow); } EditorUtility.SetDirty(m); return m;
        }

        // ---------- one piece instead of ten ----------

        static readonly List<Material> cells = new List<Material>(); static Material sheet; const int Side = 8;
        /// <summary>Joins everything a part is made of into one piece with one material. The colors come from a small sheet. For things that stand around in large numbers.</summary>
        static Transform One(Transform part)
        {
            var filters = part.GetComponentsInChildren<MeshFilter>(); var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            foreach (var f in filters) { var m = f.sharedMesh; var mat = f.GetComponent<MeshRenderer>().sharedMaterial; int cell = cells.IndexOf(mat); if (cell < 0) { cell = cells.Count; cells.Add(mat); } var spot = new Vector2((cell % Side + 0.5f) / Side, (cell / Side + 0.5f) / Side); var to = part.worldToLocalMatrix * f.transform.localToWorldMatrix; int s = v.Count; foreach (var p in m.vertices) { v.Add(to.MultiplyPoint3x4(p)); uv.Add(spot); } foreach (var q in m.normals) n.Add(to.MultiplyVector(q).normalized); foreach (var i in m.triangles) tri.Add(s + i); }
            var mesh = new Mesh { name = part.name + " in one piece", indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); mesh.RecalculateTangents(); string path = Root + "/Prefabs/Parts/" + pack + part.name + " one.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(mesh, path);
            foreach (var f in filters) UnityEngine.Object.DestroyImmediate(f.gameObject); part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; var r = part.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = Sheet; r.renderingLayerMask = Moving; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; return part;
        }
        static Material Sheet { get { if (sheet != null) return sheet; string path = Root + "/Materials/Color sheet.mat"; sheet = AssetDatabase.LoadAssetAtPath<Material>(path); if (sheet == null) { sheet = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(sheet, path); } sheet.SetFloat("_Smoothness", 0.12f); return sheet; } }
        /// <summary>Paints the sheet after all pieces are known: for every material its own average color.</summary>
        static void PaintSheet()
        {
            const int px = 8; var t = new Texture2D(Side * px, Side * px, TextureFormat.RGB24, false); for (int i = 0; i < cells.Count && i < Side * Side; i++) { var m = cells[i]; var c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white; var map = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : null; if (map != null) { var rt = RenderTexture.GetTemporary(16, 16, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var half = RenderTexture.GetTemporary(128, 128, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(map, half); Graphics.Blit(half, rt); RenderTexture.active = rt; var s = new Texture2D(16, 16, TextureFormat.RGB24, false); s.ReadPixels(new Rect(0, 0, 16, 16), 0, 0); var all = s.GetPixels(); Color sum = Color.black; foreach (var q in all) sum += q / all.Length; c = new Color(c.r * sum.r, c.g * sum.g, c.b * sum.b); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt); RenderTexture.ReleaseTemporary(half); UnityEngine.Object.DestroyImmediate(s); } for (int y = 0; y < px; y++) for (int x = 0; x < px; x++) t.SetPixel(i % Side * px + x, i / Side * px + y, c); }
            string path = Root + "/Art/Color sheet.png"; File.WriteAllBytes(path, t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t); AssetDatabase.ImportAsset(path); if (AssetImporter.GetAtPath(path) is TextureImporter ti && (ti.mipmapEnabled || ti.filterMode != FilterMode.Point)) { ti.mipmapEnabled = false; ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.SaveAndReimport(); } Sheet.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path)); Sheet.SetColor("_BaseColor", Color.white); EditorUtility.SetDirty(Sheet); if (cells.Count > Side * Side) Debug.LogError("[MonsterSuit] the color sheet is too small for " + cells.Count + " colors"); cells.Clear();
        }

        // ---------- order 1: his face ----------

        static void Power()
        {
            var t = Art.Body("Order face", root); var o = Net<PowerOrder>(t); director.first = o; o.title = "Give him his eyes back"; o.reason = "The power of the whole factory runs through Merry. Without his eyes, his nose and his teeth he does not wake up."; o.tip = "Merry is the five meter head in the sewing hall.";
            var c = V(0, 2f, 5f); var size = V(5f, 6f, 3.6f); Vector3 On(float x, float y, float off = 0) { var u = V(x, y, Mathf.Sqrt(Mathf.Max(0, 1 - x * x - y * y))); var n = V(u.x / size.x, u.y / size.y, u.z / size.z).normalized; return c + Yaw(180) * (Vector3.Scale(u, size / 2) + n * off); }
            var eye = new[] { "dye blue", "dye green" }.Select((iris, i) => Part("Glass eye " + i, t, () => { Ball("bone", Vector3.zero, Vector3.one, 26, 18); Lathe(iris, Vector3.zero, Vector3.forward, Line2(0.405f, 0.288f, 0.452f, 0.22f, 0.488f, 0.12f, 0.506f, 0), 24, 0); Lathe("black", Vector3.zero, Vector3.forward, Line2(0.474f, 0.16f, 0.496f, 0.1f, 0.513f, 0), 20, 0); Lathe("merry light", Vector3.zero, V(0.2f, 0.24f, 1f), Line2(0.508f, 0.035f, 0.514f, 0), 10, 0); })).ToArray();
            var nose = Part("Red nose", t, () => { Ball("hazard red", Vector3.zero, Vector3.one, 26, 18); Tube("black", new[] { V(0, 0, -0.44f), V(0, 0, -0.54f) }, 0.12f, 14, 0); });
            // The parts: as big as a beach ball in your arms, and a good deal bigger in his face.
            Transform Look(Transform part, Transform parent, Vector3 at, float d, bool watches, float yaw) { var p = Art.Body("Pivot", parent); p.localPosition = at; p.localRotation = Yaw(yaw); var k = Copy(part, p, Vector3.zero, Quaternion.identity); k.localScale = Vector3.one * d; if (part != nose) k.gameObject.AddComponent<Eyeball>().watches = watches; return p; }
            o.fuses = Enumerable.Range(0, 3).Select(i => Thing(i == 2 ? "Merrys nose" : "Merrys eye " + i, ItemKind.Fuse, i, i == 2 ? "his nose" : i == 0 ? "his left eye" : "his right eye", true, b => Look(i == 2 ? nose : eye[i], b, V(0, 0.29f, 0), 0.58f, false, 0), V(0.58f, 0.58f, 0.58f), V(0, -0.66f, 0.78f), V(0, 180, 0), 0.92f)).ToArray();
            o.inFace = new[] { Look(eye[0], t, c + V(-0.9f, 1.26f, -1.25f), 0.98f, true, 180).gameObject, Look(eye[1], t, c + V(0.9f, 1.26f, -1.25f), 0.98f, true, 180).gameObject, Look(nose, t, c + V(0, 0.42f, -2.0f), 0.9f, false, 180).gameObject }; foreach (var g in o.inFace) g.SetActive(false); foreach (var e in eye) e.gameObject.SetActive(false); nose.gameObject.SetActive(false);
            // Seven teeth along the upper lip, each with a number.
            var tooth = Part("Tooth", t, () => { Beam("bone", V(0, -0.05f, 0), V(0.21f, 0.3f, 0.1f)); Beam("bone", V(0, -0.2f, 0), V(0.17f, 0.04f, 0.08f)); }); o.levers = new Transform[7]; o.loads = new Lettering[7];
            for (int k = 0; k < 7; k++) { int i = 3 - k; float a = Mathf.PI / 2 + i * 0.27f; var at = On(Mathf.Cos(a) * 0.37f, -0.25f + Mathf.Sin(a) * 0.2f, -0.1f); /* counted from the left, as you see them */ var l = Copy(tooth, t, at, Quaternion.Euler(0, i * 7f, -i * 6f)); l.name = "Tooth " + k; o.levers[k] = l; o.loads[k] = Write(l, V(0, -0.08f, -0.054f), 180, 0.13f, ""); Work(o, 10 + k, at + V(0, -0.08f, -0.1f), 2.4f); } tooth.gameObject.SetActive(false);
            // His mouth is shut with his own tongue until the light is on.
            o.lid = Part("Tongue", t, () => { Ball("cloth red", V(0, 0.92f, 3.5f), V(2.1f, 1.86f, 0.62f), 26, 16); Tube("felt pink", new[] { V(0, 1.6f, 3.2f), V(0, 1f, 3.17f), V(0, 0.4f, 3.24f) }, 0.035f, 7, 0.1f); }); var lc = o.lid.gameObject.AddComponent<BoxCollider>(); lc.center = V(0, 0.95f, 3.5f); lc.size = V(1.9f, 1.8f, 0.36f);
            o.box = Spot("Mouth", V(0, 1.2f, 3.0f), 180, t); o.voice = Spot("Voice", V(0, 1.5f, 3.4f), 180, t); Work(o, 0, V(0, 1.35f, 3.0f), 2.4f); Work(o, 20, V(0, 2.12f, 2.55f), 2.6f);
            o.sneeze = Puff("Sneeze", t, V(0, 1.2f, 3f), new Color(0.75f, 0.8f, 0.78f, 0.4f), 0.35f, 260, 0.7f, 1.1f, false); o.sneeze.transform.rotation = Yaw(180); var sm = o.sneeze.main; sm.startSpeed = new ParticleSystem.MinMaxCurve(5f, 11f); var ss = o.sneeze.shape; ss.angle = 26; ss.radius = 0.45f; var sv = o.sneeze.limitVelocityOverLifetime; sv.enabled = true; sv.dampen = 0.12f; sv.limit = 1.2f;
            // The sign next to him.
            var sign = Art.Body("Merrys sign", t); sign.SetPositionAndRotation(V(-2.55f, 0, 3.15f), Yaw(12)); Part("Merrys sign board", sign, () => { foreach (var s in new[] { -0.55f, 0.55f }) Beam("wood", V(s, 0.95f, 0.05f), V(0.07f, 1.9f, 0.07f)); Beam("wood", V(0, 1.55f, 0), V(1.5f, 0.86f, 0.05f)); Beam("black", V(0, 1.55f, -0.028f), V(1.38f, 0.74f, 0.01f), null, 0); }); o.need = Write(sign, V(0, 1.72f, -0.04f), 180, 0.135f, "", "white"); o.now = Write(sign, V(0, 1.4f, -0.04f), 180, 0.135f, "", "white");
            // One for each room. Somebody had fun when they put them there.
            o.places = Places("Face places", (-19.4f, 0f, 6.1f), (24.4f, 0f, 9.9f), (-6.4f, 0f, 18.8f), (9.4f, 0f, 12.4f), (-17.4f, 0f, -7.4f), (18.6f, 0.86f, 21.3f), (-16.2f, 0.9f, 19.3f), (0.8f, 1.1f, 26.4f), (1.45f, 0.48f, 37.8f), (7.6f, 0.92f, -13f), (-4.6f, 0f, -18.4f), (13.9f, 0f, -5.6f), (18.2f, 0f, 34.4f)); o.marks = new[] { o.box };
            // The old panel in the boiler room is dead, and somebody left a note.
            var old = Art.Body("Dead panel", root); old.position = V(16.5f, 0, -16.8f); Part("Dead panel body", old, () => { Beam("panel", V(0, 1.55f, 0.02f), V(2.3f, 1.5f, 0.05f)); foreach (var y in new[] { 2.33f, 0.77f }) Beam("iron", V(0, y, 0.04f), V(2.36f, 0.06f, 0.1f)); foreach (var s in new[] { -1.15f, 1.15f }) Beam("iron", V(s, 1.55f, 0.04f), V(0.06f, 1.6f, 0.1f)); for (int i = 0; i < 7; i++) Beam("black", V(0.62f - i * 0.2f, 1.1f, 0.06f), V(0.12f, 0.34f, 0.04f)); Beam("black", V(-0.86f, 1.35f, 0.06f), V(0.3f, 0.6f, 0.05f)); for (int i = 0; i < 3; i++) Tube("cable", new[] { V(-0.94f + i * 0.08f, 1.5f, 0.08f), V(-0.9f + i * 0.1f, 1.1f, 0.2f), V(-1f + i * 0.12f, 0.62f, 0.14f) }, 0.012f, 6, 0.08f); Beam("paper", V(0.1f, 1.82f, 0.05f), V(1.3f, 0.62f, 0.008f), Quaternion.Euler(0, 0, 2)); for (int i = 0; i < 5; i++) Tube("cable", new[] { V(-0.8f + i * 0.4f, 2.36f, 0.05f), V(-0.8f + i * 0.4f, 4.6f, 0.02f) }, 0.022f, 6, 0); });
            var no = new[] { ("OUT OF ORDER", 1.98f, 0.13f), ("SINCE 1961", 1.82f, 0.09f), ("ASK THE BIG HEAD", 1.67f, 0.1f) }; foreach (var (s, y, h) in no) Write(old, V(0.1f, y, 0.058f), 0, h, s).transform.localRotation = Quaternion.Euler(0, 0, 2);
        }

        // ---------- the curtain ----------

        static void Drapes()
        {
            var t = Art.Body("Curtain", root); t.position = V(0, 0, 42.3f); var c = t.gameObject.AddComponent<Curtain>(); c.halves = new Transform[2]; var cloth = new List<Renderer>();
            for (int k = 0; k < 2; k++) { int s = k == 0 ? -1 : 1; var h = Part("Curtain half " + k, t, () => Shell.Drape("cloth red", Vector3.zero, V(-s * 11.9f, 0, 0), 1.02f, 7.5f, 0.34f, 0.1f, V(0, 2, -4))); h.localPosition = V(s * 11.85f, 0, 0); c.halves[k] = h; foreach (var r in h.GetComponentsInChildren<Renderer>()) { cloth.Add(r); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided; } } c.cloth = cloth.ToArray();
            // Two taps over the long trough in the washroom.
            foreach (var x in new[] { -18.4f, -16.3f }) { var sink = Art.Body("Sink", root); sink.position = V(x, 0.95f, 8.35f); var w = Net<Sink>(sink); w.tap = sink; }
        }

        // ---------- the audience ----------

        static Audience guests;
        static void Guests()
        {
            var t = Art.Body("Audience", root); guests = Net<Audience>(t); guests.stage = Spot("Stage point", V(0, 2.6f, 43.5f), 0, t); string[] furs = { "fur brown", "fur gray", "fur black", "felt blue" };
            var bodies = furs.Select((f, i) => One(Part("Guest " + i, t, () =>
            {
                // Nobody is in it. It sinks into itself a little, and the gloves lie in the lap.
                Ball(f, V(0, 0.84f, -0.05f), V(0.5f, 0.66f, 0.38f), 12, 8); Ball("merry light", V(0, 0.8f, 0.05f), V(0.32f, 0.46f, 0.24f), 9, 6);
                foreach (var s in new[] { -1, 1 }) { Tube(f, new[] { V(s * 0.13f, 0.55f, 0.02f), V(s * 0.15f, 0.55f, 0.4f), V(s * 0.15f, 0.12f, 0.46f) }, 0.095f, 7, 0.06f); Ball("bone", V(s * 0.15f, 0.06f, 0.52f), V(0.16f, 0.12f, 0.28f), 8, 5); Tube(f, new[] { V(s * 0.2f, 1.04f, -0.05f), V(s * 0.33f, 0.76f, 0.06f), V(s * 0.12f, 0.66f, 0.27f) }, 0.07f, 7, 0.06f); Ball("bone", V(s * 0.1f, 0.66f, 0.3f), V(0.14f, 0.1f, 0.16f), 8, 5); }
            }))).ToArray();
            var faces = Enumerable.Range(0, 8).Select(k => One(Part("Guest head " + k, t, () => Outside.Rest(k, V(0, -0.05f, 0), Quaternion.identity, 0.5f, 10)))).ToArray(); var seats = Furnish.Seats().ToArray(); guests.guests = new GameObject[seats.Length]; guests.heads = new Transform[seats.Length];
            for (int i = 0; i < seats.Length; i++) { var g = Art.Body("Guest", t); g.position = seats[i]; Copy(bodies[(i * 7 + i / 6) % 4], g, Vector3.zero, Quaternion.identity); var h = Art.Body("Head", g); h.localPosition = V(0, 1.12f, -0.04f); Copy(faces[(i * 5 + i / 12) % 8], h, Vector3.zero, Quaternion.identity); guests.guests[i] = g.gameObject; guests.heads[i] = h; } foreach (var p in bodies.Concat(faces)) p.gameObject.SetActive(false);
        }
        static void Pins()
        {
            Guests(); var t = Art.Body("Order left behind", root); var o = Net<PinOrder>(t); o.title = "Left behind"; o.reason = "Some of the guests wear a red pin. They were not made here. They were hired here."; o.tip = "The theater is north of the foyer. The figures in the aisles only move when nobody looks."; string[] pose = { "stand", "reach", "twist", "bow", "cover", "step", "grab" }; o.audience = guests;
            var at = new[] { (-10.1f, 13.4f, 120f), (-9.2f, 15.8f, 60f), (-4.9f, 16.6f, 200f), (-2.0f, 13.1f, 240f), (0.1f, 18.9f, 230f), (-6.3f, 21.6f, 180f), (-10.6f, 18.9f, 110f), (10.7f, -13.2f, 280f), (3.1f, 14.7f, 100f) }; var pin = Part("Pin", t, () => { Tube("hazard red", new[] { V(0, 0, 0.015f), V(0, 0, 0.03f) }, 0.026f, 12, 0); Tube("chrome", new[] { V(0, 0, -0.03f), V(0, 0, 0.02f) }, 0.004f, 6, 0); Beam("cloth red", V(0, -0.075f, 0.012f), V(0.05f, 0.13f, 0.004f), Quaternion.Euler(0, 0, 6), 0); });
            o.dummies = at.Select((q, i) => { var d = Art.Body("Figure " + i, root); d.SetPositionAndRotation(V(q.Item1, 0, q.Item2), Yaw(q.Item3)); var y = Net<Dummy>(d); y.poses = pose.Select(p => { var m = Prop("Mannequin_" + p, d, Vector3.zero); m.gameObject.SetActive(p == "stand"); return m.gameObject; }).ToArray(); var c = d.gameObject.AddComponent<CapsuleCollider>(); c.center = Vector3.up * 0.9f; c.height = 1.8f; c.radius = 0.22f; d.gameObject.layer = 2; return y; }).ToArray();
            o.spots = new Transform[6]; o.pins = new GameObject[6]; for (int i = 0; i < 6; i++) { o.spots[i] = Spot("Pin spot " + i, V(i, 0.9f, 30), 0, t); var g = Copy(pin, o.spots[i], V(0, 0, 0.02f), Quaternion.identity); g.localScale = Vector3.one * 1.7f; Dot("Pin light", g, V(0, 0.05f, 0.2f), new Color(1f, 0.25f, 0.2f), 0.25f, 0.7f); g.gameObject.SetActive(false); o.pins[i] = g.gameObject; Work(o, i, V(i, 0.9f, 30), 2.2f).spot = o.spots[i]; } pin.gameObject.SetActive(false);
            // The two seats at the ends of every half row. You can reach those from the aisles.
            o.good = Enumerable.Range(0, guests.guests.Length).Where(i => i % 6 is 0 or 1 or 4 or 5).ToArray(); o.aisles = new[] { V(0, 0, 33.2f), V(-7.75f, 0, 34.4f), V(7.75f, 0, 36.8f), V(0, 0, 36.6f), V(7.75f, 0, 32.4f), V(-7.75f, 0, 37.8f), V(0.3f, 0, 30.4f) }.Select((p, i) => Spot("Aisle " + i, p, 180 + i * 23 % 50 - 25, t)).ToArray(); o.marks = new Transform[0];
        }

        // ---------- the films ----------

        static void Safe()
        {
            var t = Art.Body("Order safe", root); var o = Net<SafeOrder>(t); o.title = "Bloopers"; o.reason = "Three reels that were never shown. The quiet one says something on them, again and again. It is a number."; o.tip = "The projection booth is above the foyer. The safe is in his office, above the break room."; var at = V(-21.3f, 4f, -7.6f); Prop("safe", t, at, 90); Solid("Safe", at + Vector3.up * 0.55f, V(1.0f, 1.1f, 0.8f)); float front = -20.83f; o.safe = Spot("Safe front", V(front, 4.75f, -7.6f), 90, t);
            var dial = Part("Dial", t, () => { Tube("iron", new[] { Vector3.zero, V(0, 0, 0.035f) }, 0.055f, 20, 0); Tube("chrome", new[] { V(0, 0, 0.03f), V(0, 0, 0.06f) }, 0.03f, 16, 0); Beam("hazard red", V(0, 0.042f, 0.037f), V(0.008f, 0.02f, 0.004f), null, 0); }); o.dials = new Transform[3]; o.numbers = new Lettering[3];
            Part("Safe plate", o.safe, () => { Beam("panel", V(0, 0.02f, 0), V(0.52f, 0.3f, 0.02f)); foreach (var i in new[] { -1, 0, 1 }) Beam("paper", V(i * 0.16f, 0.11f, 0.012f), V(0.09f, 0.075f, 0.004f), null, 0); }); for (int i = 0; i < 3; i++) { o.dials[i] = Copy(dial, o.safe, V(0.16f - i * 0.16f, -0.02f, 0.012f), Quaternion.identity); o.numbers[i] = Write(o.safe, V(0.16f - i * 0.16f, 0.11f, 0.017f), 0, 0.075f, "0"); Work(o, i, o.safe.TransformPoint(0.16f - i * 0.16f, 0f, 0.05f), 1.8f); } dial.gameObject.SetActive(false);
            var handle = Part("Safe handle", o.safe, () => { for (int i = 0; i < 4; i++) Beam("brass", V(0, 0, 0.05f), V(0.2f, 0.018f, 0.018f), Quaternion.Euler(0, 0, i * 45)); Tube("iron", new[] { V(0, 0, -0.03f), V(0, 0, 0.06f) }, 0.025f, 12, 0); }); handle.localPosition = V(0, -0.28f, 0); o.lid = handle; Work(o, 5, o.safe.TransformPoint(0, -0.28f, 0.05f), 1.8f);
            // The projector in the booth, its reel and its light.
            o.deck = Spot("Projector", V(0, 5.12f, 27.6f), 0, t); Work(o, 10, V(0, 5.12f, 27.5f), 2.3f); var wheel = Part("Film reel", t, () => { foreach (var z in new[] { -0.016f, 0.016f }) { Ring("steel", V(0, 0, z), 0.165f, 0.008f, Quaternion.identity, 26); for (int i = 0; i < 3; i++) Beam("steel", V(0, 0, z), V(0.32f, 0.034f, 0.004f), Quaternion.Euler(0, 0, i * 60), 0); } Tube("black", new[] { V(0, 0, -0.014f), V(0, 0, 0.014f) }, 0.135f, 24, 0); });
            var spin = Copy(wheel, t, V(0.13f, 5.36f, 27.75f), Yaw(90)); var arm = Art.Body("Reel axis", t); arm.SetPositionAndRotation(spin.position, Yaw(90)); spin.SetParent(arm, true); o.reel = spin.gameObject; o.reel.SetActive(false); o.deckLight = Dot("Projector lamp", t, V(0, 5.3f, 28.1f), new Color(1f, 0.8f, 0.5f), 1.2f, 2.4f);
            o.tapes = Enumerable.Range(1, 3).Select(i => Thing("Reel " + i, ItemKind.Tape, i, "reel " + i, false, b => { var r = Copy(wheel, b, V(0, 0.018f, 0), Quaternion.Euler(90, 0, 0)); var w = Write(b, V(0, 0.037f, 0), 0, 0.12f, i.ToString(), "white"); w.transform.localRotation = Quaternion.Euler(-90, 0, 0); }, V(0.34f, 0.08f, 0.34f), V(0.18f, -0.24f, 0.5f), V(-50, 180, 0))).ToArray(); wheel.gameObject.SetActive(false);
            // The screen rolls down behind the short curtain at the front of the stage.
            var s0 = Art.Body("Screen", t); s0.position = V(0, 5.8f, 41.62f); o.screen = s0; string path = Root + "/Materials/Film.mat"; var film = AssetDatabase.LoadAssetAtPath<Material>(path); if (film == null) { film = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(film, path); } film.EnableKeyword("_EMISSION"); film.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; film.SetFloat("_Smoothness", 0.05f); film.SetColor("_EmissionColor", Color.white); EditorUtility.SetDirty(film);
            Part("Screen cloth", s0, () => { Beam("bone", V(0, -1.85f, 0.02f), V(4.5f, 3.7f, 0.012f)); Tube("wood", new[] { V(-2.35f, -3.7f, 0.01f), V(2.35f, -3.7f, 0.01f) }, 0.035f, 9, 0); }); var quad = GameObject.CreatePrimitive(PrimitiveType.Quad); UnityEngine.Object.DestroyImmediate(quad.GetComponent<Collider>()); quad.name = "Film"; quad.transform.SetParent(s0, false); quad.transform.localPosition = V(0, -2.05f, 0.005f); quad.transform.localScale = V(4.1f, 3.08f, 1); var qr = quad.GetComponent<MeshRenderer>(); qr.sharedMaterial = film; qr.renderingLayerMask = Moving; qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; o.picture = qr; o.card = Write(s0, V(0, -2.05f, -0.01f), 180, 0.8f, "", "white"); s0.gameObject.SetActive(false);
            o.beam = Ray("Film beam", t, V(0, 5.25f, 29.1f), V(0, 3.75f, 41.6f), new Color(1f, 0.86f, 0.66f), 60, 21, 17, false); o.talk = Spot("Film voice", V(0, 3.4f, 41.2f), 180, t); o.frames = Enumerable.Range(0, 6).Select(i => AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Film/Frame_" + i + ".png")).ToArray(); if (o.frames.Any(f => f == null)) Debug.LogError("[MonsterSuit] a picture of the film is missing");
            // On the third reel you see the booth from behind. And yourself.
            var cam = new GameObject("Film camera").AddComponent<Camera>(); cam.transform.SetParent(t); cam.transform.position = V(-4.3f, 6.5f, 23.7f); cam.transform.LookAt(V(0.4f, 5f, 28.2f)); cam.fieldOfView = 62; cam.nearClipPlane = 0.1f; cam.farClipPlane = 20; cam.depth = -20; cam.enabled = false; var cd = cam.gameObject.AddComponent<UniversalAdditionalCameraData>(); cd.renderPostProcessing = false; cd.renderShadows = false; o.eye = cam;
            o.places = Places("Reel places", (-18.1f, 4.92f, -5.5f), (-21.2f, 0.74f, -2.9f), (6.4f, 0.92f, -17.3f), (-13.2f, 4f, 15.4f), (9.7f, 0.95f, 19.9f), (21.4f, 0.76f, 33.6f), (17.02f, 0.86f, 18.0f), (-8.1f, 0.98f, -7.1f), (-10.4f, 0.46f, 23.5f), (3.6f, 0.46f, 23.5f), (-2.8f, 1f, 42.6f), (4.2f, 0.92f, -12.4f)); o.marks = new[] { o.safe };
        }

        // ---------- heads to wear ----------

        static void Masks()
        {
            var b = Art.Body("Blinking head", root); var head = Outside.Topmost(out var turn, out float big); b.SetPositionAndRotation(head, turn); var bl = b.gameObject.AddComponent<Wink>(); bl.lids = new[] { -1, 1 }.Select(e => { var l = Part("Lid " + e, b, () => Ball("merry", V(0, -0.095f, 0) * big, V(0.196f, 0.2f, 0.19f) * big, 18, 12)); l.localPosition = V(e * 0.19f, 0.232f, 0.388f) * big; return l; }).ToArray();
            var t = Art.Body("Wardrobe", root); var w = Net<Wardrobe>(t); w.masks = Enumerable.Range(0, 8).Select(k => Thing("Giant head " + k, ItemKind.Mask, k, Wardrobe.Names[k], true, b => { var p = One(Part("Giant head " + k, b, () => Outside.Rest(k, Vector3.zero, Quaternion.identity, 0.62f, 18))); }, V(0.6f, 0.62f, 0.6f), V(0, -0.6f, 0.7f), V(0, 180, 0))).ToArray();
            w.inside = Places("Head inside", (17.0f, 0.86f, 21.5f), (21.4f, 0.76f, 34.1f), (3.17f, 0.48f, 35.15f), (10.6f, 0f, 12.4f), (-9.9f, 0.46f, 23.5f), (-3f, 0.9f, -19.9f), (4.3f, 0.79f, 2.55f), (-17.8f, 0f, 14.4f), (18.4f, 0f, 46f)); w.hill = Places("Head on the hill", (-26.9f, 1f, 28.2f), (-27.4f, 1f, 34.2f), (-29.8f, 1f, 22.8f), (-34.4f, 1f, 21.6f), (-39.4f, 1f, 21.8f), (-28.8f, 1f, 38.2f), (-32.6f, 1f, 39.4f), (-24.6f, 1f, 31.2f), (-26.4f, 1f, 24.2f), (-36.4f, 1f, 17.4f));
        }
        static void Rehearsal()
        {
            var t = Art.Body("Order rehearsal", root); var o = Net<RehearsalOrder>(t); o.title = "Dress rehearsal"; o.reason = "Nobody has practised since 1961. The audience noticed."; o.tip = "The board on the balcony shows the pose. Your walking keys are the poses."; var at = V(-4.2f, 1.004f, 44.2f); o.mark = Spot("Rehearsal mark", at, 180, t);
            var star = Part("Stage mark", t, () => { for (int i = 0; i < 5; i++) Beam("yellow", Quaternion.Euler(0, i * 36, 0) * V(0, 0, 0), V(0.075f, 0.004f, 1.1f), Yaw(i * 36), 0); var ring = new List<Vector3>(); for (int i = 0; i <= 36; i++) { float a = i * Mathf.PI * 2 / 36; ring.Add(V(Mathf.Cos(a) * 0.62f, 0, Mathf.Sin(a) * 0.62f)); } Tube("yellow", ring, 0.012f, 5, 0, 0); }); star.position = at; o.marks_ = new[] { star.gameObject }; Work(o, 0, at + Vector3.up * 1.0f, 2.3f);
            var lamp = Art.Body("Follow light", t); lamp.position = V(1.7f, 4f, 28.35f); Part("Follow light stand", lamp, () => { for (int i = 0; i < 3; i++) Tube("iron", new[] { V(0, 0.75f, 0), Yaw(i * 120) * V(0, 0.01f, 0.32f) }, 0.016f, 6, 0); Tube("iron", new[] { V(0, 0.7f, 0), V(0, 1.12f, 0) }, 0.02f, 8, 0); Lathe("black", V(0, 1.25f, -0.24f), Vector3.forward, Line2(0, 0, 0, 0.12f, 0.1f, 0.15f, 0.42f, 0.16f, 0.46f, 0.19f, 0.52f, 0.19f), 18); Tube("wood", new[] { V(-0.12f, 1.16f, -0.26f), V(0.12f, 1.16f, -0.26f) }, 0.016f, 7, 0); }); o.desk = Spot("Follow light grip", V(1.7f, 5.2f, 28.1f), 0, t); Work(o, 1, V(1.7f, 5.2f, 28.1f), 2.2f);
            o.spot = Ray("Spotlight", t, V(1.15f, 5.3f, 29.15f), at + Vector3.up, new Color(1f, 0.93f, 0.78f), 420, 11, 24, true); o.spot.enabled = false;
            var board = Art.Body("Cue board", t); board.position = V(-4.2f, 3.52f, 32.112f); Part("Cue board body", board, () => { Beam("black", V(0, 0, -0.02f), V(4.4f, 0.62f, 0.04f)); foreach (var s in new[] { -1, 1 }) { Beam("brass", V(0, s * 0.33f, -0.01f), V(4.5f, 0.05f, 0.07f)); Beam("brass", V(s * 2.22f, 0, -0.01f), V(0.05f, 0.7f, 0.07f)); } }); o.cue = new[] { Write(board, V(0, 0, 0.012f), 0, 0.34f, "", "white"), Write(t, V(0, 6.62f, 28.86f), 180, 0.16f, "", "white") }; o.marks = new[] { o.mark };
        }
        static void Sender()
        {
            var t = Art.Body("Order sender", root); var o = Net<SenderOrder>(t); o.title = "Return to sender"; o.reason = "A customer is not happy with a head. The house never throws a head away. It throws them on the hill."; o.tip = "Read the letter on your order. The heads department has a door to the yard with the hill at the other end of the building."; var at = Top(17.6f, 0.9f, 17.6f); o.counter = Spot("Returns counter", at, 0, t);
            Part("Returns", t, () => { Beam("paper", at + V(-0.55f, 0.004f, -0.2f), V(0.3f, 0.004f, 0.4f), Yaw(12), 0); Lathe("brass", at + V(0.62f, 0, -0.34f), Vector3.up, Line2(0, 0.06f, 0.01f, 0.06f, 0.03f, 0.05f, 0.045f, 0.02f, 0.06f, 0.012f, 0.066f, 0), 16); var ring = new List<Vector3>(); for (int i = 0; i <= 24; i++) { float a = i * Mathf.PI * 2 / 24; ring.Add(at + V(Mathf.Cos(a) * 0.3f, 0.006f, Mathf.Sin(a) * 0.3f)); } Tube("hazard red", ring, 0.012f, 5, 0, 0); }); Work(o, 0, at + V(0, 0.15f, 0), 2.3f); o.marks = new[] { o.counter };
        }

        // ---------- the cake ----------

        static void Floats()
        {
            var t = Art.Body("Order float", root); var o = Net<FloatOrder>(t); o.title = "The last float"; o.reason = "The parade of 1961 never left the yard. One of the floats still works, if somebody asks it nicely."; o.tip = "The float graveyard is east of the heads department. The cake is the big one with the candle."; var g = Top(34.6f, 2f, 33.8f); t.SetPositionAndRotation(V(38, g.y, 33), Yaw(284)); Vector3 On(float x, float y, float r) => V(x, y, Mathf.Sqrt(r * r - x * x));
            o.slot = Art.Body("Battery box", t); o.slot.localPosition = On(-1.2f, 1.12f, 1.86f); o.slot.localRotation = Quaternion.LookRotation(V(-1.2f, 0, 1.42f)); Part("Battery box body", o.slot, () => { Beam("panel", V(0, 0.02f, -0.06f), V(0.62f, 0.56f, 0.12f)); Beam("wood", V(0, -0.24f, 0.12f), V(0.62f, 0.03f, 0.28f)); foreach (var s in new[] { -0.12f, 0.12f }) Tube(s > 0 ? "hazard red" : "black", new[] { V(s, 0.22f, 0.01f), V(s, 0.1f, 0.1f), V(s * 0.8f, 0.02f, 0.14f) }, 0.012f, 6, 0.05f); }); Write(o.slot, V(0, 0.2f, 0.006f), 0, 0.07f, "12 V", "white");
            var cell = Part("Battery", t, () => { Beam("black", V(0, 0.13f, 0), V(0.42f, 0.26f, 0.2f)); Beam("hazard red", V(0, 0.268f, 0), V(0.42f, 0.016f, 0.2f), null, 0); foreach (var s in new[] { -0.13f, 0.13f }) Tube("chrome", new[] { V(s, 0.27f, 0), V(s, 0.32f, 0) }, 0.02f, 10, 0); Tube("rope", new[] { V(-0.2f, 0.26f, 0), V(-0.1f, 0.42f, 0), V(0.1f, 0.42f, 0), V(0.2f, 0.26f, 0) }, 0.012f, 6, 0.08f); });
            o.inSlot = Copy(cell, o.slot, V(0, -0.22f, 0.12f), Quaternion.identity).gameObject; o.inSlot.SetActive(false); o.battery = Thing("Battery of the cake", ItemKind.Battery, 0, "the battery", true, b => Copy(cell, b, Vector3.zero, Quaternion.identity), V(0.46f, 0.42f, 0.26f), V(0, -0.46f, 0.62f), Vector3.zero, 0.9f); cell.gameObject.SetActive(false);
            var colors = new[] { new Color(0.9f, 0.08f, 0.06f), new Color(0.95f, 0.6f, 0.08f), new Color(0.12f, 0.35f, 0.95f), new Color(0.12f, 0.75f, 0.2f) }; string[] names = { "red", "gold", "blue", "green" }, looks = { "dye red", "dye yellow", "dye blue", "dye green" }; o.on = colors.Select((c, i) => Glass("Cake lamp " + names[i], c, 3.4f)).ToArray(); o.off = Glass("Cake lamp off", new Color(0.24f, 0.23f, 0.2f), 0); o.lamps = new Renderer[4]; o.glow = new Light[4]; o.buttons = new Transform[4];
            Part("Cake panel", t, () => { for (int i = 0; i < 4; i++) { float x = -0.42f + i * 0.42f; var n = Quaternion.LookRotation(V(x, 0, 1.75f)); Beam("wood", On(x, 1.42f, 1.79f), V(0.36f, 0.4f, 0.06f), n); Tube(looks[i], new[] { On(x, 1.72f, 1.8f), On(x, 1.9f, 1.8f) }, 0.05f, 9, 0); } });
            for (int i = 0; i < 4; i++)
            {
                float x = -0.42f + i * 0.42f; var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere); UnityEngine.Object.DestroyImmediate(bulb.GetComponent<Collider>()); bulb.name = "Lamp " + names[i]; bulb.transform.SetParent(t, false); bulb.transform.localPosition = On(-0.96f + i * 0.64f, 2.156f, 1.44f); bulb.transform.localScale = Vector3.one * 0.3f; var br = bulb.GetComponent<MeshRenderer>(); br.sharedMaterial = o.off; br.renderingLayerMask = Moving; o.lamps[i] = br; o.glow[i] = Dot("Glow", bulb.transform, Vector3.forward * 0.6f, colors[i], 7, 5); o.glow[i].enabled = false;
                var hold = Art.Body("Button place", t); hold.localPosition = On(x, 1.42f, 1.82f); hold.localRotation = Quaternion.LookRotation(V(x, 0, 1.75f)); var press = Part("Button " + names[i], hold, () => Lathe(looks[i], Vector3.zero, Vector3.forward, Line2(0, 0.1f, 0.05f, 0.1f, 0.075f, 0.075f, 0.085f, 0), 18, 0)); o.buttons[i] = press; Work(o, 1 + i, hold.position + hold.forward * 0.1f, 2.4f, -0.1f);
            }
            Work(o, 0, o.slot.position + o.slot.forward * 0.15f, 2.4f); o.organ = Art.Body("Organ", t); o.organ.localPosition = V(0, 2.4f, 0); o.places = Places("Battery places", (-13.4f, 0f, -11.6f), (22.8f, 0f, -4.4f), (24.8f, 0f, 1.2f), (17.9f, 0f, 37.4f), (-21f, 0f, 22.6f), (4.9f, 0f, -19.6f), (-4.6f, 0f, 9.9f)); o.marks = new[] { o.slot };
        }

        // ---------- the laundry ----------

        static void Spin()
        {
            var t = Art.Body("Order spin", root); var o = Net<SpinOrder>(t); o.title = "Spin cycle"; o.reason = "Somebody washed a coat with a key in it. The key fits a crate that nobody was allowed to open."; o.tip = "The laundry is north of the washroom. The floor there is slippery when you run."; o.drums = new Transform[3]; o.doors = new Transform[3]; string[] cloth = { "cloth red", "cloth blue", "felt yellow", "cloth white", "felt pink" };
            for (int i = 0; i < 3; i++)
            {
                float x = -20.4f + i * 2.5f; int k = i; var d = Part("Drum inside " + i, t, () => { Lathe("steel", Vector3.zero, Vector3.back, Line2(0, 0.64f, 0.012f, 0.3f, 0.016f, 0), 26, 0); for (int j = 0; j < 3; j++) Beam("steel", Quaternion.Euler(0, 0, j * 120) * V(0, 0.42f, -0.04f), V(0.07f, 0.34f, 0.07f), Quaternion.Euler(0, 0, j * 120)); for (int j = 0; j < 6; j++) Ball(cloth[(j + k) % 5], Quaternion.Euler(0, 0, j * 61 + 20) * V(0, 0.18f + j % 3 * 0.12f, -0.03f), V(0.34f, 0.24f, 0.15f), 10, 6, null, Quaternion.Euler(0, 0, j * 47)); }); d.position = V(x, 1.15f, 25.45f); o.drums[i] = d;
                var h = Art.Body("Drum door " + i, t); h.position = V(x - 0.72f, 1.15f, 25.33f); if (i == 0) { drumDoor = Part("Drum door", h, () => { Ring("steel", V(0.72f, 0, 0), 0.63f, 0.05f, Quaternion.identity, 30); Lathe("glass", V(0.72f, 0, 0), Vector3.back, Line2(0, 0.6f, 0.05f, 0.4f, 0.07f, 0), 24, 0); Tube("black", new[] { V(1.36f, 0.12f, -0.07f), V(1.36f, -0.12f, -0.07f) }, 0.025f, 8, 0); Tube("iron", new[] { V(0, 0.16f, 0), V(0, -0.16f, 0) }, 0.025f, 8, 0); }); } else Copy(drumDoor, h, Vector3.zero, Quaternion.identity); o.doors[i] = h;
                Part("Brake " + i, t, () => { Beam("yellow", V(x + 0.94f, 1.0f, 25.44f), V(0.1f, 0.5f, 0.1f)); Tube("iron", new[] { V(x + 0.94f, 0.94f, 25.4f), V(x + 0.94f, 1.2f, 25.16f) }, 0.018f, 7, 0); Ball("hazard red", V(x + 0.94f, 1.22f, 25.14f), V(0.08f, 0.08f, 0.08f), 10, 7); }); Work(o, i, V(x + 0.94f, 1.2f, 25.16f), 1.9f); Work(o, 10 + i, V(x + 0.3f, 1.1f, 25.24f), 1.9f, 0.15f); Work(o, 20 + i, V(x, 1.15f, 25.3f), 1.9f);
            }
            o.key = Thing("Key of the crate", ItemKind.Key, 0, "the key", false, b => Part("Crate key", b, () => { Ring("brass", V(-0.09f, 0.012f, 0), 0.035f, 0.007f, Quaternion.Euler(90, 0, 0), 16); Tube("brass", new[] { V(-0.05f, 0.012f, 0), V(0.09f, 0.012f, 0) }, 0.008f, 7, 0); foreach (var x in new[] { 0.055f, 0.08f }) Beam("brass", V(x, 0.012f, 0.02f), V(0.012f, 0.008f, 0.032f), null, 0); Beam("paper", V(-0.17f, 0.008f, 0.02f), V(0.1f, 0.004f, 0.06f), Yaw(20), 0); }), V(0.3f, 0.08f, 0.16f), V(0.2f, -0.24f, 0.5f), Vector3.zero);
            // The crate, with a lid that opens and a chain that does not.
            var c = Art.Body("Crate of cards", t); c.SetPositionAndRotation(V(-14.2f, 0, -17.4f), Yaw(100)); Part("Crate body", c, () => { foreach (var s in new[] { -1, 1 }) { Beam("wood", V(0, 0.4f, s * 0.37f), V(1.24f, 0.8f, 0.05f)); Beam("wood", V(s * 0.6f, 0.4f, 0), V(0.05f, 0.8f, 0.7f)); foreach (var u in new[] { -0.55f, 0.55f }) Beam("board", V(u, 0.4f, s * 0.405f), V(0.09f, 0.82f, 0.03f)); } Beam("wood", V(0, 0.05f, 0), V(1.2f, 0.05f, 0.72f)); });
            o.crate = Spot("Crate lock", c.TransformPoint(0, 0.66f, 0.46f), 0, t); o.lid = Art.Body("Crate lid", c); o.lid.localPosition = V(0, 0.81f, -0.38f); Part("Crate lid board", o.lid, () => { Beam("wood", V(0, 0.025f, 0.38f), V(1.28f, 0.05f, 0.82f)); foreach (var u in new[] { -0.45f, 0.45f }) Beam("board", V(u, 0.06f, 0.38f), V(0.09f, 0.025f, 0.8f)); });
            o.chain = Part("Crate chain", c, () => { var p = new[] { V(-0.2f, 0.9f, -0.42f), V(-0.2f, 0.9f, 0.42f), V(-0.2f, 0.5f, 0.44f) }; Tube("iron", p, 0.018f, 6, 0.04f); Tube("iron", new[] { V(0.2f, 0.9f, -0.42f), V(0.2f, 0.9f, 0.42f), V(0.2f, 0.5f, 0.44f) }, 0.018f, 6, 0.04f); Tube("iron", new[] { V(-0.2f, 0.62f, 0.44f), V(0.2f, 0.62f, 0.44f) }, 0.018f, 6, 0); Beam("brass", V(0, 0.56f, 0.46f), V(0.13f, 0.12f, 0.05f)); }).gameObject;
            o.inside = Part("Time cards", c, () => { for (int i = 0; i < 31; i++) Beam("paper", V(-0.44f + i % 8 * 0.125f, 0.3f + i / 8 * 0.07f, -0.16f + i * 0.37f % 0.34f), V(0.1f, 0.003f, 0.2f), Quaternion.Euler(8, i * 37 % 60 - 30, 4), 0); }).gameObject; o.inside.SetActive(false); Work(o, 30, o.crate.position, 2.2f); o.marks = new[] { o.crate };
            // Foam on the floor in front of the drums.
            var f = Art.Body("Foam floor", root); f.position = V(-17.9f, 0, 22.9f); f.gameObject.AddComponent<Foam>().size = new Vector2(7.4f, 4.4f); One(Part("Foam floor bubbles", f, () => { var r = new System.Random(8); float R(float a, float b) => Mathf.Lerp(a, b, (float)r.NextDouble()); for (int i = 0; i < 46; i++) { float s = R(0.14f, 0.5f); Ball("felt white", V(R(-3.45f, 3.45f), 0, R(-2.1f, 2.1f)), V(s * R(1, 2.2f), s * 0.24f, s * R(1, 1.7f)), 9, 6, u => u.y < -0.05f, Yaw(R(0, 180)), false, 0); } }));
        }
        static Transform drumDoor;

        // ---------- the cloakroom ----------

        static void Lost()
        {
            var t = Art.Body("Order lost", root); var o = Net<LostOrder>(t); o.title = "Lost property"; o.reason = "The guests of the last show want their coats. The guests of the last show are still here."; o.tip = "The tickets hang over the counter in the foyer. The coats hang in the cloakroom next door."; string[] cloth = { "felt red", "felt blue", "felt green", "felt yellow" };
            o.coats = Enumerable.Range(0, 8).Select(i => Thing("Coat " + i, ItemKind.Coat, i, "the coat " + LostOrder.Names[i], false, b =>
            {
                var p = Part("Coat " + i, b, () => { Furnish.Coat(cloth[i / 2], V(0, 1.14f, 0), 0, 1.0f); foreach (var s in new[] { -1, 1 }) Beam("paper", V(0.02f, 0.74f, s * 0.085f), V(0.17f, 0.17f, 0.006f), null, 0); }); foreach (var s in new[] { -1, 1 }) Write(p, V(0.02f, 0.74f, s * 0.09f), s > 0 ? 0 : 180, 0.14f, i % 2 == 0 ? "3" : "8");
            }, V(0.56f, 1.1f, 0.3f), V(0.2f, -0.24f, 0.5f), Vector3.zero)).ToArray();
            var hooks = Art.Body("Coat hooks", t); o.hooks = new[] { 3.7f, 10.2f }.SelectMany(x => Enumerable.Range(0, 4).Select(k => (x, k))).Select((q, i) => Spot("Coat hook " + i, V(q.x - 0.99f + q.k * 0.66f, 0.66f, 21.9f), 180 + i * 53 % 16 - 8, hooks)).ToArray();
            o.counter = Spot("Ticket counter", V(0.35f, 1.12f, 26.25f), 180, t); Work(o, 0, V(0.35f, 1.2f, 26.2f), 2.3f); Part("Ticket line", t, () => { Tube("rope", new[] { V(-1.7f, 2.4f, 26.03f), V(0, 2.34f, 26.03f), V(1.7f, 2.4f, 26.03f) }, 0.006f, 5, 0.1f); foreach (var s in new[] { -1.72f, 1.72f }) Tube("brass", new[] { V(s, 1.101f, 26.05f), V(s, 2.74f, 26.05f) }, 0.018f, 8, 0); Beam("wood", V(0, 2.6f, 26.062f), V(3.44f, 0.26f, 0.02f)); for (int i = 0; i < 6; i++) { float x = -1.38f + i * 0.552f; Beam("paper", V(x, 2.22f, 26.03f), V(0.5f, 0.2f, 0.006f), null, 0); Beam("wood", V(x, 2.34f, 26.02f), V(0.025f, 0.07f, 0.02f), null, 0); } Lathe("brass", V(0.72f, 1.105f, 26.2f), Vector3.up, Line2(0, 0.06f, 0.01f, 0.06f, 0.03f, 0.05f, 0.045f, 0.02f, 0.06f, 0.012f, 0.066f, 0), 16); });
            o.tickets = Enumerable.Range(0, 6).Select(i => Write(t, V(-1.38f + i * 0.552f, 2.22f, 26.022f), 180, 0.105f, "")).ToArray(); Write(t, V(0, 2.6f, 26.05f), 180, 0.2f, "LOST PROPERTY", "white"); o.marks = new[] { o.counter };
        }

        // ---------- on the side ----------

        static void Sides()
        {
            // Gerald.
            var t = Art.Body("Quest Gerald", root); var q = Net<GeraldQuest>(t); q.title = "Gerald's hat"; q.marks = new Transform[0]; float ground = Top(-37.6f, 1f, 9.4f).y; var g = V(-38.6f, ground, 8.2f); q.head = Spot("Gerald's head", g + V(0, 1.95f, 0.12f), 62, t); var top = Part("Top hat", t, () => { Lathe("black", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.27f, 0.02f, 0.27f, 0.03f, 0.165f, 0.3f, 0.18f, 0.32f, 0.17f, 0.32f, 0), 24); Lathe("cloth red", V(0, 0.035f, 0), Vector3.up, Line2(0, 0.17f, 0.06f, 0.173f), 24, 0); });
            q.worn = Copy(top, t, g + V(0, 2.34f, 0.1f), Quaternion.Euler(6, 62, -8)).gameObject; q.worn.SetActive(false); q.hat = Thing("Gerald's hat", ItemKind.Hat, 0, "a top hat", false, b => Copy(top, b, Vector3.zero, Quaternion.identity), V(0.54f, 0.34f, 0.54f), V(0.2f, -0.24f, 0.5f), Vector3.zero); top.gameObject.SetActive(false);
            q.arm = Art.Body("Gerald's arm", t); q.arm.position = g + V(0, 1.86f, 0); q.arm.rotation = Quaternion.LookRotation(V(0, -1, 0.1f)); Part("Gerald's arm stick", q.arm, () => { Beam("board", V(0, 0, 0.42f), V(0.06f, 0.06f, 0.86f)); Tube("cloth blue", new[] { V(0, 0, 0.1f), V(0, 0, 0.7f) }, 0.08f, 9, 0); Ball("bone", V(0, 0, 0.9f), V(0.17f, 0.13f, 0.2f), 11, 8); Tube("bone", new[] { V(0, 0.01f, 0.95f), V(0, 0.01f, 1.17f) }, 0.027f, 8, 0); foreach (var s in new[] { -1, 1 }) Tube("bone", new[] { V(s * 0.05f, 0, 0.95f), V(s * 0.06f, -0.07f, 0.98f), V(s * 0.05f, -0.08f, 0.9f) }, 0.024f, 7, 0.02f); });
            Work(q, 0, g + V(0, 1.6f, 0.1f), 2.7f); var talk = Art.Body("Ask Gerald", root); talk.position = g + V(0, 1.6f, 0.1f); var k = Net<GeraldTalk>(talk); k.quest = q; k.spot = q.head; q.places = Places("Hat places", (21.35f, 0.76f, 31.95f), (21.3f, 0.76f, 33.9f), (17.2f, 0.4f, 48.3f), (18.5f, 0.5f, 48.2f), (15.9f, 0f, 30.6f));

            // Employee of the month. The same man for thirty years.
            var e = Art.Body("Quest portraits", root); var p = Net<PortraitQuest>(e); p.title = "Employee of the month"; p.marks = new Transform[0]; p.years = new[] { 1946, 1931, 1961, 1938, 1953 }; var wall = new[] { (V(-8.84f, 1.85f, 28.825f), 180f), (V(-13.3f, 1.8f, -1.175f), 180f), (V(12.175f, 1.85f, 32.6f), 90f), (V(-12.175f, 5.7f, -2.75f), 270f), (V(8.75f, 1.85f, 19.175f), 0f) }; p.pictures = new Transform[5];
            for (int i = 0; i < 5; i++) { var h = Art.Body("Portrait place " + i, e); h.SetPositionAndRotation(wall[i].Item1, Yaw(wall[i].Item2)); var f = Art.Body("Portrait " + p.years[i], h); p.pictures[i] = f; int n = i; Part("Portrait frame " + i, f, () => { foreach (var s in new[] { -1, 1 }) { Beam("wood", V(s * 0.27f, 0, 0), V(0.05f, 0.76f, 0.04f)); Beam("wood", V(0, s * 0.355f, 0), V(0.59f, 0.05f, 0.04f)); } Beam("paper", V(0, 0, -0.006f), V(0.5f, 0.68f, 0.012f)); Face(Mat("Portrait_" + p.years[n]), V(0, 0.05f, 0.002f), Vector3.right * 0.46f, Vector3.up * 0.54f, V(0, 0, 1), 0, true); }); Write(f, V(0, -0.27f, 0.004f), 0, 0.08f, p.years[i].ToString()); Work(p, i, h.position + h.forward * 0.12f, 2.2f); }
            var cup = Art.Body("Secret cupboard", e); cup.SetPositionAndRotation(V(14.4f, -3f, 46.6f), Yaw(180)); p.cabinet = Spot("Cupboard point", V(14.4f, -2.2f, 46.4f), 180, e); Part("Cupboard body", cup, () => { foreach (var s in new[] { -1, 1 }) Beam("wood", V(s * 0.46f, 0.7f, 0), V(0.05f, 1.4f, 0.46f)); foreach (var y in new[] { 0.03f, 0.72f, 1.4f }) Beam("wood", V(0, y, 0), V(0.96f, 0.05f, 0.46f)); Beam("wood", V(0, 0.7f, -0.22f), V(0.92f, 1.4f, 0.03f)); }); p.door = Art.Body("Cupboard door", cup); p.door.localPosition = V(-0.47f, 0, 0.245f); Part("Cupboard door board", p.door, () => { Beam("wood", V(0.47f, 0.71f, 0), V(0.93f, 1.36f, 0.035f)); foreach (var y in new[] { 0.3f, 1.12f }) Beam("board", V(0.47f, y, 0.02f), V(0.86f, 0.08f, 0.015f)); Ball("brass", V(0.86f, 0.72f, 0.04f), V(0.05f, 0.05f, 0.05f), 9, 6); });
            var inside = Art.Body("Secret", cup); p.secret = inside.gameObject; Prop("SuitRabbit_Head", inside, V(0, 0.77f, 0), 0, 0.62f); Part("Secret papers", inside, () => { Beam("paper", V(-0.1f, 0.06f, 0.04f), V(0.3f, 0.008f, 0.22f), Yaw(14), 0); Beam("felt pink", V(0.2f, 0.1f, 0), V(0.26f, 0.08f, 0.2f)); }); Dot("Secret light", inside, V(0, 0.6f, 0.4f), Styles.Lamp, 0.8f, 1.6f); p.secret.SetActive(false);

            // Golden buttons.
            var b = Art.Body("Quest buttons", root); var y0 = Net<ButtonQuest>(b); y0.title = "Golden buttons"; y0.marks = new Transform[0]; y0.spots = Places("Button places", (-20.6f, 0.9f, 8.5f), (-21.2f, 0.74f, -3.4f), (8.2f, 0.92f, -12.2f), (25.5f, 0f, 10.3f), (1.2f, 0f, -18.7f), (-17.6f, 4.92f, -5.2f), (-3.1f, 4.76f, 24f), (6.6f, -2f, 48.2f), (21.4f, 0.76f, 35.9f), (-24f, 1f, 23.4f), (33.2f, 2f, 44.6f), (16.6f, -2.2f, 43.9f)); var gold = Part("Golden button", b, () => { Lathe("brass", Vector3.zero, Vector3.forward, Line2(-0.012f, 0, -0.012f, 0.055f, 0, 0.07f, 0.012f, 0.07f, 0.014f, 0.052f, 0.008f, 0.045f, 0.008f, 0), 22, 0); foreach (var u in new[] { -1, 1 }) foreach (var w in new[] { -1, 1 }) Tube("black", new[] { V(u * 0.016f, w * 0.016f, 0.004f), V(u * 0.016f, w * 0.016f, 0.0095f) }, 0.007f, 7, 0); });
            y0.buttons = y0.spots.Select((s, i) => { var c = Copy(gold, s, V(0, 0.09f, 0), Quaternion.identity); Dot("Shine", c, V(0, 0.1f, 0.12f), new Color(1f, 0.78f, 0.3f), 0.3f, 0.9f); c.gameObject.SetActive(false); Work(y0, i, s.position + V(0, 0.09f, 0), 2f); return c.gameObject; }).ToArray(); gold.gameObject.SetActive(false);
        }

        // ---------- number 13 ----------

        static Understudy Thirteen(SewOrder order)
        {
            var w = Art.Body("Understudy", root); w.position = V(1, 0, -44); w.gameObject.layer = 2; var u = Net<Understudy>(w); w.gameObject.AddComponent<NetworkTransform>(); var a = w.gameObject.AddComponent<NavMeshAgent>(); a.radius = 0.3f; a.height = 1.9f; a.acceleration = 9; a.angularSpeed = 260; a.stoppingDistance = 0.1f; a.enabled = false; a.avoidancePriority = 60; u.order = order; u.puppet = Person("SuitGoat", w);
            var chest = u.puppet.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Spine); var n = Write(chest, Vector3.zero, 0, 0.26f, "13", "red").transform; n.SetPositionAndRotation(w.TransformPoint(0, 1.22f, 0.235f), w.rotation); u.mark = Spot("Mark 13", V(4.6f, 1.004f, 44.0f), 180, order.transform); Part("Mark of 13", u.mark, () => { foreach (var s in new[] { -45, 45 }) Beam("yellow", Vector3.zero, V(0.08f, 0.004f, 0.8f), Yaw(s), 0); }); var m = Write(u.mark, V(0, 0.006f, 0.62f), 0, 0.3f, "13", "white").transform; m.localRotation = Quaternion.Euler(-90, 0, 0); return u;
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Tells the game which pieces belong to which room and through which openings one room is seen from another.</summary>
    public static partial class Works
    {
        public static void Sights(List<(MeshRenderer draw, int room)> pieces)
        {
            var s = Art.level.gameObject.AddComponent<Sight>(); var there = pieces.Where(p => p.draw != null).ToList(); s.pieces = there.Select(p => (Renderer)p.draw).ToArray(); s.faces = there.Select(p => Faces(p.draw)).ToArray();
            var doors = Object.FindObjectsByType<Door>(FindObjectsInactive.Include); int Room(Vector3 p) { var r = Map.At(p); return r == null || r.open ? 0 : r.index; } var list = new List<Sight.Portal>();
            void Add(int a, int b, Vector3 at, Vector3 right, Vector3 up, int kind, Door d = null) { if (a == b) return; list.Add(new Sight.Portal { a = a, b = b, at = at, right = right, up = up, kind = kind, door = d }); }
            foreach (var g in Shell.gaps)
            {
                if (g.kind == "mouth") continue; var c = g.Center; var out_ = g.alongX ? Vector3.forward : Vector3.right; var right = g.alongX ? Vector3.right : Vector3.forward; var knee = c + Vector3.up * 0.3f; Door d = doors.Where(q => (q.transform.position - c).magnitude < 1.4f).OrderBy(q => (q.transform.position - c).magnitude).FirstOrDefault(); bool leaf = g.kind == "door" || g.kind == "staff"; if (leaf && d == null) Debug.LogWarning("[MonsterSuit] no door in the opening at " + c);
                Add(Room(knee - out_ * 0.5f), Room(knee + out_ * 0.5f), c + Vector3.up * g.h / 2, right * (g.w / 2 + 0.05f), Vector3.up * (g.h / 2 + 0.05f), leaf ? 1 : g.kind == "shutter" ? 2 : 0, d);
            }
            int I(string name) => Map.Get(name).index; Add(I("Hall"), I("Throat"), new Vector3(0, 0, 5f), Vector3.right * 0.95f, Vector3.forward * 1.2f, 0); Add(I("Machines"), I("Throat"), new Vector3(0, -2f, 38), Vector3.right * 0.95f, Vector3.up * 0.95f, 0);
            Add(I("Stage"), I("Machines"), new Vector3(0, 0.6f, 46), Vector3.right * 1.25f, Vector3.forward * 1.25f, 3); Add(I("Backstage"), I("Cellar"), new Vector3(13, 0, 35.2f), Vector3.right * 0.9f, Vector3.forward * 2.65f, 0);
            s.portals = list.ToArray(); s.shutter = Object.FindAnyObjectByType<ExitOrder>(FindObjectsInactive.Include); s.lift = Object.FindAnyObjectByType<Lift>(FindObjectsInactive.Include); Debug.Log("[MonsterSuit] sight: " + s.pieces.Length + " pieces, " + s.faces.Count(f => f == 0) + " always drawn, " + s.faces.Count(f => (f & (f - 1)) != 0) + " seen from several rooms, " + list.Count + " openings");
        }
        /// <summary>The rooms the front sides of a piece look into, one bit each. From anywhere else nobody can see it.</summary>
        static uint Faces(MeshRenderer draw)
        {
            var m = draw.GetComponent<MeshFilter>().sharedMesh; var v = m.vertices; var t = m.triangles; uint mask = 0; void At(Vector3 p) { var r = Map.At(p); if (r != null) mask |= r.open ? 1u : 1u << r.index; }
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]], n = Vector3.Cross(b - a, c - a), mid = (a + b + c) / 3; if (n.sqrMagnitude < 1e-14f) continue; n = n.normalized * 0.06f; At(mid + n); float L = Mathf.Max((b - a).sqrMagnitude, Mathf.Max((c - a).sqrMagnitude, (c - b).sqrMagnitude)); if (L < 0.04f) continue;
                foreach (var p in new[] { a, b, c, (a + b) / 2, (b + c) / 2, (a + c) / 2 }) At(Vector3.Lerp(p, mid, 0.06f) + n);
            }
            return mask;
        }
    }
}
using System.IO;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The crew's car and the way in: seats, lights, doors, the suits in the back, the job on its clip and the staff door.</summary>
    public static partial class Works
    {
        static Door staff;

        static Transform Place(string name, Transform parent, Vector3 at, float yaw = 0) { var t = Art.Body(name, parent); t.localPosition = at; t.localRotation = Yaw(yaw); return t; }

        static void Car()
        {
            var t = Art.Body("Van", root); t.gameObject.AddComponent<NetworkObject>(); var nt = t.gameObject.AddComponent<NetworkTransform>(); nt.AuthorityMode = NetworkTransform.AuthorityModes.Owner; nt.SyncScaleX = nt.SyncScaleY = nt.SyncScaleZ = false; var van = t.gameObject.AddComponent<Van>(); van.shell = Art.Body("Shell", t);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Art/Props/Van.fbx"), t.gameObject.scene); PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); model.transform.SetParent(t, false);
            foreach (var r in model.GetComponentsInChildren<MeshRenderer>(true)) { r.sharedMaterials = r.sharedMaterials.Select(m => m == null ? null : Mat(m.name)).ToArray(); r.renderingLayerMask = Moving; r.shadowCastingMode = ShadowCastingMode.On; r.lightProbeUsage = LightProbeUsage.BlendProbes; }
            Mat("VanGlass").SetShaderPassEnabled("ShadowCaster", false); Transform Get(string n) => model.GetComponentsInChildren<Transform>(true).First(q => q.name == n);
            var body = Get("Body"); body.SetParent(van.shell, true); van.body = body.GetComponent<MeshRenderer>(); var slots = van.body.sharedMaterials; van.headSlot = System.Array.FindIndex(slots, m => m.name == "VanHead"); van.tailSlot = System.Array.FindIndex(slots, m => m.name == "VanTail");
            van.doors = new[] { "Door front L", "Door front R", "Door rear L", "Door rear R" }.Select(n => { var d = Get(n); d.SetParent(van.shell, true); return d; }).ToArray();
            // The steering wheel turns around its own column, which leans toward the driver.
            Vector3 axis = new Vector3(0, 0.523f, -0.852f), rim = new Vector3(0, 0.852f, 0.523f); van.column = Art.Body("Column", van.shell); van.column.localPosition = new Vector3(-0.527f, 1.374f, 1.664f); van.column.localRotation = Quaternion.LookRotation(rim, axis); van.wheel = Art.Body("Steering", van.column); var w = Get("Wheel steer"); w.SetParent(van.wheel, true);
            var road = Get("Wheel road"); van.wheels = new Transform[4]; for (int i = 0; i < 4; i++) { bool left = i % 2 == 0; var hub = Place("Wheel " + i, t, new Vector3(left ? -0.745f : 0.745f, 0.398f, i < 2 ? 1.127f : -1.240f)); var m = UnityEngine.Object.Instantiate(road.gameObject, hub).transform; m.localPosition = Vector3.zero; m.localRotation = Yaw(left ? 180 : 0) * road.localRotation; van.wheels[i] = hub; } UnityEngine.Object.DestroyImmediate(model);
            van.seats = new[] { Place("Seat driver", van.shell, new Vector3(-0.52f, 0.99f, 1.18f)), Place("Seat front", van.shell, new Vector3(0.52f, 0.99f, 1.18f)), Place("Seat back left", van.shell, new Vector3(-0.56f, 1.01f, -0.72f)), Place("Seat back right", van.shell, new Vector3(-0.02f, 1.01f, -0.72f)) };
            van.exits = new[] { Place("Out 0", t, new Vector3(-1.7f, 0.05f, 1.5f)), Place("Out 1", t, new Vector3(1.7f, 0.05f, 1.5f)), Place("Out 2", t, new Vector3(-1.0f, 0.05f, -4.0f), 14), Place("Out 3", t, new Vector3(1.0f, 0.05f, -4.0f), -14) };
            Light Shine(string name, Transform on, Vector3 at, LightType type, Color c, float power, float range, float angle) { var l = Place(name, on, at).gameObject.AddComponent<Light>(); l.type = type; l.color = c; l.intensity = power; l.range = range; l.spotAngle = angle; l.innerSpotAngle = angle * 0.72f; l.shadows = LightShadows.None; var d = l.gameObject.AddComponent<UniversalAdditionalLightData>(); d.renderingLayers = uint.MaxValue; return l; }
            var head = Shine("Headlights", van.shell, new Vector3(0, 0.98f, 2.56f), LightType.Spot, new Color(1f, 0.9f, 0.72f), 1, 78, 104); van.head = head; Headlights(head); var hd = head.GetComponent<UniversalAdditionalLightData>(); var hs = new SerializedObject(hd); hs.FindProperty("m_AdditionalLightsShadowResolutionTier").intValue = 2; hs.ApplyModifiedPropertiesWithoutUndo();
#if VOLUMETRIC_FOG
            hd.affectsVolumetricFog = true; hd.volumetricMultiplier = 0.06f;
#endif
            van.cabin = Shine("Cabin lamp", van.shell, new Vector3(-0.1f, 1.9f, 0.55f), LightType.Point, new Color(1f, 0.78f, 0.5f), 0.55f, 3.4f, 180); var dash = Shine("Dials", van.shell, new Vector3(-0.45f, 1.42f, 1.72f), LightType.Point, new Color(1f, 0.75f, 0.42f), 0.05f, 1.1f, 180);
            var c1 = t.gameObject.AddComponent<BoxCollider>(); c1.center = new Vector3(0, 1.22f, 0.05f); c1.size = new Vector3(1.96f, 1.94f, 4.62f); var ob = t.gameObject.AddComponent<UnityEngine.AI.NavMeshObstacle>(); ob.shape = UnityEngine.AI.NavMeshObstacleShape.Box; ob.center = c1.center; ob.size = new Vector3(2.0f, 2f, 4.7f); ob.carving = true; ob.carveOnlyStationary = true;
            var start = Road.At(Arrival.From, 2.5f, out var turn); t.SetPositionAndRotation(start, turn); Way(t, van);
        }

        static void Way(Transform car, Van van)
        {
            var t = Art.Body("Arrival", root); var a = Net<Arrival>(t); a.title = "Hollow & Sons"; a.reason = "One night. Finish their work orders and bring everybody back."; a.tip = "The suits are in the back of the car. The staff door is on the left side of the building."; a.van = van; a.door = staff; a.entry = new Vector3(-21, 0, -21); a.contract = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Signs/Contract_color.png"); a.marks = new[] { staff.transform };
            a.inside = new[] { Spot("Inside 0", new Vector3(-21f, 0.05f, -18.4f), 0, t), Spot("Inside 1", new Vector3(-20.7f, 0.05f, -17.2f), 0, t), Spot("Inside 2", new Vector3(-21.2f, 0.05f, -16f), 0, t), Spot("Inside 3", new Vector3(-20.8f, 0.05f, -14.8f), 0, t) };
            // On the road the heads of the suits sit on the bench and stare at whoever sits in the back. In the yard they wait behind the rear doors.
            string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat", "SuitGrin" }; a.gear = kinds.Select((k, i) => { var g = Art.Body("Suit in the car " + i, van.shell); var h = Prop(k + "_Head", g, Vector3.zero); foreach (var r in h.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; return g; }).ToArray();
            a.back = Enumerable.Range(0, 4).Select(i => Place("Back " + i, van.shell, new Vector3(i % 2 == 0 ? -0.5f : 0.5f, 1.04f, i < 2 ? -1.84f : -1.38f), 180 + (i % 2 == 0 ? -14 : 14))).ToArray();
            // The job hangs on the inside of the right rear door. When the door stands open you see it.
            var door = van.doors[3]; var clip = Art.Body("Job sheet", door); clip.localPosition = new Vector3(-0.33f, -0.02f, 0.105f); clip.localRotation = Quaternion.identity; Part("Job board", clip, () => { Beam("wood", new Vector3(0, 0, 0), new Vector3(0.25f, 0.34f, 0.008f)); Beam("chrome", new Vector3(0, 0.155f, 0.008f), new Vector3(0.09f, 0.025f, 0.014f)); Face(Mat("Contract"), new Vector3(0, -0.012f, 0.0052f), Vector3.left * 0.215f, Vector3.up * 0.293f, Vector3.up, 0, true); }); a.clip = clip;
            var gearAt = Work(a, 0, Vector3.zero, 2.5f); gearAt.spot = Place("Gear spot", car, new Vector3(0, 1.15f, -2.4f)); var paperAt = Work(a, 1, Vector3.zero, 2.3f, -0.2f); paperAt.spot = Place("Job spot", clip, new Vector3(0, 0, 0.03f));
            var o = (ExitOrder)director.last; o.van = van; Work(o, 1, Vector3.zero, 2.2f).spot = Place("Wheel door", car, new Vector3(-1.08f, 1.3f, 1.35f)); Work(o, 2, Vector3.zero, 2.2f).spot = Place("Front door", car, new Vector3(1.08f, 1.3f, 1.35f)); Work(o, 3, Vector3.zero, 2.4f).spot = Place("Rear doors", car, new Vector3(0, 1.3f, -2.42f));
            var s = Person("Hush", t); s.gameObject.name = "Somebody beside the road"; var at = Road.At(Arrival.FigureAt, 4.9f, out var turn); s.transform.SetPositionAndRotation(at, turn * Yaw(205)); s.gameObject.SetActive(false); a.stranger = s;
        }

        /// <summary>Also used by the picture tool, so the light can be tuned without building the map again.</summary>
        public static void Headlights(Light l) { l.intensity = 1400; l.range = 85; l.spotAngle = 104; l.innerSpotAngle = 48; l.transform.localRotation = Quaternion.Euler(1.2f, 0, 0); l.shadows = LightShadows.Soft; l.cookie = Cookie(); }

        /// <summary>What two old headlights throw onto a road: bright and wide just below the horizon, weaker right in front of the car, almost nothing above.</summary>
        static Texture2D Cookie()
        {
            string path = Root + "/Art/Decals/Headlight_low.png"; if (!File.Exists(path))
            {
                const int n = 256; var t = new Texture2D(n, n, TextureFormat.RGBA32, false); var p = new Color[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2 - 1, v = (y + 0.5f) / n * 2 - 1, side = Mathf.Lerp(0.16f, 1f, Mathf.Exp(-Mathf.Pow(Mathf.Abs(u) / 0.55f, 2.2f))), low = v < 0 ? Mathf.Lerp(0.8f, 0.22f, Mathf.Pow(Mathf.Clamp01(-v / 0.7f), 0.6f)) : Mathf.Lerp(0.24f, 0.8f, Mathf.Exp(-v * v / 0.012f)) * Mathf.Exp(-v * 0.9f);
                    float spots = 0; foreach (float c in new[] { -0.09f, 0.09f }) spots += Mathf.Exp(-((u - c) * (u - c) / 0.05f + (v + 0.01f) * (v + 0.01f) / 0.008f)); float streak = 0.94f + 0.06f * Mathf.Sin(u * 37f + Mathf.Sin(v * 9f)), edge = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.8f, 0.99f, Mathf.Sqrt(u * u + v * v))), a = Mathf.Clamp01((side * low + spots * 0.22f) * streak) * edge; p[y * n + x] = new Color(a, a, a, a);
                }
                t.SetPixels(p); File.WriteAllBytes(path, t.EncodeToPNG()); AssetDatabase.ImportAsset(path); var im = (TextureImporter)AssetImporter.GetAtPath(path); im.textureType = TextureImporterType.Default; im.sRGBTexture = false; im.wrapMode = TextureWrapMode.Clamp; im.mipmapEnabled = false; im.textureCompression = TextureImporterCompression.CompressedHQ; im.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The short ways through the building that move people: the slide in Merry's mouth and the lift in the stage floor.</summary>
    public static partial class Works
    {
        static void Ways()
        {
            var t = Art.Body("Slide", root); t.position = new Vector3(0, 1.1f, 3.1f); var slide = Net<Slide>(t); slide.title = "The slide"; slide.marks = new Transform[0]; Work(slide, 0, new Vector3(0, 1.15f, 3.05f), 2.3f);
            var l = Art.Body("Stage lift", root); l.position = new Vector3(0, 0, 46); var lift = Net<Lift>(l); lift.title = "The stage lift"; lift.marks = new Transform[0];
            lift.deck = Art.Body("Deck", l); lift.deck.localPosition = Vector3.up; Part("Deck plate", lift.deck, () =>
            {
                Beam("floor wood", new Vector3(0, -0.04f, 0), new Vector3(2.34f, 0.08f, 2.34f)); foreach (var s in new[] { -1f, 1f }) { Beam("yellow", new Vector3(s * 1.1f, 0.002f, 0), new Vector3(0.1f, 0.006f, 2.3f), null, 0); Beam("yellow", new Vector3(0, 0.002f, s * 1.1f), new Vector3(2.1f, 0.006f, 0.1f), null, 0); Beam("girder", new Vector3(s * 0.8f, -0.12f, 0), new Vector3(0.1f, 0.09f, 2.2f)); }
            });
            var c = lift.deck.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, -0.08f, 0); c.size = new Vector3(2.38f, 0.16f, 2.38f); var body = lift.deck.gameObject.AddComponent<Rigidbody>(); body.isKinematic = true;
            lift.post = Part("Lift post", l, () => { Tube("steel", new[] { Vector3.zero, Vector3.up }, 0.11f, 16, 0); Tube("iron", new[] { Vector3.zero, Vector3.up * 0.5f }, 0.17f, 16, 0); }); lift.post.localPosition = new Vector3(0, -3f, 0); lift.post.localScale = new Vector3(1, 3.84f, 1);
            lift.hole = l.gameObject.AddComponent<NavMeshObstacle>(); lift.hole.center = Vector3.up; lift.hole.size = new Vector3(2.4f, 0.6f, 2.4f); lift.hole.carving = true; lift.hole.enabled = false;
            // One box at the edge of the stage hole, one below, both with a red knob.
            var box = Part("Lift button", l, () => { Beam("iron", new Vector3(0, 0.55f, 0), new Vector3(0.06f, 1.1f, 0.06f)); Beam("iron", new Vector3(0, 0.012f, 0), new Vector3(0.24f, 0.024f, 0.24f)); Beam("yellow", new Vector3(0, 1.12f, 0), new Vector3(0.18f, 0.24f, 0.13f)); Tube("hazard red", new[] { new Vector3(0, 1.14f, 0.06f), new Vector3(0, 1.14f, 0.1f) }, 0.035f, 14, 0); });
            Copy(box, l, new Vector3(1.62f, 1f, 1.55f), Yaw(215)); Copy(box, l, new Vector3(1.75f, -3f, -1.6f), Yaw(150)); box.gameObject.SetActive(false); foreach (var (x, y, z) in new[] { (1.62f, 1f, 1.55f), (1.75f, -3f, -1.6f) }) Solid2(l, new Vector3(x, y + 0.6f, z), new Vector3(0.18f, 1.2f, 0.18f));
            Work(lift, 0, new Vector3(1.56f, 2.14f, 47.47f)); Work(lift, 1, new Vector3(1.8f, -1.86f, 44.32f)); var on = Work(lift, 2, Vector3.zero, 1.6f, 0.6f); on.transform.SetParent(lift.deck, false); on.transform.localPosition = new Vector3(0, 0.12f, 0);
        }
        /// <summary>Something to bump into that belongs to a working thing.</summary>
        static BoxCollider Solid2(Transform parent, Vector3 at, Vector3 size) { var t = Art.Body("Block", parent); t.localPosition = at; var c = t.gameObject.AddComponent<BoxCollider>(); c.size = size; return c; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>Everything that moves or works: doors, hiding places, items, machines, the rail and everyone who walks around.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Works
    {
        static Transform root; static GameDirector director; static Lettering letterStyle;
        static Quaternion Yaw(float y) => Quaternion.Euler(0, y, 0);

        // ---------- helpers ----------

        /// <summary>Goes in front of every part that is drawn for a new map, so that nothing of the maps before it is ever written over.</summary>
        static string pack = "";
        /// <summary>Draws something once and keeps it as its own object, lit by every lamp like all moving things.</summary>
        static Transform Part(string name, Transform parent, Action draw)
        {
            int before = parent.childCount; draw(); Save("Parts/" + pack + name, parent, false); var t = parent.GetChild(before); t.name = name;
            foreach (var r in t.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Moving; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } return t;
        }
        static Transform Copy(Transform part, Transform parent, Vector3 at, Quaternion turn) { var g = UnityEngine.Object.Instantiate(part.gameObject, parent).transform; g.name = part.name; g.localPosition = at; g.localRotation = turn; g.gameObject.SetActive(true); return g; }
        static Transform Spot(string name, Vector3 at, float yaw, Transform parent = null) { var t = Body(name, parent != null ? parent : root); t.SetPositionAndRotation(at, Yaw(yaw)); return t; }
        static Transform Prop(string name, Transform parent, Vector3 at, float yaw = 0, float scale = 1, At anchor = At.Floor) { var t = Model(name, parent, at, yaw, scale, true, anchor); foreach (var r in t.GetComponentsInChildren<Renderer>()) { r.renderingLayerMask = Moving; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } return t; }
        static T Net<T>(Transform t) where T : NetworkBehaviour { if (t.GetComponent<NetworkObject>() == null) t.gameObject.AddComponent<NetworkObject>(); return t.gameObject.AddComponent<T>(); }

        /// <summary>The top of whatever is below a point, so nothing floats and nothing sinks in.</summary>
        static Vector3 Top(float x, float y, float z) { return Physics.Raycast(new Vector3(x, y + 0.55f, z), Vector3.down, out var hit, 3f, 1) ? hit.point : new Vector3(x, y, z); }
        static Transform[] Places(string name, params (float x, float y, float z)[] at) { var p = Body(name, root); return at.Select((q, i) => { var t = Body(name + " " + i, p); t.position = Top(q.x, q.y, q.z) + Vector3.up * 0.01f; t.rotation = Yaw(i * 67); return t; }).ToArray(); }

        public static Lettering Write(Transform parent, Vector3 at, float yaw, float size, string text = "", string look = "ink")
        {
            var t = Body("Text", parent); t.localPosition = at; t.localRotation = Yaw(yaw); t.gameObject.AddComponent<MeshFilter>(); var r = t.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = Ink(look); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.renderingLayerMask = uint.MaxValue; var l = t.gameObject.AddComponent<Lettering>(); l.size = size; l.Text = text; return l;
        }
        static Material Ink(string look)
        {
            string path = Root + "/Materials/Letters " + look + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Signs/Letters_color.png")); m.SetColor("_BaseColor", look == "ink" ? new Color(0.06f, 0.05f, 0.045f) : look == "white" ? new Color(0.75f, 0.73f, 0.66f) : new Color(0.5f, 0.06f, 0.04f)); m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", 0.45f); m.EnableKeyword("_ALPHATEST_ON"); m.renderQueue = 2450; m.SetFloat("_Smoothness", 0.1f);
            if (look == "white") { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission; m.SetColor("_EmissionColor", new Color(0.16f, 0.15f, 0.12f)); } EditorUtility.SetDirty(m); return m;
        }

        static Job Work(WorkOrder order, int id, Vector3 at, float reach = Interactable.Range, float bias = 0) { var t = Body("Job " + id, order.transform); t.position = at; var j = t.gameObject.AddComponent<Job>(); j.order = order; j.id = id; j.reach = reach; j.bias = bias; return j; }

        static void Ring(string look, Vector3 at, float r, float thick, Quaternion turn, int n = 20) { var p = new List<Vector3>(); for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n; p.Add(at + turn * new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0)); } Tube(look, p, thick, 7, 0); }

        // ---------- build ----------

        public static void Build()
        {
            Folder(Root + "/Prefabs/Parts"); Physics.SyncTransforms(); root = Art.Body("Works", null); Floor();
            var d = Art.Body("Night", root); director = Net<GameDirector>(d);
            Doors(); Hides(); RailSuits(); Straps(); Power(); Sew(); Drapes(); Dye(); Pins(); Safe(); Burn(); Masks(); Rehearsal(); Sender(); Floats(); Spin(); Lost(); Sides(); Belts(); PaintSheet(); Exit(); TimeClock(); Ways(); People(); Car(); Fun();
            director.starts = new[] { Spot("Start 0", new Vector3(-15.2f, 0.05f, -3.4f), 262), Spot("Start 1", new Vector3(-15.4f, 0.05f, -5.4f), 280), Spot("Start 2", new Vector3(-14.2f, 0.05f, -4.4f), 270), Spot("Start 3", new Vector3(-16.4f, 0.05f, -7.0f), 300) };
            director.hooks = Enumerable.Range(0, 4).Select(i => Spot("Hook " + i, new Vector3(8.7f + i * 0.8f, 0.5f, 17.35f), 180)).ToArray();
            director.stations = Stations(); var f = new GameObject("Spark").AddComponent<Light>(); f.transform.SetParent(root); f.type = LightType.Point; f.range = 9; f.color = new Color(0.7f, 0.85f, 1f); f.enabled = false; director.flash = f;
            director.others = new WorkOrder[] { root.GetComponentInChildren<SewOrder>(), root.GetComponentInChildren<DyeOrder>(), root.GetComponentInChildren<PinOrder>(), root.GetComponentInChildren<SafeOrder>(), root.GetComponentInChildren<BurnOrder>() };
        }

        /// <summary>The walkable floor, worked out before any door stands in the way.</summary>
        static void Floor()
        {
            // Nobody walks through the staff door except the players, so for everyone else it is a wall.
            var wall = Solid("Staff door", new Vector3(-21, 1.2f, -21), new Vector3(1.4f, 2.4f, 0.5f)); var deck = Solid("Deck", new Vector3(0, 0.85f, 46), new Vector3(2.4f, 0.3f, 2.4f)); Walkable("Walkable floor", new Bounds(new Vector3(1, 3, 12), new Vector3(114, 16, 104))); UnityEngine.Object.DestroyImmediate(wall.gameObject); UnityEngine.Object.DestroyImmediate(deck.gameObject);
        }
        /// <summary>Works out where people can walk inside this box, from everything solid in the scene, and keeps it under this name.</summary>
        static void Walkable(string file, Bounds box)
        {
            Physics.SyncTransforms();
            var list = new List<NavMeshBuildSource>(); NavMeshBuilder.CollectSources(box, 1, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), list); /* nobody walks through a handrail */ foreach (var rail in UnityEngine.Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include)) if (rail.name == "Rail" && rail.gameObject.layer == 2) list.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = rail.size, transform = rail.transform.localToWorldMatrix * Matrix4x4.Translate(rail.center), area = 1 }); var s = NavMesh.GetSettingsByID(0); s.agentRadius = 0.36f; s.agentHeight = 2.1f; s.agentClimb = 0.35f; s.agentSlope = 48; s.overrideVoxelSize = true; s.voxelSize = 0.08f;
            var data = NavMeshBuilder.BuildNavMeshData(s, list, box, Vector3.zero, Quaternion.identity); string path = Root + "/Prefabs/" + file + ".asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(data, path); Art.Body("Walkable floor", root).gameObject.AddComponent<WalkFloor>().data = data; NavMesh.RemoveAllNavMeshData(); NavMesh.AddNavMeshData(data); Debug.Log("[MonsterSuit] walkable floor from " + list.Count + " shapes");
        }

        static void Doors()
        {
            var all = Art.Body("Doors", root); var model = new Dictionary<string, Transform>();
            Transform Panel(float w, float h, string look)
            {
                string key = look + w + h; if (model.TryGetValue(key, out var m)) return m;
                // The hinge is the origin, the door reaches along x.
                var holder = Art.Body("Door parts", all); var t = Part("Door " + look + " " + Mathf.RoundToInt(w * 100), holder, () =>
                {
                    float x = w / 2; Beam(look, new Vector3(x, h / 2, 0), new Vector3(w - 0.02f, h - 0.02f, 0.045f)); foreach (var s in new[] { -1f, 1f }) { Beam("iron", new Vector3(x, 0.16f, s * 0.026f), new Vector3(w - 0.08f, 0.26f, 0.008f), null, 0); Beam("iron", new Vector3(x, h - 0.09f, s * 0.026f), new Vector3(w - 0.08f, 0.05f, 0.01f), null, 0); Beam("iron", new Vector3(x, 0.98f, s * 0.026f), new Vector3(w - 0.08f, 0.05f, 0.01f), null, 0); }
                    foreach (var s in new[] { -1f, 1f }) { Beam("black", new Vector3(x, h * 0.76f, s * 0.024f), new Vector3(w * 0.42f, 0.42f, 0.006f), null, 0); for (int i = -2; i <= 2; i++) Beam("iron", new Vector3(x + i * w * 0.08f, h * 0.76f, s * 0.028f), new Vector3(0.008f, 0.42f, 0.006f), null, 0); Tube("brass", new[] { new Vector3(w - 0.11f, 1.04f, s * 0.03f), new Vector3(w - 0.11f, 1.04f, s * 0.08f), new Vector3(w - 0.24f, 1.04f, s * 0.08f) }, 0.011f, 7, 0.01f); Beam("brass", new Vector3(w - 0.11f, 1.02f, s * 0.027f), new Vector3(0.05f, 0.18f, 0.006f), null, 0); }
                    foreach (var y in new[] { 0.35f, h - 0.35f }) Tube("iron", new[] { new Vector3(0, y - 0.06f, 0), new Vector3(0, y + 0.06f, 0) }, 0.018f, 8, 0);
                });
                holder.gameObject.SetActive(false); return model[key] = t;
            }
            int n = 0; foreach (var g in Shell.gaps)
            {
                bool back = g.kind == "staff"; if (g.kind != "door" && !back) continue; if (!back) n++; float w = g.w - 0.12f, h = g.h - 0.07f; string look = back ? "door green" : g.y > 1 ? "door wood" : n % 3 == 0 ? "door red" : "door green"; var t = Art.Body(back ? "Staff door" : "Door " + n, all); t.SetPositionAndRotation(g.Center, Yaw(g.Yaw)); var door = Net<Door>(t); door.hinge = Art.Body("Hinge", t); door.hinge.localPosition = new Vector3(-w / 2, 0.01f, 0); Copy(Panel(w, h, look), door.hinge, Vector3.zero, Quaternion.identity);
                var c = t.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, h / 2, 0); c.size = new Vector3(w, h, 0.09f); door.panel = c; if (back) staff = door;
            }
        }

        static void Hides()
        {
            var all = Art.Body("Hiding places", root);
            void Locker(float x, float z, float yaw, bool stands = true, float y = 0) { var t = Art.Body("Locker", all); t.SetPositionAndRotation(new Vector3(x, y, z), Yaw(yaw)); if (!stands) { Prop("locker", t, Vector3.zero); var c = t.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 1, 0); c.size = new Vector3(1.32f, 2, 0.46f); } var h = Net<Hide>(t); h.inside = Spot("Inside", t.TransformPoint(0.0f, 0.02f, 0.02f), yaw, t); h.outside = Spot("Outside", t.TransformPoint(0, 0.05f, 0.85f), yaw, t); }
            Locker(-21.12f, -0.58f, 0); Locker(-19.76f, -0.58f, 0); Locker(-18.4f, -0.58f, 0); Locker(-14.2f, 3.55f, 0); Locker(-15.6f, 3.55f, 0);
            Locker(1.6f, -13.2f, 270, false); Locker(25.55f, -13f, 270, false); Locker(22.4f, -2.6f, 0, false); Locker(2.5f, -13.3f, 90, false); Locker(-11.5f, 20.7f, 90, false); Locker(11.55f, -7.2f, 270, false); Locker(-19.6f, -10.4f, 90, false);
            void Hook(float x, float z, float yaw) { var t = Art.Body("Free hook", all); t.SetPositionAndRotation(new Vector3(x, 0, z), Yaw(yaw)); var h = Net<Hide>(t); h.hook = true; h.inside = Spot("Inside", new Vector3(x, 0.28f, z), yaw, t); h.outside = Spot("Outside", t.TransformPoint(0, 0.05f, 0.9f), yaw, t); }
            Locker(-12.39f, 15.4f, 270, false); Locker(25.61f, 26.6f, 270, false); Locker(11.61f, 24.6f, 270, false); Locker(12.39f, 30.5f, 90, false); Locker(-11.61f, 40f, 90, false); Locker(11.61f, 42.3f, 270, false, -3); Locker(-14.61f, 28.4f, 90, false, 4);
            Hook(3.94f, 8.3f, 180); Hook(-12.3f, -10.1f, 180); Hook(-12.62f, -4.3f, 270);
        }

        static void RailSuits()
        {
            var t = Art.Body("Rail suits", root); var rail = t.gameObject.AddComponent<Rail>(); string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" }; var hook = Part("Rail hook", t, () => { Tube("iron", new[] { new Vector3(0, 0.02f, 0), new Vector3(0, -0.36f, 0), new Vector3(0, -0.46f, 0.06f), new Vector3(0, -0.5f, 0.12f) }, 0.014f, 7, 0.05f); Beam("iron", new Vector3(0, 0.05f, 0), new Vector3(0.1f, 0.09f, 0.16f)); foreach (var s in new[] { -1f, 1f }) Tube("iron", new[] { new Vector3(s * 0.05f, 0.1f, 0), new Vector3(s * 0.075f, 0.1f, 0) }, 0.045f, 12, 0); });
            var list = new List<Transform>(); for (int i = 0; i < 27; i++) { var s = Art.Body("Suit " + (i + 1), t); Copy(hook, s, Vector3.zero, Quaternion.identity); var b = Prop(kinds[(i * 2 + i / 3) % 3] + "_Hung", s, new Vector3(0, -2.2f, 0.06f)); foreach (var r in b.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; list.Add(s); } hook.gameObject.SetActive(false); rail.suits = list.ToArray();
        }

        // ---------- items ----------

        static Item Thing(string name, ItemKind kind, int variant, string title, bool big, Action<Transform> shape, Vector3 size, Vector3 inHand, Vector3 turn, float handSize = 1f)
        {
            var t = Art.Body(name, root); var i = Net<Item>(t); i.kind = kind; i.variant = variant; i.title = title; i.big = big; i.inHand = inHand; i.inHandTurn = turn; i.inHandSize = handSize; i.body = Art.Body("Shape", t).gameObject; shape(i.body.transform);
            var c = t.gameObject.AddComponent<BoxCollider>(); c.center = Vector3.up * size.y / 2; c.size = size; c.isTrigger = true; var g = new GameObject("Glint").AddComponent<Light>(); g.transform.SetParent(t, false); g.transform.localPosition = Vector3.up * (size.y + 0.25f); g.type = LightType.Point; g.range = 1.1f; g.intensity = 0.35f; g.color = new Color(1f, 0.86f, 0.6f); g.shadows = LightShadows.None; i.glint = g; return i;
        }

        static void Sew()
        {
            var t = Art.Body("Order suit 13", root); var o = Net<SewOrder>(t); var at = new Vector3(3f, 0, 11.6f); t.position = at; o.title = "The understudy"; o.reason = "One suit was never finished. Its place on the stage has been empty since."; o.tip = "The fitting room is north of the sewing hall. The stage is north of the theater."; o.table = Spot("Table", at + Vector3.up * 0.95f, 0, t);
            string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" }, furs = { "fur brown", "fur gray", "fur black" }, claws = { "bone", "black", "claw red" }; var parts = new List<Item>(); var shown = new GameObject[9];
            var roll = furs.Select((f, i) => Part("Fur " + i, t, () => { var p = new List<Vector3>(); Tube(f, new[] { new Vector3(-0.24f, 0.085f, 0), new Vector3(0.24f, 0.085f, 0) }, 0.085f, 16, 0); Tube(f, new[] { new Vector3(-0.22f, 0.07f, 0.09f), new Vector3(0.21f, 0.07f, 0.09f) }, 0.055f, 12, 0); foreach (var x in new[] { -0.13f, 0.13f }) Ring("rope", new Vector3(x, 0.082f, 0.02f), 0.115f, 0.007f, Yaw(90)); Beam(f, new Vector3(0, 0.02f, 0.16f), new Vector3(0.4f, 0.03f, 0.12f)); })).ToArray();
            var paw = claws.Select((c, i) => Part("Claws " + i, t, () => { float len = i == 0 ? 1.35f : i == 1 ? 0.8f : 1.1f; Beam("leather", new Vector3(0, 0.03f, 0), new Vector3(0.26f, 0.05f, 0.12f)); for (int k = 0; k < 4; k++) { float x = -0.09f + k * 0.06f; var a = new Vector3(x, 0.05f, 0.05f); for (int s = 0; s < 5; s++) { float u = s / 5f, w = (s + 1) / 5f; Vector3 Q(float v) => a + new Vector3(0, 0.045f * Mathf.Sin(v * 2.4f), 0.19f * v) * len; Tube(c, new[] { Q(u), Q(w) }, Mathf.Lerp(0.014f, 0.003f, u), 8, 0); } } })).ToArray();
            for (int v = 0; v < 3; v++)
            {
                int k = v; parts.Add(Thing("Head " + v, ItemKind.Head, v, SewOrder.Heads[v], true, b => Prop(kinds[k] + "_Head", b, Vector3.zero), new Vector3(0.45f, 0.5f, 0.45f), new Vector3(0f, -0.62f, 0.72f), new Vector3(0, 180, 0))); parts.Add(Thing("Fur " + v, ItemKind.Hide, v, "the " + SewOrder.Furs[v], false, b => Copy(roll[k], b, Vector3.zero, Quaternion.identity), new Vector3(0.5f, 0.2f, 0.3f), new Vector3(0.2f, -0.3f, 0.6f), Vector3.zero)); parts.Add(Thing("Claws " + v, ItemKind.Claws, v, "the " + SewOrder.Claws[v], false, b => Copy(paw[k], b, Vector3.zero, Quaternion.identity), new Vector3(0.3f, 0.14f, 0.36f), new Vector3(0.2f, -0.3f, 0.6f), Vector3.zero));
                shown[v] = Prop(kinds[v] + "_Head", t, new Vector3(-0.02f, 0.02f, 0.46f), 100).gameObject; shown[3 + v] = Copy(roll[v], t, new Vector3(0.0f, 0.8f, 0.14f), Yaw(5)).gameObject; shown[6 + v] = Copy(paw[v], t, new Vector3(0.12f, 0.8f, -0.1f), Yaw(185)).gameObject;
            }
            foreach (var g in roll.Concat(paw)) g.gameObject.SetActive(false); foreach (var g in shown) { var p = g.transform.position; g.transform.position = Top(p.x, 0.79f, p.z); g.SetActive(false); } o.onTable = shown; o.parts = parts.ToArray();
            var wheel = Part("Machine wheel", t, () => { Ring("iron", Vector3.zero, 0.07f, 0.01f, Quaternion.identity, 16); Beam("iron", Vector3.zero, new Vector3(0.012f, 0.13f, 0.012f)); }); wheel.localPosition = new Vector3(0f, 0.97f, -0.34f); o.wheel = wheel;
            o.suit = Thirteen(o); Work(o, 0, at + new Vector3(0, 0.95f, 0)); o.marks = new[] { o.table };
            o.places = Places("Part places", (5.95f, 0.79f, 5f), (-4.7f, 0.79f, 2.6f), (6.3f, 0.79f, -3.7f), (-3.4f, 0.1f, 12.7f), (-10.3f, 0f, 13.0f), (-0.4f, 0.1f, 18.3f), (-18.9f, 0.46f, -13.8f), (1.1f, 0f, -18.6f), (8.0f, 0.92f, -12.5f), (11.2f, 0.9f, -19.02f), (-19.9f, 0f, 8.3f), (24.6f, 0f, 10.6f), (22.8f, 0f, -4.2f), (-13.6f, 4.76f, 0.95f), (-16.6f, 0f, -7.9f));
        }

        static void Dye()
        {
            var t = Art.Body("Order dye", root); var o = Net<DyeOrder>(t); o.title = "The curtain"; o.reason = "It has gone gray. A theater with a gray curtain is a warehouse."; o.tip = "The dye works are east of the sewing hall. Do not stand next to the tub when you are not sure."; string[] looks = { "dye red", "dye blue", "dye yellow", "dye green" }; var c = new Vector3(21.5f, 0, 5.5f); o.tub = Spot("Tub", c + Vector3.up * 0.95f, 0, t); o.wheels = new Transform[4]; o.marksNames = new Lettering[4];
            var wheel = Part("Valve wheel", t, () => { Ring("hazard red", Vector3.zero, 0.15f, 0.016f, Quaternion.identity); for (int i = 0; i < 3; i++) Beam("hazard red", Vector3.zero, new Vector3(0.29f, 0.022f, 0.014f), Quaternion.Euler(0, 0, i * 60), 0); Tube("iron", new[] { Vector3.zero, Vector3.back * 0.14f }, 0.02f, 8, 0); });
            Part("Dye pipes", t, () =>
            {
                Tube("vat", new[] { c, c + Vector3.up * 0.82f }, 0.78f, 26, 0); Lathe("rust", c, Vector3.up, Furnish.Ring2(0.8f, 0.86f, 0.77f, 0.82f), 26, 0); Beam("iron", c + new Vector3(0, 0.45f, 0.82f), new Vector3(0.12f, 0.5f, 0.1f));
                for (int i = 0; i < 4; i++)
                {
                    var v = Furnish.vats[i]; bool west = v.Item1 < 19; float wall = west ? 12.32f : 25.68f, s = west ? 1 : -1, z = v.Item2 + (v.Item2 < 5 ? 1.75f : -1.75f); var a = new Vector3(wall, 1.25f, z); float y = 2.5f + i * 0.13f;
                    // From the valve up, over the room, down into the tub. The colored rings tell you which is which.
                    Tube("pipe", new[] { a + Vector3.down * 0.7f, a, new Vector3(wall, y + 1.1f, z), new Vector3(c.x + (i - 1.5f) * 0.24f, y + 1.1f, z), new Vector3(c.x + (i - 1.5f) * 0.24f, y + 1.1f, c.z), new Vector3(c.x + (i - 1.5f) * 0.24f, 1.25f, c.z) }, 0.05f, 11, 0.16f); foreach (var h in new[] { 0.62f, 1.75f, 2.4f }) Tube(looks[i], new[] { new Vector3(wall, h, z), new Vector3(wall, h + 0.22f, z) }, 0.058f, 13, 0); foreach (var u in new[] { 0.25f, 0.5f, 0.75f }) { float x = Mathf.Lerp(wall, c.x, u); Tube(looks[i], new[] { new Vector3(x, y + 1.1f, z), new Vector3(x + 0.3f, y + 1.1f, z) }, 0.058f, 13, 0); } var e = new Vector3(c.x + (i - 1.5f) * 0.24f, 1.3f, c.z); Tube(looks[i], new[] { e, e + Vector3.up * 0.3f }, 0.058f, 13, 0);
                    Beam("iron", new Vector3(wall + s * 0.012f, 1.66f, z + 0.2f), new Vector3(0.024f, 0.03f, 0.42f), null, 0); Beam("paper", new Vector3(wall + s * 0.03f, 1.66f, z + 0.28f), new Vector3(0.012f, 0.14f, 0.34f), null, 0);
                }
            });
            for (int i = 0; i < 4; i++) { var v = Furnish.vats[i]; bool west = v.Item1 < 19; float wall = west ? 12.32f : 25.68f, z = v.Item2 + (v.Item2 < 5 ? 1.75f : -1.75f); var at = new Vector3(wall + (west ? 0.17f : -0.17f), 1.25f, z); var holder = Spot("Valve " + DyeOrder.Names[i], at, west ? 90 : 270, t); o.wheels[i] = Copy(wheel, holder, Vector3.zero, Quaternion.identity); o.marksNames[i] = Write(holder, new Vector3(west ? -0.28f : 0.28f, 0.41f, -0.125f), 0, 0.075f); Work(o, i, at); } wheel.gameObject.SetActive(false);
            var l = Art.Body("Liquid", t); l.position = c; var disc = Part("Tub liquid", l, () => Disc("water", Vector3.zero, 0.76f, 26, 0)); disc.localPosition = Vector3.zero; var r = disc.GetComponentInChildren<MeshRenderer>(); r.transform.SetParent(l, false); r.transform.localPosition = Vector3.zero; UnityEngine.Object.DestroyImmediate(disc.gameObject); o.liquid = r;
            foreach (var a in new[] { 0f, 45f }) Solid("Tub", c + Vector3.up * 0.43f, new Vector3(1.4f, 0.86f, 1.4f), Yaw(a)); o.steam = Puff("Steam", t, c + Vector3.up * 0.8f, new Color(0.8f, 0.84f, 0.86f, 0.22f), 9f, 24, 2.2f, 5f, false); o.burst = Puff("Burst", t, c + Vector3.up * 0.9f, Color.white, 0.3f, 420, 0.5f, 1.2f, false); var bm = o.burst.main; bm.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f); bm.gravityModifier = 1.3f; var bs = o.burst.shape; bs.angle = 55; bs.radius = 0.6f; Work(o, 5, c + new Vector3(0, 1f, -0.3f)); Work(o, 6, c + new Vector3(0, 0.55f, 0.95f)); o.marks = new[] { o.tub };
        }

        static ParticleSystem Puff(string name, Transform parent, Vector3 at, Color color, float seconds, float rate, float size, float life, bool loop)
        {
            var g = Art.Body(name, parent); g.position = at; g.rotation = Quaternion.Euler(-90, 0, 0); var p = g.gameObject.AddComponent<ParticleSystem>(); p.Stop(); var m = p.main; m.duration = seconds; m.loop = loop; m.playOnAwake = loop; m.startLifetime = life; m.startSpeed = loop ? 0.8f : 1.1f; m.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size * 1.3f); m.startColor = color; m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f); m.maxParticles = 240; var e = p.emission; e.rateOverTime = rate; var s = p.shape; s.shapeType = ParticleSystemShapeType.Cone; s.angle = 22; s.radius = loop ? 0.2f : 0.6f;
            var o = p.colorOverLifetime; o.enabled = true; var k = new Gradient(); k.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.18f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0, 1) }); o.color = k; var z = p.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 0.4f, 1, loop ? 0.3f : 1.6f)); var n = p.noise; n.enabled = true; n.strength = 0.25f; n.frequency = 0.5f; var q = p.GetComponent<ParticleSystemRenderer>(); q.sharedMaterial = Smoke(loop); q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; q.renderingLayerMask = uint.MaxValue; return p;
        }
        static Material Smoke(bool fire)
        {
            string path = Root + "/Materials/" + (fire ? "Flame" : "Steam") + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) { m = new Material(Shader.Find(fire ? "Universal Render Pipeline/Particles/Unlit" : "Universal Render Pipeline/Particles/Lit")); AssetDatabase.CreateAsset(m, path); } m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Decals/Puff_color.png")); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", fire ? 2 : 0); m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)(fire ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha)); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; if (fire) m.SetColor("_BaseColor", new Color(2.4f, 0.9f, 0.25f, 1f)); EditorUtility.SetDirty(m); return m;
        }

        static void Burn()
        {
            var t = Art.Body("Order burn", root); var o = Net<BurnOrder>(t); o.title = "Burn the pattern"; o.reason = "The first suit he ever drew. As long as it exists, he can make more."; o.tip = "Pattern room first, then the furnace in the boiler room. Heat it before you take the pattern."; var mouth = new Vector3(21.5f, 0.95f, -10.6f); o.furnace = Spot("Fire", mouth, 270, t); var pump = new Vector3(20.9f, 0, -12.6f); o.bellows = Part("Bellows", t, () => { foreach (var fz in new[] { -0.26f, 0.26f }) Beam("wood", new Vector3(0, 0.04f, fz), new Vector3(0.46f, 0.08f, 0.08f)); Beam("wood", new Vector3(0, 0.1f, 0), new Vector3(0.5f, 0.05f, 0.7f)); Beam("wood", new Vector3(0, 0.52f, 0), new Vector3(0.5f, 0.05f, 0.7f)); for (int i = 0; i < 5; i++) Beam("leather", new Vector3(0, 0.16f + i * 0.075f, 0), new Vector3(i % 2 == 0 ? 0.44f : 0.36f, 0.06f, i % 2 == 0 ? 0.62f : 0.54f)); Tube("iron", new[] { new Vector3(0, 0.5f, -0.3f), new Vector3(0, 0.95f, -0.5f) }, 0.018f, 8, 0); Tube("wood", new[] { new Vector3(-0.16f, 0.96f, -0.5f), new Vector3(0.16f, 0.96f, -0.5f) }, 0.022f, 8, 0); }); o.bellows.SetPositionAndRotation(pump, Yaw(60));
            Part("Bellows pipe", t, () => Tube("rust", new[] { pump + new Vector3(0.3f, 0.25f, 0.2f), pump + new Vector3(0.9f, 0.25f, 0.6f), pump + new Vector3(1.3f, 0.25f, 0.9f) }, 0.05f, 9, 0.1f)); Solid("Bellows", pump + Vector3.up * 0.4f, new Vector3(0.6f, 0.8f, 0.6f)); Work(o, 0, pump + Vector3.up * 0.85f); Work(o, 1, mouth); var l = new GameObject("Fire light").AddComponent<Light>(); l.transform.SetParent(o.furnace, false); l.transform.localPosition = new Vector3(0, 0.1f, 0.25f); l.type = LightType.Point; l.range = 7; l.intensity = 2.2f; l.color = new Color(1f, 0.42f, 0.12f); o.fire = l; o.flames = Puff("Flames", t, mouth + new Vector3(0.8f, -0.14f, 0), new Color(1f, 0.55f, 0.2f, 0.75f), 1f, 6, 0.26f, 0.9f, true);
            var roll = Part("Pattern sheet", t, () => { Beam("wood", new Vector3(0, 0.012f, 0), new Vector3(0.78f, 0.02f, 0.56f)); Face(Mat("Paper_Pattern"), new Vector3(0, 0.0235f, 0), Vector3.right * 0.74f, Vector3.forward * 0.52f, Vector3.up, 0, true); });
            o.pattern = Thing("The first pattern", ItemKind.Pattern, 0, "the first pattern", true, b => Copy(roll, b, Vector3.zero, Quaternion.identity), new Vector3(0.8f, 0.05f, 0.58f), new Vector3(0, -0.4f, 0.62f), new Vector3(-28, 0, 0), 0.8f); roll.gameObject.SetActive(false); o.places = Places("Pattern places", (6.0f, 0.92f, -16.6f), (7.8f, 0.92f, -12.4f), (11.3f, 0.9f, -19.46f)); o.marks = new[] { o.furnace };
        }

        static void Exit()
        {
            var t = Art.Body("Order escape", root); var o = Net<ExitOrder>(t); director.last = o; o.title = "Get out"; o.reason = "All orders are done. Nobody here has ever gone home."; o.tip = "The loading dock is south of the sewing hall."; var g = Art.Body("Gate place", t); g.position = new Vector3(-9, 0, -21); var gate = Part("Gate", g, () => { Beam("shutter", new Vector3(0, 1.7f, 0.02f), new Vector3(3.44f, 3.4f, 0.06f)); Beam("yellow", new Vector3(0, 0.07f, 0.03f), new Vector3(3.44f, 0.14f, 0.1f)); }); o.gate = gate; var c = g.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 1.7f, 0); c.size = new Vector3(3.5f, 3.4f, 0.2f); o.gateWall = c;
            var at = new Vector3(-6.4f, 1.3f, -20.8f); Part("Main line box", t, () => { Beam("panel", at, new Vector3(0.42f, 0.7f, 0.1f)); Beam("black", at + new Vector3(0, 0, 0.055f), new Vector3(0.16f, 0.42f, 0.02f)); Tube("cable", new[] { at + Vector3.up * 0.35f, at + Vector3.up * 2.6f, at + new Vector3(-2f, 2.7f, 0) }, 0.03f, 7, 0.1f); }); var lever = Part("Main line lever", t, () => { Beam("iron", new Vector3(0, 0, 0.16f), new Vector3(0.035f, 0.035f, 0.32f)); Tube("hazard red", new[] { new Vector3(-0.09f, 0, 0.33f), new Vector3(0.09f, 0, 0.33f) }, 0.026f, 10, 0); }); lever.position = at + new Vector3(0, 0, 0.06f); o.lever = lever; Work(o, 0, at + new Vector3(0, 0, 0.2f)); var w = new GameObject("Warning light").AddComponent<Light>(); w.transform.SetParent(t); w.transform.position = new Vector3(-9, 4.3f, -20.4f); w.type = LightType.Point; w.range = 14; w.intensity = 16; w.color = new Color(1f, 0.5f, 0.1f); w.enabled = false; o.warning = w; o.marks = new[] { o.lever };
        }

        static void TimeClock()
        {
            var t = Art.Body("Time clock", root); var at = new Vector3(-21.78f, 1.35f, -6.35f); t.SetPositionAndRotation(at, Yaw(90)); Part("Time clock body", t, () => { Beam("wood", Vector3.zero, new Vector3(0.44f, 0.72f, 0.2f)); Beam("panel", new Vector3(0, -0.02f, 0.105f), new Vector3(0.34f, 0.16f, 0.02f)); Beam("black", new Vector3(0, -0.05f, 0.118f), new Vector3(0.2f, 0.02f, 0.01f), null, 0); Tube("brass", new[] { new Vector3(0, 0.2f, 0.09f), new Vector3(0, 0.2f, 0.12f) }, 0.13f, 26, 0); Beam("brass", new Vector3(0.14f, -0.22f, 0.13f), new Vector3(0.05f, 0.03f, 0.1f)); }); Prop("wall_clock", t, new Vector3(0, 0.2f, 0.12f), 0, 0.72f, At.Back); var c = Net<TimeClock>(t); c.point = Spot("Slot", t.TransformPoint(0, 0, 0.15f), 90, t);
        }

        static Transform[] Stations()
        {
            var all = Art.Body("Stations", root); var list = new List<Transform>(); void S(float x, float z, float yaw, float y = 0) { var p = Map.Ground(new Vector3(x, y, z)); if (Vector3.Distance(p, new Vector3(x, y, z)) < 1.4f) list.Add(Spot("Station " + list.Count, p, yaw, all)); }
            foreach (var x in new[] { -1.7f, 2.7f, 4.7f }) S(x, -8.0f, 0); foreach (var x in new[] { -1.4f, 4.4f, 8.9f }) S(x, -2.7f, 180); foreach (var x in new[] { -4.6f, 0f, 4.6f }) S(x, 1.55f, 0); foreach (var x in new[] { -4.4f, 6.6f }) S(x, 5.95f, 180); S(-9.8f, 3.6f, 270); S(3.2f, -0.2f, 0);
            S(6.9f, -11.4f, 180); S(6.9f, -15.6f, 180); S(5.2f, -19.7f, 180); S(10.4f, -19.2f, 90); S(-10.6f, -13.2f, 180); S(-3f, -18.8f, 180); S(-17.4f, -13.6f, 270); S(-13.3f, -11.1f, 0); S(3.2f, 12.6f, 180); S(9.8f, 13.6f, 90); S(4.2f, 14.4f, 0); S(-3.4f, 12.8f, 180); S(-0.6f, 16f, 0); S(-9.4f, 17.2f, 270);
            S(17f, 3.2f, 270); S(17f, 7.8f, 270); S(21.5f, 3.9f, 0); S(18f, 11.4f, 0); S(16.4f, -15.4f, 180); S(20f, -6.4f, 90); S(14.2f, -7.6f, 270); S(-17.4f, 7.4f, 0); S(-15f, 1.9f, 0);
            // The new rooms: at the tables of the heads department, in the laundry, behind the stage, in the foyer, and on the stage itself.
            S(17.6f, 16.2f, 0); S(17.6f, 20.1f, 0); S(23.7f, 22.4f, 90); S(20.6f, 26.4f, 0); S(-17.2f, 18.2f, 0); S(-19.2f, 24.2f, 0); S(-16.6f, 24.2f, 0); S(20.6f, 33.5f, 90); S(18.2f, 37.6f, 0); S(17.4f, 46.6f, 0); S(0f, 25.4f, 0); S(-8.6f, 24.6f, 180); S(7.6f, 21f, 90); S(-6.4f, 45.6f, 180, 1); S(5.4f, 46.2f, 180, 1); S(-10.6f, 36.4f, 90); return list.ToArray();
        }

        // ---------- everyone who walks ----------

        static ClipBook book;
        static ClipBook Book()
        {
            if (book != null) return book; string path = Root + "/Prefabs/Movements.asset"; book = AssetDatabase.LoadAssetAtPath<ClipBook>(path); if (book != null && pack.Length > 0) return book; if (book == null) { book = ScriptableObject.CreateInstance<ClipBook>(); AssetDatabase.CreateAsset(book, path); } book.clips = AssetDatabase.LoadAllAssetsAtPath(Root + "/Art/Characters/Moves.fbx").OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview")).ToArray(); EditorUtility.SetDirty(book); Debug.Log("[MonsterSuit] movements: " + book.clips.Length); return book;
        }

        public static Puppet Person(string model, Transform parent, float scale = 1f)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Art/Characters/" + model + ".fbx"), parent.gameObject.scene.IsValid() ? parent.gameObject.scene : default); g.name = model; g.transform.SetParent(parent, false); g.transform.localScale = Vector3.one * scale; foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { r.sharedMaterials = r.sharedMaterials.Select(m => m == null ? null : Mat(m.name)).ToArray(); r.renderingLayerMask = Moving; if (r is SkinnedMeshRenderer s) { s.updateWhenOffscreen = false; s.quality = SkinQuality.Bone4; } } var a = g.GetComponent<Animator>(); if (a == null) a = g.AddComponent<Animator>(); if (a.avatar == null || !a.avatar.isHuman) Debug.LogWarning("[MonsterSuit] " + model + " is not a human body for the engine"); var p = g.AddComponent<Puppet>(); p.book = Book(); return p;
        }

        static readonly string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" };
        static void People() { Foreman(); Crowd(9); Player(); }
        /// <summary>Mr. Hush. He waits outside the map until the director calls him.</summary>
        static void Foreman()
        {
            var h = Art.Body("Mr. Hush", root); h.position = new Vector3(0, 0, -40); h.gameObject.AddComponent<NetworkObject>(); h.gameObject.AddComponent<NetworkTransform>(); var ha = h.gameObject.AddComponent<NavMeshAgent>(); ha.radius = 0.34f; ha.height = 2.1f; ha.acceleration = 14; ha.angularSpeed = 300; ha.stoppingDistance = 0.1f; ha.enabled = false; ha.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance; ha.avoidancePriority = 10; var hush = h.gameObject.AddComponent<Hush>(); hush.puppet = Person("Hush", h); hush.puppet.walkPace = 2.0f; hush.puppet.runPace = 5.6f; hush.puppet.runFrom = 3.3f; director.hush = hush;
        }
        /// <summary>The empty suits. As many as can be on their feet at the same time.</summary>
        static void Crowd(int count)
        {
            director.workers = Enumerable.Range(0, count).Select(i => { var w = Art.Body("Worker " + (i + 1), root); w.position = new Vector3(i, 0, -42); w.gameObject.layer = 2; w.gameObject.AddComponent<NetworkObject>(); w.gameObject.AddComponent<NetworkTransform>(); var a = w.gameObject.AddComponent<NavMeshAgent>(); a.radius = 0.32f; a.height = 1.9f; a.acceleration = 5; a.angularSpeed = 150; a.stoppingDistance = 0.1f; a.enabled = false; a.avoidancePriority = 40 + i; var c = w.gameObject.AddComponent<CapsuleCollider>(); c.center = Vector3.up * 0.95f; c.height = 1.9f; c.radius = 0.26f; var k = w.gameObject.AddComponent<Worker>(); k.suits = kinds.Select(q => { var b = Person(q, w); b.gameObject.AddComponent<Dance>(); return b; }).ToArray(); return k; }).ToArray();
        }
        static void Player()
        {
            var p = new GameObject("Player") { layer = 2 }.transform; var cc = p.gameObject.AddComponent<CharacterController>(); cc.radius = 0.27f; cc.height = 1.72f; cc.center = Vector3.up * 0.86f; cc.stepOffset = 0.35f; cc.slopeLimit = 50; cc.skinWidth = 0.03f; p.gameObject.AddComponent<NetworkObject>(); p.gameObject.AddComponent<NetworkTransform>().AuthorityMode = NetworkTransform.AuthorityModes.Owner; var me = p.gameObject.AddComponent<PlayerAvatar>(); me.person = Person("Person", p).gameObject; me.person.AddComponent<TorchArm>(); me.person.AddComponent<SeatPose>(); me.wears = Wears(me.person.transform); me.tags = new[] { Mat("PersonTag"), Mat("PersonTag blue"), Mat("PersonTag green"), Mat("PersonTag red") }; me.suits = kinds.Select(q => { var sg = Person(q, p).gameObject; sg.AddComponent<TorchArm>().hand = 1.9f; return sg; }).ToArray();
            var chest = me.person.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Spine); me.backHeads = kinds.Select(q => { var b = Prop(q + "_Head", chest, Vector3.zero); b.SetPositionAndRotation(p.TransformPoint(0.03f, 1.0f, -0.33f), Yaw(180)); b.localScale *= 0.85f; b.gameObject.SetActive(false); return b.gameObject; }).ToArray();
            me.torchPivot = Art.Body("Torch", p); me.torchPivot.localPosition = new Vector3(0.22f, 1.4f, 0.25f); var l = me.torchPivot.gameObject.AddComponent<Light>(); l.type = LightType.Spot; l.spotAngle = 62; l.innerSpotAngle = 20; l.range = 20; l.intensity = 34; l.color = new Color(1f, 0.94f, 0.83f); l.shadows = LightShadows.Soft; l.enabled = false; l.cookie = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Decals/Torch_cookie.png"); me.torch = l; var ld = l.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(); ld.renderingLayers = uint.MaxValue & ~1u; var ls = new SerializedObject(ld); ls.FindProperty("m_AdditionalLightsShadowResolutionTier").intValue = 2; ls.ApplyModifiedPropertiesWithoutUndo();
#if VOLUMETRIC_FOG
            ld.affectsVolumetricFog = true; ld.volumetricMultiplier = 0.16f;
#endif
            me.torchModel = Flashlight(p, "Flashlight body"); me.torchModel.gameObject.SetActive(false); me.armsPrefab = Arms(); string path = Root + "/Prefabs/Player.prefab"; director.playerPrefab = PrefabUtility.SaveAsPrefabAsset(p.gameObject, path); UnityEngine.Object.DestroyImmediate(p.gameObject);
        }

        /// <summary>Things that move belong to no room. The second bit is for flashlights, which light everything except the hands that hold them.</summary>
        const uint Moving = Map.Outdoors;

        /// <summary>The same flashlight for your own hands and for the bodies that others see.</summary>
        static Transform Flashlight(Transform parent, string name) => Part(name, parent, () =>
        {
            Vector3 Z(float z) => new Vector3(0, 0, z); void Ringed(string look, float a, float b, float r) => Tube(look, new[] { Z(a), Z(b) }, r, 22, 0, 0);
            Ringed("torch body", -0.115f, 0.05f, 0.0165f); Ringed("torch body", -0.128f, -0.108f, 0.0185f); for (int i = 0; i < 9; i++) Ringed("rubber", -0.095f + i * 0.0125f, -0.0885f + i * 0.0125f, 0.0178f); Ringed("torch body", 0.045f, 0.062f, 0.0205f); Ringed("torch body", 0.06f, 0.078f, 0.0245f); Ringed("torch body", 0.076f, 0.112f, 0.0285f); Ringed("chrome", 0.108f, 0.117f, 0.0302f); Ringed("torch glass", 0.11f, 0.1175f, 0.026f); Tube("hazard red", new[] { new Vector3(0, 0.014f, 0.032f), new Vector3(0, 0.0235f, 0.032f) }, 0.0065f, 12, 0, 0);
        });

        static GameObject Arms()
        {
            var g = new GameObject("Hands"); var h = g.AddComponent<Hands>(); var m = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Art/Characters/Arms.fbx")); m.transform.SetParent(g.transform, false); foreach (var r in m.GetComponentsInChildren<Renderer>()) { r.sharedMaterials = r.sharedMaterials.Select(q => q == null ? null : Mat(q.name)).ToArray(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.renderingLayerMask = 1u; if (r is SkinnedMeshRenderer s) s.updateWhenOffscreen = true; } h.rig = m.transform;
            h.torch = Flashlight(g.transform, "Flashlight"); h.board = Part("Clipboard", g.transform, () => { Beam("wood", Vector3.zero, new Vector3(0.23f, 0.32f, 0.006f)); Beam("chrome", new Vector3(0, 0.145f, 0.006f), new Vector3(0.09f, 0.025f, 0.012f)); });
            // The paper shows a picture that the game draws. It glows a little, so you can read it in the dark.
            var page = GameObject.CreatePrimitive(PrimitiveType.Quad); UnityEngine.Object.DestroyImmediate(page.GetComponent<Collider>()); page.name = "Page"; page.transform.SetParent(h.board, false); page.transform.localPosition = new Vector3(0, -0.012f, 0.0042f); page.transform.localRotation = Yaw(180); page.transform.localScale = new Vector3(0.21f, 0.29f, 1); string pm = Root + "/Materials/Order page.mat"; var m2 = AssetDatabase.LoadAssetAtPath<Material>(pm); if (m2 == null) { m2 = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m2, pm); } m2.SetFloat("_Smoothness", 0.08f); m2.EnableKeyword("_EMISSION"); m2.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; m2.SetColor("_EmissionColor", Color.white * 0.055f); EditorUtility.SetDirty(m2); h.paper = page.GetComponent<Renderer>(); h.paper.sharedMaterial = m2; h.paper.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; h.paper.renderingLayerMask = 1u; foreach (var r in h.board.GetComponentsInChildren<Renderer>().Concat(h.torch.GetComponentsInChildren<Renderer>())) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.renderingLayerMask = 1u; }
            h.furs = new[] { Mat("fur brown"), Mat("fur gray"), Mat("fur black") }; return Keep(g, "Hands");
        }
        static GameObject Keep(GameObject g, string name) { var p = PrefabUtility.SaveAsPrefabAsset(g, Root + "/Prefabs/" + name + ".prefab"); UnityEngine.Object.DestroyImmediate(g); return p; }
    }
}
