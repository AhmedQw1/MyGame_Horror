using System;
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
        /// <summary>One opening between two rooms. Zero is the open air. Kind: 0 always open, 1 a door, 2 the big shutter, 3 the hole of the stage lift.</summary>
        [Serializable] public class Portal { public int a, b, kind; public Vector3 at, right, up; public Door door; }
        /// <summary>Everything that never moves, and for each piece the rooms its front looks into. No bit means it is always drawn.</summary>
        public Renderer[] pieces; public uint[] faces; public Portal[] portals; public ExitOrder shutter; public Lift lift;

        public static Sight Instance { get; private set; }
        /// <summary>The rooms on screen, one bit each. Bit 0 is the open air.</summary>
        public static uint Seen { get; private set; } = uint.MaxValue;
        /// <summary>Off for pictures and comparisons: then everything is drawn.</summary>
        public static bool off;
        /// <summary>For the test: every piece is drawn, but the lamps stay as they are.</summary>
        public static bool drawAll;
        /// <summary>For the test: rooms are left out as always, but nothing because it is far away or behind the building.</summary>
        public static bool plain;
        /// <summary>Nothing may be left out under the sky now.</summary>
        public static bool All => off || drawAll || plain;
        static float outUntil;
        /// <summary>True while a bit of the open air is on screen, and for a moment after.</summary>
        public static bool Out => Instance == null || Time.unscaledTime < outUntil;
        /// <summary>Under a roof.</summary>
        public static bool Roof(Vector3 p) { var r = Map.At(p); return r != null && !r.open; }

        class Thing { public Renderer r; public uint where, also; public bool hidden; }
        readonly List<Thing> things = new List<Thing>(); readonly List<(Lamp lamp, uint bit)> lamps = new List<(Lamp, uint)>(); readonly List<(DecalProjector decal, uint bit)> marks = new List<(DecalProjector, uint)>();
        List<int>[] ways; int turn, visits; bool through; int[] airy; sbyte[] band; Vector3[] mid, half; bool[] masked; Vector3 asked = Vector3.one * 9999f; bool blocks; uint now, before = uint.MaxValue, lit = uint.MaxValue; Matrix4x4 view; Vector3 eye; readonly Vector4[] corner = new Vector4[4];
        const int Slices = 8; const float Close = 0.75f;

        static uint Bit(Vector3 p) { var r = Map.At(p); return r == null || r.open ? 1u : 1u << r.index; }

        void Awake()
        {
            Instance = this; ways = new List<int>[32]; for (int i = 0; i < 32; i++) ways[i] = new List<int>(); for (int i = 0; i < portals.Length; i++) { ways[portals[i].a].Add(i); ways[portals[i].b].Add(i); }
            var mine = new HashSet<Renderer>(); foreach (var r in pieces) if (r != null) mine.Add(r); var air = OpenAir.Find();
            // Pieces that only stand under the sky can be hidden by the building.
            masked = new bool[pieces.Length]; var sky = new List<int>(); for (int i = 0; i < pieces.Length; i++) if (faces[i] == 1u && pieces[i] != null) sky.Add(i); airy = sky.ToArray(); mid = new Vector3[airy.Length]; half = new Vector3[airy.Length]; band = new sbyte[airy.Length];
            var twice = new HashSet<string>(); foreach (int i in airy) { var m = pieces[i].sharedMaterial; if (m != null && m.name.EndsWith(" far")) twice.Add(m.name.Substring(0, m.name.Length - 4)); }
            for (int i = 0; i < airy.Length; i++) { var b = pieces[airy[i]].bounds; mid[i] = b.center; half[i] = b.extents; string look = pieces[airy[i]].sharedMaterial != null ? pieces[airy[i]].sharedMaterial.name : ""; band[i] = look.EndsWith(" far") ? (sbyte)1 : twice.Contains(look) ? (sbyte)-1 : (sbyte)0; }
            uint deck = 1u << Map.Get("Stage").index | 1u << Map.Get("Machines").index; // the deck of the lift is the ceiling of one room and the floor of the other
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                if (air != null && root == air.gameObject || root.name == "Menu") continue;
                foreach (var r in root.GetComponentsInChildren<Renderer>(true)) if (!mine.Contains(r) && !r.transform.IsChildOf(transform)) { uint also = lift != null && r.transform.IsChildOf(lift.deck) ? deck : 0u; things.Add(new Thing { r = r, also = also, where = Where(r) | also }); }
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

        /// <summary>For the test: it asks by itself, for every direction it looks.</summary>
        public static bool byHand;
        void LateUpdate() { var cam = Camera.main; if (cam != null && !byHand) From(cam); }
        public static void Look(Camera cam) { if (Instance != null) Instance.From(cam); }
#if VOLUMETRIC_FOG
        UniversalAdditionalLightData moon; float mist = -1; Vector3 mistAt;
        /// <summary>How much moon the mist gets. Inside, the roof is not drawn and throws no shadow, so the moon shone into the mist of every closed room: washed out toward the moon, clear the other way. Under roof windows a little of it stays.</summary>
        void Mist(Vector3 p)
        {
            if (moon == null) { var sun = RenderSettings.sun; if (sun == null || !sun.TryGetComponent(out moon)) return; }
            var r = Map.At(p); float want = r == null || r.open ? 1f : 0f; if (want == 0) foreach (var q in Map.Skylights) if (q.Item1 == r.name) want = 0.3f;
            mist = mist < 0 || (p - mistAt).sqrMagnitude > 9f ? want : Mathf.MoveTowards(mist, want, Time.unscaledDeltaTime * 1.5f); mistAt = p; moon.volumetricMultiplier = mist;
        }
#endif
        void From(Camera cam)
        {
#if VOLUMETRIC_FOG
            Mist(cam.transform.position);
#endif
            now = 0; visits = 0; through = false;
            if (off) now = uint.MaxValue;
            else
            {
                eye = cam.transform.position; view = GL.GetGPUProjectionMatrix(cam.projectionMatrix, false) * cam.worldToCameraMatrix; var r = Map.At(eye); int from = r == null || r.open ? 0 : r.index;
                Visit(from, new Vector4(-1, -1, 1, 1), 0, 0, from, -1);
            }
            Behind.From(cam.transform.position, !All && !through && !Roof(cam.transform.position));
            if ((now & 1) != 0) { outUntil = Time.unscaledTime + 1.5f; if (!off && !byHand && !OpenAir.On) OpenAir.Show(true); /* in the same moment, or the first look through a door would show nothing */ } Seen = now; uint draw = drawAll ? uint.MaxValue : now; bool changed = draw != before;
            if (now != lit) { lit = now; foreach (var (l, bit) in lamps) if (l != null) { bool hide = (bit & now) == 0; if (hide != l.hidden) { l.hidden = hide; if (l.isActiveAndEnabled) l.Burn(); } } }
            if (changed)
            {
                for (int i = 0; i < pieces.Length; i++) { uint f = faces[i]; if (f == 0) continue; bool show = (f & draw) != 0; if (show == ((f & before) != 0) && before != uint.MaxValue) continue; if (pieces[i] != null) pieces[i].forceRenderingOff = !show || masked[i]; }
                foreach (var (m, bit) in marks) if (m != null) { bool show = (bit & draw) != 0; if (m.enabled != show) m.enabled = show; } before = draw;
            }
            turn = (turn + 1) % Slices; bool jump = byHand || (eye - asked).sqrMagnitude > 9f || blocks != Behind.On; asked = eye; blocks = Behind.On; bool air = (draw & 1) != 0;
            for (int k = jump ? 0 : turn % 4; k < airy.Length; k += jump ? 1 : 4) { int i = airy[k]; bool hide = Behind.Hides(mid[k], half[k], 2f) || band[k] != 0 && band[k] > 0 == Near(mid[k], half[k], masked[i]); if (hide == masked[i]) continue; masked[i] = hide; if (pieces[i] != null) pieces[i].forceRenderingOff = hide || !air; }
            for (int i = things.Count - 1; i >= 0; i--)
            {
                var t = things[i]; bool look = i % Slices == turn; if (!look && !changed && !jump) continue; if (t.r == null) { things.RemoveAt(i); continue; } if (look) { t.where = Where(t.r) | t.also; uint m = t.r.renderingLayerMask; if (m == 1u || m == Map.Outdoors) { uint want = (t.where & 1) != 0 ? Map.Outdoors : 1u; if (m != want) t.r.renderingLayerMask = want; } var probes = (t.where & 1) != 0 ? UnityEngine.Rendering.LightProbeUsage.Off : UnityEngine.Rendering.LightProbeUsage.BlendProbes; if (t.r.lightProbeUsage != probes) t.r.lightProbeUsage = probes; } bool hide = (t.where & draw) == 0; if (!hide && t.where == 1u && Behind.On) { var b = t.r.bounds; hide = Behind.Hides(b.center, b.extents, 3.5f); } if (hide != t.hidden) { t.hidden = hide; t.r.forceRenderingOff = hide; }
            }
        }

        /// <summary>The heads in the scrapyard exist twice: with every tooth for whoever walks between them, and simple for whoever looks over the wall from the street.</summary>
        bool Near(Vector3 m, Vector3 h, bool gone) { var d = eye - m; float x = Mathf.Max(0, Mathf.Abs(d.x) - h.x), z = Mathf.Max(0, Mathf.Abs(d.z) - h.z); return x * x + z * z < 38f * 38f; }

        bool Open(Portal p) => p.kind == 1 ? p.door == null || !p.door.Tight : p.kind == 2 ? shutter == null || shutter.Rise > 0.004f : p.kind != 3 || lift == null || !lift.Flush;

        void Visit(int room, Vector4 left, uint path, int depth, int start, int via)
        {
            now |= 1u << room; if (depth > 10 || ++visits > 400) return; if (room == 26 && start != 26) return; /* the pipe bends, nobody sees through it */ path |= 1u << room;
            // From far down the street an open door is a few points on the screen. The first room behind it is enough then.
            if (start == 0 && depth > 0 && (left.z - left.x) * (left.w - left.y) < 0.004f && !All) return;
            foreach (int i in ways[room])
            {
                var p = portals[i]; int to = p.a == room ? p.b : p.a; if (to == 0 && start == 0 && depth > 0 && i != via && Open(p)) through = true; if ((path >> to & 1) != 0 || !Open(p)) continue;
                var d = eye - p.at; float w = p.right.magnitude, h = p.up.magnitude, x = Mathf.Max(0, Mathf.Abs(Vector3.Dot(d, p.right) / w) - w), y = Mathf.Max(0, Mathf.Abs(Vector3.Dot(d, p.up) / h) - h), z = Vector3.Dot(d, Vector3.Cross(p.right, p.up)) / (w * h);
                if (x * x + y * y + z * z < Close * Close) { Visit(to, left, path, depth + 1, start, i); continue; }
                if (On(p, out var box)) { box = new Vector4(Mathf.Max(box.x, left.x), Mathf.Max(box.y, left.y), Mathf.Min(box.z, left.z), Mathf.Min(box.w, left.w)); if (box.x < box.z && box.y < box.w) Visit(to, box, path, depth + 1, start, i); }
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
