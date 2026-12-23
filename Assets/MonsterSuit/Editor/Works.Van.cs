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
