import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k){console.log('!!',f+': '+n+' times: '+a.slice(0,110));continue;}s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
fs.writeFileSync(d+'Scripts/Sight.cs',`using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>
    /// Leaves out every room you cannot see. It starts in the room of the camera and goes on through each opening that is on the screen, with what is left of
    /// the screen behind it. Shut doors end it. Rooms that are not reached are not drawn, their lamps are off, and so is whatever stands or walks in them.
    /// </summary>
    [DefaultExecutionOrder(900)]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Sight : MonoBehaviour
    {
        [Serializable] public class Part { public Renderer[] draw; }
        /// <summary>One opening between two rooms. Zero is the open air. Kind: 0 always open, 1 a door, 2 the big shutter, 3 the hole of the stage lift.</summary>
        [Serializable] public class Portal { public int a, b, kind; public Vector3 at, right, up; public Door door; }
        public Part[] rooms; public Portal[] portals; public ExitOrder shutter; public Lift lift;

        public static Sight Instance { get; private set; }
        /// <summary>The rooms on screen, one bit each. Bit 0 is the open air.</summary>
        public static uint Seen { get; private set; } = uint.MaxValue;
        /// <summary>Off for pictures and comparisons: then everything is drawn.</summary>
        public static bool off;
        static float outUntil;
        /// <summary>True while a bit of the open air is on screen, and for a moment after.</summary>
        public static bool Out => Instance == null || Time.unscaledTime < outUntil;
        /// <summary>Under a roof.</summary>
        public static bool Roof(Vector3 p) { var r = Map.At(p); return r != null && !r.open; }

        class Thing { public Renderer r; public uint where; public bool hidden; }
        readonly List<Thing> things = new List<Thing>(); readonly List<(Lamp lamp, uint bit)> lamps = new List<(Lamp, uint)>(); readonly List<(DecalProjector decal, uint bit)> marks = new List<(DecalProjector, uint)>();
        List<int>[] ways; int turn, visits; uint now, before = uint.MaxValue; Matrix4x4 view; Vector3 eye; readonly Vector4[] corner = new Vector4[4];
        const int Slices = 8; const float Close = 0.75f;

        static uint Bit(Vector3 p) { var r = Map.At(p); return r == null || r.open && r.name != "Yard" ? 1u : 1u << r.index; }

        void Awake()
        {
            Instance = this; ways = new List<int>[32]; for (int i = 0; i < 32; i++) ways[i] = new List<int>(); for (int i = 0; i < portals.Length; i++) { ways[portals[i].a].Add(i); ways[portals[i].b].Add(i); }
            var mine = new HashSet<Renderer>(); foreach (var p in rooms) foreach (var r in p.draw) if (r != null) mine.Add(r); var air = OpenAir.Find();
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                if (air != null && root == air.gameObject || root.name == "Menu") continue;
                foreach (var r in root.GetComponentsInChildren<Renderer>(true)) if (!mine.Contains(r) && !r.transform.IsChildOf(transform)) things.Add(new Thing { r = r, where = Where(r) });
                foreach (var l in root.GetComponentsInChildren<Lamp>(true)) lamps.Add((l, Bit(l.transform.position + Vector3.down * 0.1f))); foreach (var m in root.GetComponentsInChildren<DecalProjector>(true)) marks.Add((m, Bit(m.transform.position)));
            }
        }
        void OnDestroy() { if (Instance == this) { Instance = null; Seen = uint.MaxValue; } }
        /// <summary>Somebody or something that came into the world later.</summary>
        public static void Add(Transform root) { if (Instance != null) foreach (var r in root.GetComponentsInChildren<Renderer>(true)) Instance.things.Add(new Thing { r = r, where = Where(r) }); }

        /// <summary>The rooms a thing touches. A door stands in two.</summary>
        static uint Where(Renderer r)
        {
            var b = r.bounds; var c = b.center; float x = Mathf.Min(b.extents.x, 1.5f) + 0.12f, z = Mathf.Min(b.extents.z, 1.5f) + 0.12f; return Bit(c) | Bit(c + new Vector3(x, 0, 0)) | Bit(c - new Vector3(x, 0, 0)) | Bit(c + new Vector3(0, 0, z)) | Bit(c - new Vector3(0, 0, z));
        }

        void LateUpdate()
        {
            var cam = Camera.main; if (cam == null) return; now = 0; visits = 0;
            if (off) now = uint.MaxValue;
            else
            {
                eye = cam.transform.position; view = GL.GetGPUProjectionMatrix(cam.projectionMatrix, false) * cam.worldToCameraMatrix; var r = Map.At(eye); int from = r == null || r.open && r.name != "Yard" ? 0 : r.index; if (from == 0 && eye.z < -28f || from == 13) now |= 1u | 1u << 13;
                Visit(from, new Vector4(-1, -1, 1, 1), 0, 0, from);
            }
            if ((now & 1) != 0) outUntil = Time.unscaledTime + 1.5f; bool changed = now != before; Seen = now;
            if (changed)
            {
                for (int i = 1; i < rooms.Length; i++) { bool show = (now >> i & 1) != 0; if (show == ((before >> i & 1) != 0) && before != uint.MaxValue) continue; foreach (var r in rooms[i].draw) if (r != null) r.forceRenderingOff = !show; }
                foreach (var (l, bit) in lamps) if (l != null) l.hidden = (bit & now) == 0; foreach (var (m, bit) in marks) if (m != null) { bool show = (bit & now) != 0; if (m.enabled != show) m.enabled = show; } before = now;
            }
            turn = (turn + 1) % Slices;
            for (int i = things.Count - 1; i >= 0; i--)
            {
                var t = things[i]; bool look = i % Slices == turn; if (!look && !changed) continue; if (t.r == null) { things.RemoveAt(i); continue; } if (look) t.where = Where(t.r); bool hide = (t.where & now) == 0; if (hide != t.hidden) { t.hidden = hide; t.r.forceRenderingOff = hide; }
            }
        }

        bool Open(Portal p) => p.kind == 1 ? p.door == null || !p.door.Tight : p.kind == 2 ? shutter == null || shutter.Rise > 0.004f : p.kind != 3 || lift == null || !lift.Flush;

        void Visit(int room, Vector4 left, uint path, int depth, int start)
        {
            now |= 1u << room; if (depth > 10 || ++visits > 400) return; if (room == 26 && start != 26) return; /* the pipe bends, nobody sees through it */ path |= 1u << room;
            foreach (int i in ways[room])
            {
                var p = portals[i]; int to = p.a == room ? p.b : p.a; if ((path >> to & 1) != 0 || !Open(p)) continue;
                var d = eye - p.at; float w = p.right.magnitude, h = p.up.magnitude, x = Mathf.Max(0, Mathf.Abs(Vector3.Dot(d, p.right) / w) - w), y = Mathf.Max(0, Mathf.Abs(Vector3.Dot(d, p.up) / h) - h), z = Vector3.Dot(d, Vector3.Cross(p.right, p.up)) / (w * h);
                if (x * x + y * y + z * z < Close * Close) { Visit(to, left, path, depth + 1, start); continue; }
                if (On(p, out var box)) { box = new Vector4(Mathf.Max(box.x, left.x), Mathf.Max(box.y, left.y), Mathf.Min(box.z, left.z), Mathf.Min(box.w, left.w)); if (box.x < box.z && box.y < box.w) Visit(to, box, path, depth + 1, start); }
            }
        }

        /// <summary>The part of the screen an opening covers.</summary>
        bool On(Portal p, out Vector4 box)
        {
            const float near = 0.05f; box = new Vector4(9, 9, -9, -9); for (int i = 0; i < 4; i++) { var c = p.at + p.right * (i == 0 || i == 3 ? -1 : 1) + p.up * (i < 2 ? -1 : 1); corner[i] = view * new Vector4(c.x, c.y, c.z, 1); } bool any = false;
            for (int i = 0; i < 4; i++)
            {
                Vector4 a = corner[i], b = corner[(i + 1) % 4]; if (a.w > near) { Take(a, ref box); any = true; } if (a.w > near != b.w > near) { Take(Vector4.Lerp(a, b, (near - a.w) / (b.w - a.w)), ref box); any = true; }
            }
            return any;
        }
        static void Take(Vector4 c, ref Vector4 box) { float x = c.x / c.w, y = c.y / c.w; box.x = Mathf.Min(box.x, x); box.y = Mathf.Min(box.y, y); box.z = Mathf.Max(box.z, x); box.w = Mathf.Max(box.w, y); }
    }
}
`);
edit('Scripts/Door.cs',[[`public bool Closed => Seen == 0;`,`public bool Closed => Seen == 0;
        /// <summary>Shut, and no longer moving: nobody sees past it.</summary>
        public bool Tight => Closed && angle == 0f;`]]);
