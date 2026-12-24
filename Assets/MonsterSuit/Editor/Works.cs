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

        static Lettering Write(Transform parent, Vector3 at, float yaw, float size, string text = "", string look = "ink")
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
            Doors(); Hides(); RailSuits(); Power(); Sew(); Dye(); Pins(); Safe(); Burn(); Exit(); TimeClock(); People(); Car();
            director.starts = new[] { Spot("Start 0", new Vector3(-15.2f, 0.05f, -3.4f), 262), Spot("Start 1", new Vector3(-15.4f, 0.05f, -5.4f), 280), Spot("Start 2", new Vector3(-14.2f, 0.05f, -4.4f), 270), Spot("Start 3", new Vector3(-16.4f, 0.05f, -7.0f), 300) };
            director.hooks = Enumerable.Range(0, 4).Select(i => Spot("Hook " + i, new Vector3(8.7f + i * 0.8f, 0.5f, 17.35f), 180)).ToArray();
            director.stations = Stations(); var f = new GameObject("Spark").AddComponent<Light>(); f.transform.SetParent(root); f.type = LightType.Point; f.range = 9; f.color = new Color(0.7f, 0.85f, 1f); f.enabled = false; director.flash = f;
            director.others = new WorkOrder[] { root.GetComponentInChildren<SewOrder>(), root.GetComponentInChildren<DyeOrder>(), root.GetComponentInChildren<PinOrder>(), root.GetComponentInChildren<SafeOrder>(), root.GetComponentInChildren<BurnOrder>() };
        }

        /// <summary>The walkable floor, worked out before any door stands in the way.</summary>
        static void Floor()
        {
            // Nobody walks through the staff door except the players, so for everyone else it is a wall.
            var wall = Solid("Staff door", new Vector3(-21, 1.2f, -21), new Vector3(1.4f, 2.4f, 0.5f)); Walkable("Walkable floor", new Bounds(new Vector3(2, 3, -4), new Vector3(60, 14, 70))); UnityEngine.Object.DestroyImmediate(wall.gameObject);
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
            void Locker(float x, float z, float yaw, bool stands = true) { var t = Art.Body("Locker", all); t.SetPositionAndRotation(new Vector3(x, 0, z), Yaw(yaw)); if (!stands) { Prop("locker", t, Vector3.zero); var c = t.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 1, 0); c.size = new Vector3(1.32f, 2, 0.46f); } var h = Net<Hide>(t); h.inside = Spot("Inside", t.TransformPoint(0.0f, 0.02f, 0.02f), yaw, t); h.outside = Spot("Outside", t.TransformPoint(0, 0.05f, 0.85f), yaw, t); }
            Locker(-21.12f, -0.58f, 0); Locker(-19.76f, -0.58f, 0); Locker(-18.4f, -0.58f, 0); Locker(-14.2f, 3.55f, 0); Locker(-15.6f, 3.55f, 0);
            Locker(1.6f, -13.2f, 270, false); Locker(25.55f, -13f, 270, false); Locker(22.4f, -2.6f, 0, false); Locker(2.5f, -13.3f, 90, false); Locker(-11.5f, 20.7f, 90, false); Locker(11.55f, -7.2f, 270, false); Locker(-19.6f, -10.4f, 90, false);
            void Hook(float x, float z, float yaw) { var t = Art.Body("Free hook", all); t.SetPositionAndRotation(new Vector3(x, 0, z), Yaw(yaw)); var h = Net<Hide>(t); h.hook = true; h.inside = Spot("Inside", new Vector3(x, 0.28f, z), yaw, t); h.outside = Spot("Outside", t.TransformPoint(0, 0.05f, 0.9f), yaw, t); }
            Hook(3.94f, 8.3f, 180); Hook(-12.3f, -10.1f, 180); Hook(-12.62f, -4.3f, 270);
        }

        static void RailSuits()
        {
            var t = Art.Body("Rail suits", root); var rail = t.gameObject.AddComponent<Rail>(); string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" }; var hook = Part("Rail hook", t, () => { Tube("iron", new[] { new Vector3(0, 0.02f, 0), new Vector3(0, -0.36f, 0), new Vector3(0, -0.46f, 0.06f), new Vector3(0, -0.5f, 0.12f) }, 0.014f, 7, 0.05f); Beam("iron", new Vector3(0, 0.05f, 0), new Vector3(0.1f, 0.09f, 0.16f)); foreach (var s in new[] { -1f, 1f }) Tube("iron", new[] { new Vector3(s * 0.05f, 0.1f, 0), new Vector3(s * 0.075f, 0.1f, 0) }, 0.045f, 12, 0); });
            var list = new List<Transform>(); for (int i = 0; i < 17; i++) { var s = Art.Body("Suit " + (i + 1), t); Copy(hook, s, Vector3.zero, Quaternion.identity); var b = Prop(kinds[(i * 2 + i / 3) % 3] + "_Hung", s, new Vector3(0, -2.2f, 0.06f)); foreach (var r in b.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; list.Add(s); } hook.gameObject.SetActive(false); rail.suits = list.ToArray();
        }

        // ---------- items ----------

        static Item Thing(string name, ItemKind kind, int variant, string title, bool big, Action<Transform> shape, Vector3 size, Vector3 inHand, Vector3 turn, float handSize = 1f)
        {
            var t = Art.Body(name, root); var i = Net<Item>(t); i.kind = kind; i.variant = variant; i.title = title; i.big = big; i.inHand = inHand; i.inHandTurn = turn; i.inHandSize = handSize; i.body = Art.Body("Shape", t).gameObject; shape(i.body.transform);
            var c = t.gameObject.AddComponent<BoxCollider>(); c.center = Vector3.up * size.y / 2; c.size = size; c.isTrigger = true; var g = new GameObject("Glint").AddComponent<Light>(); g.transform.SetParent(t, false); g.transform.localPosition = Vector3.up * (size.y + 0.25f); g.type = LightType.Point; g.range = 1.1f; g.intensity = 0.35f; g.color = new Color(1f, 0.86f, 0.6f); g.shadows = LightShadows.None; i.glint = g; return i;
        }

        static void Power()
        {
            var t = Art.Body("Order power", root); var o = Net<PowerOrder>(t); director.first = o; o.title = "Bring back the power"; o.reason = "Nothing in here works without it. Not even the big door."; o.tip = "The boiler room is east of the sewing hall.";
            // The panel on the south wall of the boiler room.
            var at = new Vector3(16.5f, 0, -16.8f); t.position = at; o.box = Spot("Box", at + new Vector3(0.72f, 1.35f, 0.15f), 0, t); Part("Power panel", t, () =>
            {
                Vector3 P(float x, float y, float z) => new Vector3(x, y, z); Beam("panel", P(0, 1.55f, 0.02f), P(2.3f, 1.5f, 0.05f)); Beam("iron", P(0, 2.33f, 0.04f), P(2.36f, 0.06f, 0.1f)); Beam("iron", P(0, 0.77f, 0.04f), P(2.36f, 0.06f, 0.1f)); foreach (var s in new[] { -1.15f, 1.15f }) Beam("iron", P(s, 1.55f, 0.04f), P(0.06f, 1.6f, 0.1f));
                Beam("black", P(0.72f, 1.35f, 0.07f), P(0.62f, 0.8f, 0.05f)); for (int i = 0; i < 3; i++) foreach (var y in new[] { 1.2f, 1.52f }) Beam("brass", P(0.92f - i * 0.2f, y, 0.115f), P(0.05f, 0.05f, 0.05f)); for (int i = 0; i < 7; i++) { Beam("black", P(0.22f - i * 0.135f, 1.3f, 0.07f), P(0.1f, 0.3f, 0.05f)); Beam("paper", P(0.22f - i * 0.135f, 1.55f, 0.05f), P(0.11f, 0.09f, 0.012f)); } Beam("black", P(-0.93f, 1.3f, 0.07f), P(0.22f, 0.5f, 0.06f)); Tube("iron", new[] { P(0.05f, 1.95f, 0.04f), P(0.05f, 1.95f, 0.1f) }, 0.2f, 30, 0); Tube("paper", new[] { P(0.05f, 1.95f, 0.095f), P(0.05f, 1.95f, 0.103f) }, 0.178f, 30, 0); Tube("iron", new[] { P(0.05f, 1.95f, 0.1f), P(0.05f, 1.95f, 0.118f) }, 0.018f, 14, 0); for (int i = -5; i <= 5; i++) { var q = Quaternion.Euler(0, 0, i * 20f); Beam(i <= -4 ? "hazard red" : "black", P(0.05f, 1.95f, 0.104f) + q * P(0, 0.152f, 0), P(i % 5 == 0 ? 0.01f : 0.006f, i % 5 == 0 ? 0.036f : 0.022f, 0.004f), q, 0); } for (int i = 0; i < 5; i++) Tube("cable", new[] { P(-0.8f + i * 0.4f, 2.36f, 0.05f), P(-0.8f + i * 0.4f, 2.9f, 0.05f), P(-0.8f + i * 0.4f, 4.6f, 0.02f) }, 0.022f, 6, 0.1f);
                
            });
            var fuse = Part("Fuse", t, () => { Tube("bone", new[] { new Vector3(0, 0.035f, 0), new Vector3(0, 0.215f, 0) }, 0.03f, 14, 0); foreach (var y in new[] { 0f, 0.2f }) { Tube("brass", new[] { new Vector3(0, y, 0), new Vector3(0, y + 0.05f, 0) }, 0.034f, 14, 0); Tube("brass", new[] { new Vector3(0, y == 0 ? -0.03f : 0.25f, 0), new Vector3(0, y == 0 ? 0f : 0.28f, 0) }, 0.012f, 8, 0); } Beam("hazard red", new Vector3(0, 0.125f, 0.026f), new Vector3(0.035f, 0.05f, 0.012f), null, 0); });
            o.inBox = Enumerable.Range(0, 3).Select(i => Copy(fuse, t, new Vector3(0.92f - i * 0.2f, 1.235f, 0.15f), Quaternion.identity).gameObject).ToArray();
            var lever = Part("Switch", t, () => { Beam("iron", new Vector3(0, 0, 0.05f), new Vector3(0.022f, 0.022f, 0.1f)); Tube("hazard red", new[] { new Vector3(-0.03f, 0, 0.105f), new Vector3(0.03f, 0, 0.105f) }, 0.018f, 9, 0); });
            o.levers = Enumerable.Range(0, 7).Select(i => Copy(lever, t, new Vector3(0.22f - i * 0.135f, 1.3f, 0.09f), Quaternion.identity)).ToArray(); o.loads = Enumerable.Range(0, 7).Select(i => Write(t, new Vector3(0.22f - i * 0.135f, 1.55f, 0.06f), 0, 0.075f, "")).ToArray();
            var big = Part("Main switch", t, () => { foreach (var s in new[] { -0.07f, 0.07f }) Beam("iron", new Vector3(s, 0, 0.13f), new Vector3(0.025f, 0.03f, 0.26f)); Tube("hazard red", new[] { new Vector3(-0.12f, 0, 0.27f), new Vector3(0.12f, 0, 0.27f) }, 0.024f, 10, 0); }); big.localPosition = new Vector3(-0.93f, 1.3f, 0.1f); o.mainLever = big;
            var pin = Part("Needle", t, () => Beam("black", new Vector3(0, 0.055f, 0), new Vector3(0.008f, 0.17f, 0.004f), null, 0)); pin.localPosition = new Vector3(0.05f, 1.95f, 0.112f); o.needle = pin; o.need = Write(t, new Vector3(0.72f, 2.06f, 0.05f), 0, 0.12f, "", "white"); o.now = Write(t, new Vector3(-0.62f, 2.06f, 0.05f), 0, 0.12f, "", "white"); fuse.gameObject.SetActive(false); lever.gameObject.SetActive(false);
            // The panel is mirrored for someone who looks at it: x to the left. Work spots follow the parts.
            Work(o, 0, t.TransformPoint(0.72f, 1.35f, 0.15f)); for (int i = 0; i < 7; i++) Work(o, 10 + i, t.TransformPoint(0.22f - i * 0.135f, 1.3f, 0.15f), 1.9f); Work(o, 20, t.TransformPoint(-0.93f, 1.3f, 0.2f));
            o.fuses = Enumerable.Range(0, 3).Select(i => Thing("Fuse " + (i + 1), ItemKind.Fuse, i, "the fuse", false, b => Copy(fuse, b, new Vector3(-0.12f, 0.035f, 0), Quaternion.Euler(0, 0, -90)), new Vector3(0.3f, 0.09f, 0.1f), new Vector3(0.2f, -0.24f, 0.5f), new Vector3(0, 60, 0))).ToArray();
            o.places = Places("Fuse places", (-19.0f, 0.9f, -8.45f), (-15.4f, 0.46f, 2.6f), (-15.0f, 0.46f, 5.5f), (4.3f, 0.79f, 2.55f), (-11.2f, 4.46f, 7.9f), (7.6f, 0.92f, -13.0f), (-1.6f, 0.46f, -19.8f), (13f, 0.97f, -7.5f), (-9.9f, 0.46f, 22.2f), (10.9f, 0.95f, 13.9f), (17.4f, 0f, 12f), (-14.8f, 4.79f, -6.4f), (-13.8f, 4.76f, 0.95f)); o.marks = new[] { o.box };
        }

        static void Sew()
        {
            var t = Art.Body("Order suit 13", root); var o = Net<SewOrder>(t); var at = new Vector3(3f, 0, 11.6f); t.position = at; o.title = "Suit number 13"; o.reason = "One suit was never finished. The rail stops at its empty hook."; o.tip = "The fitting room is north of the sewing hall."; o.table = Spot("Table", at + Vector3.up * 0.95f, 0, t);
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
            var done = Prop("SuitGoat_Hung", t, new Vector3(5f, 0.55f, 16.4f), 200); o.finished = done.gameObject; Write(done, new Vector3(0, 1.0f, 0.34f), 0, 0.22f, "13", "red"); done.gameObject.SetActive(false); Work(o, 0, at + new Vector3(0, 0.95f, 0)); o.marks = new[] { o.table };
            o.places = Places("Part places", (0.75f, 0.79f, 5f), (-4.7f, 0.79f, 2.6f), (6.3f, 0.79f, -3.7f), (-3.4f, 0.1f, 12.7f), (-10.3f, 0f, 13.0f), (-0.4f, 0.1f, 18.3f), (-18.9f, 0.46f, -13.8f), (1.1f, 0f, -18.6f), (8.0f, 0.92f, -12.5f), (11.2f, 0.9f, -19.02f), (-19.9f, 0f, 8.3f), (24.6f, 0f, 10.6f), (22.8f, 0f, -4.2f), (-13.6f, 4.76f, 0.95f), (-16.6f, 0f, -7.9f));
        }

        static void Dye()
        {
            var t = Art.Body("Order dye", root); var o = Net<DyeOrder>(t); o.title = "The right color"; o.reason = "The last order was for one color only. He never got it right."; o.tip = "The dye works are east of the sewing hall."; string[] looks = { "dye red", "dye blue", "dye yellow", "dye green" }; var c = new Vector3(21.5f, 0, 5.5f); o.tub = Spot("Tub", c + Vector3.up * 0.95f, 0, t); o.wheels = new Transform[4]; o.marksNames = new Lettering[4];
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
            foreach (var a in new[] { 0f, 45f }) Solid("Tub", c + Vector3.up * 0.43f, new Vector3(1.4f, 0.86f, 1.4f), Yaw(a)); o.steam = Puff("Steam", t, c + Vector3.up * 0.8f, new Color(0.8f, 0.84f, 0.86f, 0.22f), 9f, 24, 2.2f, 5f, false); Work(o, 5, c + new Vector3(0, 1f, -0.3f)); Work(o, 6, c + new Vector3(0, 0.55f, 0.95f)); o.marks = new[] { o.tub };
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

        static void Pins()
        {
            var t = Art.Body("Order left behind", root); var o = Net<PinOrder>(t); o.title = "Left behind"; o.reason = "Four figures wear a red pin. They were not made here. They were hired here."; o.tip = "Most display figures stand in the store north of the hall."; string[] pose = { "stand", "reach", "twist", "bow", "cover", "step", "grab" };
            var at = new[] { (-10.1f, 13.4f, 120f), (-9.2f, 15.8f, 60f), (-4.9f, 16.6f, 200f), (-2.0f, 13.1f, 240f), (0.1f, 18.9f, 230f), (-6.3f, 21.6f, 180f), (-10.6f, 18.9f, 110f), (10.7f, -13.2f, 280f), (3.1f, 14.7f, 100f) }; var pin = Part("Pin", t, () => { Tube("hazard red", new[] { new Vector3(0, 0, 0.015f), new Vector3(0, 0, 0.03f) }, 0.026f, 12, 0); Tube("chrome", new[] { new Vector3(0, 0, -0.03f), new Vector3(0, 0, 0.02f) }, 0.004f, 6, 0); Beam("cloth red", new Vector3(0, -0.075f, 0.012f), new Vector3(0.05f, 0.13f, 0.004f), Quaternion.Euler(0, 0, 6), 0); });
            o.dummies = at.Select((q, i) => { var d = Art.Body("Figure " + i, root); d.SetPositionAndRotation(new Vector3(q.Item1, 0, q.Item2), Yaw(q.Item3)); var y = Net<Dummy>(d); y.order = o; y.poses = pose.Select(p => { var m = Prop("Mannequin_" + p, d, Vector3.zero); m.gameObject.SetActive(p == "stand"); return m.gameObject; }).ToArray(); y.pin = Copy(pin, d, new Vector3(0.09f, 1.32f, 0.16f), Quaternion.identity).gameObject; y.pin.transform.localScale = Vector3.one * 1.5f; y.pin.SetActive(false); var c = d.gameObject.AddComponent<CapsuleCollider>(); c.center = Vector3.up * 0.9f; c.height = 1.8f; c.radius = 0.22f; d.gameObject.layer = 2; return y; }).ToArray(); pin.gameObject.SetActive(false); o.marks = new Transform[0];
        }

        static void Safe()
        {
            var t = Art.Body("Order safe", root); var o = Net<SafeOrder>(t); o.title = "The foreman's safe"; o.reason = "He recorded everything. Also the things he did."; o.tip = "Records and his office are upstairs, west of the hall."; var at = new Vector3(-21.3f, 4f, -7.6f); var body = Prop("safe", t, at, 90); Solid("Safe", at + Vector3.up * 0.55f, new Vector3(1.0f, 1.1f, 0.8f)); float front = -20.83f; o.safe = Spot("Safe front", new Vector3(front, 4.75f, -7.6f), 90, t);
            var dial = Part("Dial", t, () => { Tube("iron", new[] { Vector3.zero, new Vector3(0, 0, 0.035f) }, 0.055f, 20, 0); Tube("chrome", new[] { new Vector3(0, 0, 0.03f), new Vector3(0, 0, 0.06f) }, 0.03f, 16, 0); Beam("hazard red", new Vector3(0, 0.042f, 0.037f), new Vector3(0.008f, 0.02f, 0.004f), null, 0); }); o.dials = new Transform[3]; o.numbers = new Lettering[3];
            var plate = Part("Safe plate", o.safe, () => { Beam("panel", new Vector3(0, 0.02f, 0), new Vector3(0.52f, 0.3f, 0.02f)); foreach (var i in new[] { -1, 0, 1 }) Beam("paper", new Vector3(i * 0.16f, 0.11f, 0.012f), new Vector3(0.09f, 0.075f, 0.004f), null, 0); }); for (int i = 0; i < 3; i++) { o.dials[i] = Copy(dial, o.safe, new Vector3(0.16f - i * 0.16f, -0.02f, 0.012f), Quaternion.identity); o.numbers[i] = Write(o.safe, new Vector3(0.16f - i * 0.16f, 0.11f, 0.017f), 0, 0.075f, "0"); Work(o, i, o.safe.TransformPoint(0.16f - i * 0.16f, 0f, 0.05f), 1.8f); } dial.gameObject.SetActive(false);
            var handle = Part("Safe handle", o.safe, () => { for (int i = 0; i < 4; i++) Beam("brass", new Vector3(0, 0, 0.05f), new Vector3(0.2f, 0.018f, 0.018f), Quaternion.Euler(0, 0, i * 45)); Tube("iron", new[] { new Vector3(0, 0, -0.03f), new Vector3(0, 0, 0.06f) }, 0.025f, 12, 0); }); handle.localPosition = new Vector3(0, -0.28f, 0); o.lid = handle; Work(o, 5, o.safe.TransformPoint(0, -0.28f, 0.05f), 1.8f);
            var top = Top(-14.15f, 4.76f, 1.05f); Prop("cassette_player", t, top, 180); o.deck = Spot("Tape deck", top + Vector3.up * 0.12f, 180, t); o.reel = Part("Reel", o.deck, () => { foreach (var s in new[] { -0.06f, 0.06f }) Ring("black", new Vector3(s, 0.1f, 0), 0.04f, 0.006f, Quaternion.identity, 14); }).gameObject; o.reel.SetActive(false); var l = new GameObject("Deck light").AddComponent<Light>(); l.transform.SetParent(o.deck, false); l.transform.localPosition = new Vector3(0, 0.25f, 0.3f); l.type = LightType.Point; l.range = 1.6f; l.intensity = 0.7f; l.color = new Color(1f, 0.35f, 0.2f); o.deckLight = l; Work(o, 10, top + Vector3.up * 0.15f);
            var tape = Part("Tape", t, () => { Beam("black", new Vector3(0, 0.012f, 0), new Vector3(0.2f, 0.024f, 0.13f)); Beam("paper", new Vector3(0, 0.0245f, 0.015f), new Vector3(0.17f, 0.002f, 0.06f), null, 0); foreach (var s in new[] { -0.04f, 0.04f }) Tube("bone", new[] { new Vector3(s, 0.023f, -0.03f), new Vector3(s, 0.026f, -0.03f) }, 0.014f, 12, 0); });
            o.tapes = Enumerable.Range(1, 3).Select(i => Thing("Tape " + i, ItemKind.Tape, i, "tape " + i, false, b => { Copy(tape, b, Vector3.zero, Quaternion.identity); var w = Write(b, new Vector3(0, 0.027f, 0.015f), 0, 0.055f, i.ToString()); w.transform.localRotation = Quaternion.Euler(-90, 0, 0); }, new Vector3(0.22f, 0.06f, 0.16f), new Vector3(0.18f, -0.24f, 0.5f), new Vector3(-50, 180, 0))).ToArray(); tape.gameObject.SetActive(false);
            o.places = Places("Tape places", (-18.1f, 0.92f, -5.5f), (-21.2f, 0.74f, -2.9f), (6.4f, 0.92f, -17.3f), (13.1f, 0.97f, -7.8f), (-17.0f, 0.9f, 8.5f), (10.8f, 0.95f, 13.3f), (-4.6f, 0.79f, 5.1f), (-8.1f, 0.98f, -7.1f), (-5.6f, 0.46f, -16.2f), (4.2f, 0.92f, -12.4f)); o.marks = new[] { o.safe };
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
            foreach (var x in new[] { -1.7f, 2.7f, 4.7f }) S(x, -8.0f, 0); foreach (var x in new[] { -1.4f, 4.4f, 8.9f }) S(x, -2.7f, 180); foreach (var x in new[] { -4.6f, 0f, 4.6f }) S(x, 1.55f, 0); foreach (var x in new[] { -4.4f, 1.4f, 6.6f }) S(x, 5.95f, 180); S(-9.8f, 3.6f, 270); S(3.2f, -0.2f, 0);
            S(6.9f, -11.4f, 180); S(6.9f, -15.6f, 180); S(5.2f, -19.7f, 180); S(10.4f, -19.2f, 90); S(-10.6f, -13.2f, 180); S(-3f, -18.8f, 180); S(-17.4f, -13.6f, 270); S(-13.3f, -11.1f, 0); S(3.2f, 12.6f, 180); S(9.8f, 13.6f, 90); S(5f, 14.6f, 0); S(-3.4f, 12.8f, 180); S(-0.6f, 16f, 0); S(-9.4f, 17.2f, 270);
            S(17f, 3.2f, 270); S(17f, 7.8f, 270); S(21.5f, 3.9f, 0); S(18f, 11.4f, 0); S(16.4f, -15.4f, 180); S(20f, -6.4f, 90); S(14.2f, -7.6f, 270); S(-17.4f, 7.4f, 0); S(-15f, 1.9f, 0); return list.ToArray();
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
            director.workers = Enumerable.Range(0, count).Select(i => { var w = Art.Body("Worker " + (i + 1), root); w.position = new Vector3(i, 0, -42); w.gameObject.layer = 2; w.gameObject.AddComponent<NetworkObject>(); w.gameObject.AddComponent<NetworkTransform>(); var a = w.gameObject.AddComponent<NavMeshAgent>(); a.radius = 0.32f; a.height = 1.9f; a.acceleration = 5; a.angularSpeed = 150; a.stoppingDistance = 0.1f; a.enabled = false; a.avoidancePriority = 40 + i; var c = w.gameObject.AddComponent<CapsuleCollider>(); c.center = Vector3.up * 0.95f; c.height = 1.9f; c.radius = 0.26f; var k = w.gameObject.AddComponent<Worker>(); k.suits = kinds.Select(q => Person(q, w)).ToArray(); return k; }).ToArray();
        }
        static void Player()
        {
            var p = new GameObject("Player") { layer = 2 }.transform; var cc = p.gameObject.AddComponent<CharacterController>(); cc.radius = 0.27f; cc.height = 1.72f; cc.center = Vector3.up * 0.86f; cc.stepOffset = 0.35f; cc.slopeLimit = 50; cc.skinWidth = 0.03f; p.gameObject.AddComponent<NetworkObject>(); p.gameObject.AddComponent<NetworkTransform>().AuthorityMode = NetworkTransform.AuthorityModes.Owner; var me = p.gameObject.AddComponent<PlayerAvatar>(); me.person = Person("Person", p).gameObject; me.person.AddComponent<TorchArm>(); me.person.AddComponent<SeatPose>(); me.tags = new[] { Mat("PersonTag"), Mat("PersonTag blue"), Mat("PersonTag green"), Mat("PersonTag red") }; me.suits = kinds.Select(q => { var sg = Person(q, p).gameObject; sg.AddComponent<TorchArm>().hand = 1.9f; return sg; }).ToArray();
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
