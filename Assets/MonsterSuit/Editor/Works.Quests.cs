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
            o.deck = Spot("Projector", V(0, 5.12f, 27.6f), 0, t); Work(o, 10, V(0, 5.4f, 26.78f), 2.3f); var wheel = Part("Film reel", t, () => { foreach (var z in new[] { -0.016f, 0.016f }) { Ring("steel", V(0, 0, z), 0.165f, 0.008f, Quaternion.identity, 26); for (int i = 0; i < 3; i++) Beam("steel", V(0, 0, z), V(0.32f, 0.034f, 0.004f), Quaternion.Euler(0, 0, i * 60), 0); } Tube("black", new[] { V(0, 0, -0.014f), V(0, 0, 0.014f) }, 0.135f, 24, 0); });
            var spin = Copy(wheel, t, V(0.006f, 6.03f, 27.55f), Yaw(90)); var arm = Art.Body("Reel axis", t); arm.SetPositionAndRotation(spin.position, Yaw(90)); spin.SetParent(arm, true); o.reel = spin.gameObject; o.reel.SetActive(false); o.deckLight = Dot("Projector lamp", t, V(0, 5.5f, 28.15f), new Color(1f, 0.8f, 0.5f), 1.2f, 2.4f);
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
            var b = Art.Body("Blinking head", root); var head = Outside.Topmost(out var turn, out float big); b.SetPositionAndRotation(head, turn); var bl = b.gameObject.AddComponent<Wink>(); bl.lids = new[] { -1, 1 }.Select(e => { var l = Part("Lid " + e, b, () => Ball("merry fur", V(0, -0.095f, 0) * big, V(0.196f, 0.2f, 0.19f) * big, 18, 12)); l.localPosition = V(e * 0.19f, 0.232f, 0.388f) * big; return l; }).ToArray();
            var t = Art.Body("Wardrobe", root); var w = Net<Wardrobe>(t); w.masks = Enumerable.Range(0, 8).Select(k => Thing("Giant head " + k, ItemKind.Mask, k, Wardrobe.Names[k], true, b => { var p = One(Part("Giant head " + k, b, () => Outside.Rest(k, Vector3.zero, Quaternion.identity, 0.62f, 18))); }, V(0.6f, 0.62f, 0.6f), V(0, -0.6f, 0.7f), V(0, 180, 0))).ToArray();
            w.inside = Places("Head inside", (17.0f, 0.86f, 21.5f), (21.4f, 0.76f, 34.1f), (1.47f, 0.51f, 35.36f), (10.6f, 0f, 12.4f), (-9.9f, 0.46f, 23.5f), (-3f, 0.9f, -19.9f), (3.4f, 0f, 2.5f), (-17.8f, 0f, 14.4f), (18.4f, 0f, 46f)); w.hill = Places("Head on the hill", (-26.9f, 1f, 28.2f), (-27.4f, 1f, 34.2f), (-29.8f, 1f, 22.8f), (-34.4f, 1f, 21.6f), (-39.4f, 1f, 21.8f), (-28.8f, 1f, 38.2f), (-32.6f, 1f, 39.4f), (-24.6f, 1f, 31.2f), (-26.4f, 1f, 24.2f), (-36.4f, 1f, 17.4f));
        }
        static void Rehearsal()
        {
            var t = Art.Body("Order rehearsal", root); var o = Net<RehearsalOrder>(t); o.title = "Dress rehearsal"; o.reason = "Nobody has practiced since 1961. The audience noticed."; o.tip = "The board on the balcony shows the pose. Your walking keys are the poses."; var at = V(-4.2f, 1.004f, 44.2f); o.mark = Spot("Rehearsal mark", at, 180, t);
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
            o.slot = Art.Body("Battery box", t); o.slot.localPosition = On(-1.32f, 1.12f, 2.03f); o.slot.localRotation = Quaternion.LookRotation(V(-1.2f, 0, 1.42f)); Part("Battery box body", o.slot, () => { Beam("panel", V(0, 0.02f, -0.06f), V(0.62f, 0.56f, 0.12f)); Beam("wood", V(0, -0.24f, 0.12f), V(0.62f, 0.03f, 0.28f)); foreach (var s in new[] { -0.12f, 0.12f }) Tube(s > 0 ? "hazard red" : "black", new[] { V(s, 0.22f, 0.01f), V(s, 0.1f, 0.1f), V(s * 0.8f, 0.02f, 0.14f) }, 0.012f, 6, 0.05f); }); Write(o.slot, V(0, 0.2f, 0.006f), 0, 0.07f, "12 V", "white");
            var cell = Part("Battery", t, () => { Beam("black", V(0, 0.13f, 0), V(0.42f, 0.26f, 0.2f)); Beam("hazard red", V(0, 0.268f, 0), V(0.42f, 0.016f, 0.2f), null, 0); foreach (var s in new[] { -0.13f, 0.13f }) Tube("chrome", new[] { V(s, 0.27f, 0), V(s, 0.32f, 0) }, 0.02f, 10, 0); Tube("rope", new[] { V(-0.2f, 0.26f, 0), V(-0.1f, 0.42f, 0), V(0.1f, 0.42f, 0), V(0.2f, 0.26f, 0) }, 0.012f, 6, 0.08f); });
            o.inSlot = Copy(cell, o.slot, V(0, -0.22f, 0.12f), Quaternion.identity).gameObject; o.inSlot.SetActive(false); o.battery = Thing("Battery of the cake", ItemKind.Battery, 0, "the battery", true, b => Copy(cell, b, Vector3.zero, Quaternion.identity), V(0.46f, 0.42f, 0.26f), V(0, -0.46f, 0.62f), Vector3.zero, 0.9f); cell.gameObject.SetActive(false);
            var colors = new[] { new Color(0.9f, 0.08f, 0.06f), new Color(0.95f, 0.6f, 0.08f), new Color(0.12f, 0.35f, 0.95f), new Color(0.12f, 0.75f, 0.2f) }; string[] names = { "red", "gold", "blue", "green" }, looks = { "paint red", "paint yellow", "paint blue", "paint green" }; o.on = colors.Select((c, i) => Glass("Cake lamp " + names[i], c, 3.4f)).ToArray(); o.off = Glass("Cake lamp off", new Color(0.24f, 0.23f, 0.2f), 0); o.lamps = new Renderer[4]; o.glow = new Light[4]; o.buttons = new Transform[4];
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
            var f = Art.Body("Foam floor", root); f.position = V(-17.9f, 0, 22.9f); f.gameObject.AddComponent<Foam>().size = new Vector2(7.4f, 4.4f); One(Part("Foam floor bubbles", f, () => { var r = new System.Random(8); float R(float a, float b) => Mathf.Lerp(a, b, (float)r.NextDouble()); Put("Foam_floor", Vector3.zero, 0, 1, false, At.Origin); }));
        }
        static Transform drumDoor;

        // ---------- the cloakroom ----------

        static void Lost()
        {
            var t = Art.Body("Order lost", root); var o = Net<LostOrder>(t); o.title = "Lost property"; o.reason = "The guests of the last show want their coats. The guests of the last show are still here."; o.tip = "The tickets hang over the counter in the foyer. The coats hang in the cloakroom next door."; string[] cloth = { "felt red", "felt blue", "felt green", "felt yellow" };
            o.coats = Enumerable.Range(0, 8).Select(i => Thing("Coat " + i, ItemKind.Coat, i, "the coat " + LostOrder.Names[i], false, b =>
            {
                var p = Part("Coat " + i, b, () => { Furnish.Coat(cloth[i / 2], V(0, 1.14f, 0), 0, 1.0f, i % 2 == 1); foreach (var s in new[] { -1, 1 }) Beam("paper", V(0.02f, 0.74f, s > 0 ? 0.106f : -0.092f), V(0.17f, 0.17f, 0.006f), null, 0); }); foreach (var s in new[] { -1, 1 }) Write(p, V(0.02f, 0.74f, s > 0 ? 0.111f : -0.097f), s > 0 ? 0 : 180, 0.14f, i % 2 == 0 ? "3" : "8");
            }, V(0.56f, 1.1f, 0.3f), V(0.2f, -0.24f, 0.5f), Vector3.zero)).ToArray();
            var hooks = Art.Body("Coat hooks", t); o.hooks = new[] { 3.7f, 10.2f }.SelectMany(x => Enumerable.Range(0, 4).Select(k => (x, k))).Select((q, i) => Spot("Coat hook " + i, V(q.x - 0.99f + q.k * 0.66f, 0.66f, 21.9f), 180 + i * 53 % 16 - 8, hooks)).ToArray();
            o.counter = Spot("Ticket counter", V(0.35f, 1.12f, 26.25f), 180, t); Work(o, 0, V(0.35f, 1.2f, 26.2f), 2.3f); Part("Ticket line", t, () => { Tube("rope", new[] { V(-1.7f, 2.4f, 26.03f), V(0, 2.34f, 26.03f), V(1.7f, 2.4f, 26.03f) }, 0.006f, 5, 0.1f); foreach (var s in new[] { -1.72f, 1.72f }) Tube("brass", new[] { V(s, 1.101f, 26.05f), V(s, 2.74f, 26.05f) }, 0.018f, 8, 0); Beam("wood", V(0, 2.6f, 26.062f), V(3.44f, 0.26f, 0.02f)); for (int i = 0; i < 6; i++) { float x = -1.38f + i * 0.552f; Beam("paper", V(x, 2.22f, 26.03f), V(0.5f, 0.2f, 0.006f), null, 0); Beam("wood", V(x, 2.34f, 26.02f), V(0.025f, 0.07f, 0.02f), null, 0); } Lathe("brass", V(0.72f, 1.105f, 26.2f), Vector3.up, Line2(0, 0.06f, 0.01f, 0.06f, 0.03f, 0.05f, 0.045f, 0.02f, 0.06f, 0.012f, 0.066f, 0), 16); });
            o.tickets = Enumerable.Range(0, 6).Select(i => Write(t, V(-1.38f + i * 0.552f, 2.22f, 26.022f), 180, 0.105f, "")).ToArray(); Write(t, V(0, 2.6f, 26.05f), 180, 0.2f, "LOST PROPERTY", "white"); o.marks = new[] { o.counter };
        }

        // ---------- on the side ----------

        static void Sides()
        {
            // Gerald.
            var t = Art.Body("Quest Gerald", root); var q = Net<GeraldQuest>(t); q.title = "Gerald's hat"; q.marks = new Transform[0]; float ground = Top(-37.6f, 1f, 9.4f).y; var g = V(-38.6f, ground, 8.2f); var face = Quaternion.Euler(0, 62, 0); q.head = Spot("Gerald's head", g + face * V(0, 1.95f, 0.45f), 62, t); var top = Part("Top hat", t, () => { Lathe("black", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.27f, 0.02f, 0.27f, 0.03f, 0.165f, 0.3f, 0.18f, 0.32f, 0.17f, 0.32f, 0), 24); Lathe("cloth red", V(0, 0.035f, 0), Vector3.up, Line2(0, 0.17f, 0.06f, 0.173f), 24, 0); });
            q.worn = Copy(top, t, g + face * V(0, 2.25f, 0.5f), Quaternion.Euler(6, 62, -8)).gameObject; q.worn.SetActive(false); q.hat = Thing("Gerald's hat", ItemKind.Hat, 0, "a top hat", false, b => Copy(top, b, Vector3.zero, Quaternion.identity), V(0.54f, 0.34f, 0.54f), V(0.2f, -0.24f, 0.5f), Vector3.zero); top.gameObject.SetActive(false);
            q.arm = Art.Body("Gerald's arm", t); q.arm.position = g + face * V(0.93f, 1.7f, 0.085f); q.arm.rotation = Quaternion.LookRotation(V(0, -1, 0.1f)); // at the end of his crossbar, where nothing of him is in its way
            Part("Gerald's arm stick", q.arm, () =>
            {
                Beam("board", V(0, 0, 0.42f), V(0.05f, 0.05f, 0.86f)); Lathe("cloth blue", V(0, 0, -0.07f), Vector3.forward, Line2(0, 0, 0, 0.055f, 0.03f, 0.076f, 0.18f, 0.084f, 0.3f, 0.074f, 0.44f, 0.083f, 0.56f, 0.076f, 0.7f, 0.088f, 0.71f, 0.097f, 0.77f, 0.097f, 0.78f, 0.085f, 0.75f, 0.03f), 22);
                Lathe("cloth white", V(0, 0, 0.75f), Vector3.forward, Line2(0, 0.02f, 0, 0.05f, 0.012f, 0.062f, 0.035f, 0.062f, 0.048f, 0.05f, 0.1f, 0.05f), 20); Ball("cloth white", V(0, 0, 0.91f), V(0.155f, 0.1f, 0.2f), 20, 14);
                void Finger(float r, params Vector3[] way) { Tube("cloth white", way, r, 12, 0.02f); Ball("cloth white", way[^1], Vector3.one * r * 2f, 12, 8); }
                Finger(0.025f, V(0.047f, 0.01f, 0.95f), V(0.05f, 0.012f, 1.17f)); foreach (float x in new[] { 0.004f, -0.034f }) Finger(0.023f, V(x, 0.012f, 0.96f), V(x, 0.008f, 1.03f), V(x, -0.05f, 1.02f), V(x, -0.055f, 0.95f)); Finger(0.027f, V(0.05f, -0.01f, 0.87f), V(0.1f, -0.03f, 0.92f), V(0.095f, -0.045f, 0.98f));
                foreach (float x in new[] { 0.03f, 0, -0.03f }) Beam("black", V(x, 0.047f, 0.91f), V(0.006f, 0.008f, 0.075f), null, 0);
            });
            Work(q, 0, g + face * V(0, 1.6f, 0.4f), 2.7f); var talk = Art.Body("Ask Gerald", root); talk.position = g + face * V(0, 1.6f, 0.4f); var k = Net<GeraldTalk>(talk); k.quest = q; k.spot = q.head; q.places = Places("Hat places", (21.35f, 0.76f, 31.95f), (21.3f, 0.76f, 33.9f), (16.5f, 0f, 48.2f), (18.5f, 0.5f, 48.2f), (15.9f, 0f, 30.6f));

            // Employee of the month. The same man for thirty years.
            var e = Art.Body("Quest portraits", root); var p = Net<PortraitQuest>(e); p.title = "Employee of the month"; p.marks = new Transform[0]; p.years = new[] { 1946, 1931, 1961, 1938, 1953 }; var wall = new[] { (V(-8.84f, 1.85f, 28.825f), 180f), (V(-13.3f, 1.8f, -1.175f), 180f), (V(12.175f, 1.85f, 32.6f), 90f), (V(-12.175f, 5.7f, -2.75f), 270f), (V(8.75f, 1.85f, 19.175f), 0f) }; p.pictures = new Transform[5];
            for (int i = 0; i < 5; i++) { var h = Art.Body("Portrait place " + i, e); h.SetPositionAndRotation(wall[i].Item1, Yaw(wall[i].Item2)); var f = Art.Body("Portrait " + p.years[i], h); p.pictures[i] = f; int n = i; Part("Portrait frame " + i, f, () => { foreach (var s in new[] { -1, 1 }) { Beam("wood", V(s * 0.27f, 0, 0), V(0.05f, 0.76f, 0.04f)); Beam("wood", V(0, s * 0.355f, 0), V(0.59f, 0.05f, 0.04f)); } Beam("paper", V(0, 0, -0.006f), V(0.5f, 0.68f, 0.012f)); Face(Mat("Portrait_" + p.years[n]), V(0, 0.05f, 0.002f), Vector3.right * 0.46f, Vector3.up * 0.54f, V(0, 0, 1), 0, true); }); Write(f, V(0, -0.27f, 0.004f), 0, 0.08f, p.years[i].ToString()); Work(p, i, h.position + h.forward * 0.12f, 2.2f); }
            var cup = Art.Body("Secret cupboard", e); cup.SetPositionAndRotation(V(14.4f, -3f, 46.6f), Yaw(180)); p.cabinet = Spot("Cupboard point", V(14.4f, -2.2f, 46.4f), 180, e); Part("Cupboard body", cup, () => { foreach (var s in new[] { -1, 1 }) Beam("wood", V(s * 0.46f, 0.7f, 0), V(0.05f, 1.4f, 0.46f)); foreach (var y in new[] { 0.03f, 0.72f, 1.4f }) Beam("wood", V(0, y, 0), V(0.96f, 0.05f, 0.46f)); Beam("wood", V(0, 0.7f, -0.22f), V(0.92f, 1.4f, 0.03f)); }); p.door = Art.Body("Cupboard door", cup); p.door.localPosition = V(-0.47f, 0, 0.245f); Part("Cupboard door board", p.door, () => { Beam("wood", V(0.47f, 0.71f, 0), V(0.93f, 1.36f, 0.035f)); foreach (var y in new[] { 0.3f, 1.12f }) Beam("board", V(0.47f, y, 0.02f), V(0.86f, 0.08f, 0.015f)); Ball("brass", V(0.86f, 0.72f, 0.04f), V(0.05f, 0.05f, 0.05f), 9, 6); });
            var inside = Art.Body("Secret", cup); p.secret = inside.gameObject; Prop("SuitRabbit_Head", inside, V(0, 0.77f, 0), 0, 0.62f); Part("Secret papers", inside, () => { Beam("paper", V(-0.1f, 0.06f, 0.04f), V(0.3f, 0.008f, 0.22f), Yaw(14), 0); Beam("felt pink", V(0.2f, 0.1f, 0), V(0.26f, 0.08f, 0.2f)); }); Dot("Secret light", inside, V(0, 0.6f, 0.4f), Styles.Lamp, 0.8f, 1.6f); p.secret.SetActive(false);

            // Golden buttons.
            var b = Art.Body("Quest buttons", root); var y0 = Net<ButtonQuest>(b); y0.title = "Golden buttons"; y0.marks = new Transform[0]; y0.spots = Places("Button places", (-20.6f, 0.9f, 8.5f), (-21.2f, 0.74f, -3.4f), (8.2f, 0.92f, -12.2f), (25.5f, 0f, 10.3f), (1.2f, 0f, -18.7f), (-17.6f, 4.92f, -5.2f), (-3.1f, 4.76f, 24f), (2.7f, -2f, 48.3f), (21.4f, 0.76f, 35.9f), (-24f, 1f, 23.4f), (33.2f, 2f, 44.6f), (16.6f, -2.2f, 43.9f)); var gold = Part("Golden button", b, () => { Lathe("brass", Vector3.zero, Vector3.forward, Line2(-0.012f, 0, -0.012f, 0.055f, 0, 0.07f, 0.012f, 0.07f, 0.014f, 0.052f, 0.008f, 0.045f, 0.008f, 0), 22, 0); foreach (var u in new[] { -1, 1 }) foreach (var w in new[] { -1, 1 }) Tube("black", new[] { V(u * 0.016f, w * 0.016f, 0.004f), V(u * 0.016f, w * 0.016f, 0.0095f) }, 0.007f, 7, 0); });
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