edit('Scripts/Lamp.cs',[[`public bool mayShadow;`,`public bool mayShadow;
        /// <summary>Nobody sees the room it is in.</summary>
        [System.NonSerialized] public bool hidden;`],[`bool burns = kind == Kind.Always || (kind == Kind.Main ? power : !power);
            float want = burns ? 1f : 0f;
            if (burns)`,`bool burns = !hidden && (kind == Kind.Always || (kind == Kind.Main ? power : !power));
            float want = burns ? 1f : 0f;
            if (burns)`]]);
edit('Scripts/OpenAir.cs',[[`        void OnDisable() {`,`        /// <summary>Its mist belongs outside. Whoever looks out from a room keeps the air of the room. Behind the factory, away from the lamps of the street, the sky gives a little more light.</summary>
        void LateUpdate() { var cam = Camera.main; if (cam == null) return; var p = cam.transform.position; float want = Sight.Roof(p) ? 0f : 1f; look.weight = fresh ? want : Mathf.MoveTowards(look.weight, want, Time.unscaledDeltaTime * 2.5f); float back = Mathf.InverseLerp(-34f, -8f, p.z); RenderSettings.ambientLight = Color.Lerp(dim, behind, back); fresh = false; }
        bool fresh; public static readonly Color behind = new Color(0.030f, 0.041f, 0.062f);
        void OnDisable() {`],[`Instance = this; RenderSettings.skybox = sky;`,`Instance = this; fresh = true; RenderSettings.skybox = sky;`]]);
edit('Scripts/Lift.cs',[[`public bool Up `,`/// <summary>The deck closes the hole.</summary>
        public bool Flush => deck.localPosition.y > high - 0.02f;
        public bool Up `]]);
edit('Scripts/Arrival.cs',[
[`open = p.z < -21.15f || me.Riding || me.State.Value == Fate.Safe || last.Rise > 0.01f && p.x > -20f && p.x < 2f && p.z < -9f && p.y < 3f || !door.Shut; }`,`open = p.z < -21.15f || me.Riding || me.State.Value == Fate.Safe || Sight.Out; }`],
[`if (q.z > -20.5f) inn++;`,`if (Inside(q)) inn++;`],[`foreach (var p in all) if (p.transform.position.z <= -20.5f) p.ServerMove(`,`foreach (var p in all) if (!Inside(p.transform.position)) p.ServerMove(`],
[`        void Jump() {`,`        /// <summary>Past the yard, in the building or on the grounds behind it. The hidden path does not count yet.</summary>
        public static bool Inside(Vector3 p) { var r = Map.At(p); return r != null && r.name != "Yard"; }
        void Jump() {`],
]);
// built with the map
edit('Editor/Art.cs',[
[`r.renderingLayerMask = b.room >= 0 ? Map.Layer(b.room) : 1u;`,`if (p.Key.Item3 != 3) saved.Add((r, b.room)); r.renderingLayerMask = b.room >= 0 ? Map.Layer(b.room) : 1u;`],
[`public static void Save(string name, Transform parent, bool light = true)
        {`,`/// <summary>What the last map was joined into: every piece and its room.</summary>
        public static readonly List<(MeshRenderer draw, int room)> saved = new List<(MeshRenderer, int)>();
        public static void Save(string name, Transform parent, bool light = true)
        {`]]);
fs.writeFileSync(d+'Editor/Works.Sight.cs',`using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Tells the game which pieces belong to which room and through which openings one room is seen from another.</summary>
    public static partial class Works
    {
        public static void Sights(List<(MeshRenderer draw, int room)> pieces)
        {
            var s = Art.level.gameObject.AddComponent<Sight>(); int n = Map.rooms.Max(r => r.index) + 1; s.rooms = Enumerable.Range(0, n).Select(i => new Sight.Part { draw = pieces.Where(p => p.room == i && p.draw != null).Select(p => (Renderer)p.draw).ToArray() }).ToArray();
            var doors = Object.FindObjectsByType<Door>(FindObjectsInactive.Include); int Room(Vector3 p) { var r = Map.At(p); return r == null || r.open && r.name != "Yard" ? 0 : r.index; } var list = new List<Sight.Portal>();
            void Add(int a, int b, Vector3 at, Vector3 right, Vector3 up, int kind, Door d = null) { if (a == b) return; list.Add(new Sight.Portal { a = a, b = b, at = at, right = right, up = up, kind = kind, door = d }); }
            foreach (var g in Shell.gaps)
            {
                if (g.kind == "mouth") continue; var c = g.Center; var out_ = g.alongX ? Vector3.forward : Vector3.right; var right = g.alongX ? Vector3.right : Vector3.forward; var knee = c + Vector3.up * 0.3f; Door d = doors.Where(q => (q.transform.position - c).magnitude < 1.4f).OrderBy(q => (q.transform.position - c).magnitude).FirstOrDefault(); bool leaf = g.kind == "door" || g.kind == "staff"; if (leaf && d == null) Debug.LogWarning("[MonsterSuit] no door in the opening at " + c);
                Add(Room(knee - out_ * 0.5f), Room(knee + out_ * 0.5f), c + Vector3.up * g.h / 2, right * (g.w / 2 + 0.05f), Vector3.up * (g.h / 2 + 0.05f), leaf ? 1 : g.kind == "shutter" ? 2 : 0, d);
            }
            int I(string name) => Map.Get(name).index; Add(I("Hall"), I("Throat"), new Vector3(0, 0, 5f), Vector3.right * 0.95f, Vector3.forward * 1.2f, 0); Add(I("Machines"), I("Throat"), new Vector3(0, -2f, 38), Vector3.right * 0.95f, Vector3.up * 0.95f, 0);
            Add(I("Stage"), I("Machines"), new Vector3(0, 0.6f, 46), Vector3.right * 1.25f, Vector3.forward * 1.25f, 3); Add(I("Backstage"), I("Cellar"), new Vector3(13, 0, 35.2f), Vector3.right * 0.9f, Vector3.forward * 2.65f, 0);
            s.portals = list.ToArray(); s.shutter = Object.FindAnyObjectByType<ExitOrder>(FindObjectsInactive.Include); s.lift = Object.FindAnyObjectByType<Lift>(FindObjectsInactive.Include); Debug.Log("[MonsterSuit] sight: " + s.rooms.Sum(r => r.draw.Length) + " pieces in rooms, " + pieces.Count(p => p.room <= 0) + " in none, " + list.Count + " openings");
        }
    }
}
`);
edit('Editor/Factory.cs',[
[`Say("rooms and furniture"); Art.Save("Costume Works", Art.level);`,`Say("rooms and furniture"); Art.saved.Clear(); Art.Save("Costume Works", Art.level); var pieces = Art.saved.ToList();`],
[`Works.Build(); Say("doors, items and people");`,`Works.Build(); Works.Sights(pieces); Say("doors, items and people");`],
]);
// corrections of the grounds
edit('Editor/Art.Shapes.cs',[[`b.tri.AddRange(inside ? new[] { p, p + w, p + 1, p + 1, p + w, p + w + 1 } : new[] { p, p + 1, p + w, p + 1, p + w + 1, p + w });`,`b.tri.AddRange(inside ? new[] { p, p + 1, p + w, p + 1, p + w + 1, p + w } : new[] { p, p + w, p + 1, p + 1, p + w, p + w + 1 });`]]);
edit('Editor/Shell.cs',[[`Z("door", 12, 44, 1.2f, 2.1f, -3)`,`Z("door", 12, 44, 1.2f, 2.2f, -3)`]]);
edit('Editor/Furnish.cs',[[`new[] { -14.05f, -13.2f, -11.4f, -10.5f }[k], 0.35f, -10.1f, D(-12, 12)`,`new[] { -14.15f, -13.15f, -11.4f, -10.4f }[k], 0.35f, -10.1f, D(-6, 6)`]]);
edit('Editor/Furnish.Show.cs',[
[`var d = (aim - at).normalized; Lathe("black", at - d * 0.26f`,`var d = (aim - at).normalized; up = (Art.Over(at.x, at.z, at.y + 0.15f, at.y + 3f) ?? at.y + up) - at.y + 0.02f; Lathe("black", at - d * 0.26f`],
[`Red(-11.85f, 6.3f, 30.6f, 90, 6);`,`Red(-11.85f, 6.2f, 29.6f, 90, 6);`],
]);
edit('Editor/Grounds.cs',[
[`static Bounds Set(string n, float x, float z, float yaw = 0, float y = 0, float size = 1, bool solid = true) {`,`static Bounds Set(string n, float x, float z, float yaw = 0, float y = 0, float size = 1, bool solid = true) { if (y == 0) y = On(x, z);`],
[`static float S(float a, float b, float x)`,`/// <summary>The ground there, a hair deeper so nothing hovers.</summary>
        static float On(float x, float z) => z < -36 ? 0 : Level(x, z, z < Bank) - 0.004f;
        static float S(float a, float b, float x)`],
[`y = -0.03f - 0.05f * Mathf.PerlinNoise(`,`y = -0.018f - 0.014f * Mathf.PerlinNoise(`],
[`V(-22.29f`,`V(-22.262f`,0],
[`("Laundry", -22.29f, 18f, 270f), ("Theater", -12.29f, 36.5f, 270f), ("Backstage", 22.29f, 43.4f, 90f), ("Heads", 26.29f, 19f, 90f)`,`("Laundry", -22.262f, 18f, 270f), ("Theater", -12.262f, 36.5f, 270f), ("Backstage", 22.262f, 43.4f, 90f), ("Heads", 26.262f, 19f, 90f)`],
[`Outer(old, true, 9, 1, -22.2f, 12, 4.2f, up, false);`,`Outer(old, true, 9, 1, -22.2f, -15.2f, 4.2f, up, false); Outer(old, true, 9, 1, -15.2f, -11.9f, 7.3f, up, false); Outer(old, true, 9, 1, -11.9f, 12, 5f, up, false);`],
[`Outer(red, false, -12, -1, 27.2f, 49.25f, 0, tall, true, (35, 1.2f, 0, 2.2f));`,`Outer(red, false, -12, -1, 32.2f, 49.25f, 0, tall, true, (35, 1.3f, 0, 2.25f)); Outer(red, false, -12, -1, 27.2f, 32.2f, 0, 3.86f, false); Outer(red, false, -12, -1, 27.2f, 32.2f, 7.3f, tall, false);`],
[`(16.5f, 1.2f, 0, 2.2f)`,`(16.5f, 1.3f, 0, 2.25f)`],[`(45.5f, 2.4f, 0, 3.2f)`,`(45.5f, 1.3f, 0, 2.25f)`],[`(17.5f, 1.2f, 0, 2.2f)`,`(17.5f, 1.3f, 0, 2.25f)`],[`Door(22.27f, 3.75f, 45.5f, 90, Lamp.Kind.Emergency);`,`Door(22.27f, 2.75f, 45.5f, 90, Lamp.Kind.Emergency);`],
[`(V(-22.1f, 2, 6), V(0.4f, 5, 6)), (V(-23.2f, 2, -4), V(2.6f, 7, 14)), (V(26.2f, 2, -2), V(0.5f, 5, 30)), (V(27, 2, -10), V(2.4f, 5, 14.6f))`,`(V(-22.25f, 2, 6), V(0.3f, 5, 6)), (V(-23.3f, 2, -4), V(2.4f, 7, 14)), (V(26.27f, 2, -2), V(0.4f, 5, 30)), (V(27.1f, 2, -10), V(2f, 5, 14.6f))`],
[`for (int i = 0; i < 6; i++) Beam("board", V(x + way * (1.6f + i * 0.62f), 0.02f - i * i * 0.022f, 55 + (i % 3 - 1) * 0.3f), V(0.5f, 0.07f, 6.6f - i * 0.6f), Quaternion.Euler(0, i * 5 - 9, way * i * -2.4f)); }`,`for (int i = 0; i < 6; i++) Beam("board", V(x + way * (1.6f + i * 0.62f), 0.03f - i * 0.02f, 55 + (i % 3 - 1) * 0.3f), V(0.5f, 0.07f, 7.4f - i * 0.3f), Quaternion.Euler(0, i * 3 - 7, 0)); foreach (var z in new[] { 52.8f, 57.2f }) Beam("rust", V(x + way * 3.2f, -0.1f, z), V(4.6f, 0.16f, 0.14f)); }`],
[`Put("concrete_road_barrier", V(x, Level(x, z, false), z), 90 + z * 7 % 9)`,`Put("concrete_road_barrier", V(x, On(x, z), z), 90 + z * 7 % 9)`],
[`V(x + a, 5.05f, 69 + s)`,`V(x + a, 5.03f, 69 + s)`],
[`var hook = c + turn * V(0, 0, 7.4f);`,`var hook = c + turn * V(0, 0, 7.4f); Beam("iron", hook + V(0, 11, 0), V(0.96f, 0.16f, 0.3f), turn);`],
[`Container(V(-44.6f, 0, 12), 3, "band green");`,`Container(V(-44.6f, On(-44.6f, 12), 12), 3, "band green");`],[`Container(V(-43.8f, 0, 45.6f), 84, "rust");`,`Container(V(-43.8f, On(-43.8f, 45.6f), 45.6f), 84, "rust");`],[`Container(V(51.4f, 0, 24), 2, "band red");`,`Container(V(51.4f, On(51.4f, 24), 24), 2, "band red");`],
[`Beam("board", V(x, 1, z) + q * V(a, 0, b), V(0.08f, 2, 0.08f), q);`,`Beam("board", V(x, 0.95f, z) + q * V(a, 0, b), V(0.08f, 2.1f, 0.08f), q);`],
[`Mascot(kd, V(x, s * 0.42f, z),`,`Mascot(kd, V(x, s * 0.42f - 0.05f, z),`],
[`var c = V(38, 0, 33);`,`var c = V(38, On(38, 33), 33);`],[`var c = V(45, 0, 15);`,`var c = V(45, On(45, 15), 15);`],[`var c = V(32, 0, 12);`,`var c = V(32, On(32, 12), 12);`],[`var c = V(47.4f, 0, 45);`,`var c = V(47.4f, On(47.4f, 45), 45);`],[`var c = V(33.6f, 0, 47.4f);`,`var c = V(33.6f, On(33.6f, 47.4f), 47.4f);`],
[`Vector3 P(float x, float y, float z) => c + q * V(x, y, z); bool Hole(`,`Vector3 P(float x, float y, float z) => c + q * V(x, y > 1 ? y - 0.3f : y, z); bool Hole(`],
[`for (int i = 0; i < 3; i++) Put("plastic_monobloc_chair_01", c + q * V(-0.4f + i * 0.4f, 0.86f, -1.5f + i * 1.4f), 82 + i * 30, 1);`,`for (int i = 0; i < 3; i++) Block("Chair", Put("plastic_monobloc_chair_01", c + q * V(-0.4f + i * 0.4f, 0.86f, -1.5f + i * 1.4f), 82 + i * 30, 1).center, V(0.5f, 0.8f, 0.5f));`],
]);
edit('Editor/Check.cs',[[`("^WALL .*Works/Stage lift/", "the lift goes through the stage floor"),`,`("^WALL .*Works/Stage lift/", "the lift goes through the stage floor"), ("^FLOAT .*Stage lift/Deck", "the deck has a hand of air around it"), ("^CUT .*SuitGoat_Hung in beam board at \\\\(-38", "Gerald hangs on his cross"), ("^SIZE Sheet_1 .*47.40", "a large cloth over a parade float"),`]]);
