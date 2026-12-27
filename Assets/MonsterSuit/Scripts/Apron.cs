using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The part of a leather apron that hangs below the waist. A net of knots carries it: every knot wants to hang where the apron was made to hang, comes a little
    /// late when the body moves, and never gets behind the front of a leg. Without it a leg that swings forward comes through the leather.
    /// It is worked out on every computer by itself, because nobody has to agree about a piece of cloth.
    /// </summary>
    public class Apron
    {
        const int Cols = 9, Rows = 9, All = Cols * Rows; const float Gap = 0.022f;
        /// <summary>How much of a movement the leather misses at first. That is what one sees swing.</summary>
        const float Late = 0.42f;
        /// <summary>Where the net begins, above the hips: a thigh that is lifted pushes the leather up to there.</summary>
        const float Up = 0.1f;
        /// <summary>How much of the places where the made apron touches a leg may stay, and how much looser the leather hangs when he is down on his knees.</summary>
        const float Give = 0.4f, Loose = 0.5f;

        readonly SkinnedMeshRenderer skin; readonly Transform root, hips; readonly Mesh mesh; readonly Matrix4x4 rig; readonly Transform[] knots = new Transform[All]; readonly Transform[] joints = new Transform[6]; readonly List<(int joint, Vector3 local)> toes = new List<(int, Vector3)>();
        readonly (Transform bone, Matrix4x4 rig, float share)[] tie; readonly Vector3[] sewn = new Vector3[Cols], rest = new Vector3[All], lie = new Vector3[All]; readonly Quaternion[] flat = new Quaternion[All];
        // His own room: x to his right, y up, z to the front. The knots live in it, so running through the factory is nothing but a small wind to them.
        NativeArray<float3> p, v, aim, made, old, legs; NativeArray<float> thick, spare; Vector3 was; float turned, high, broad; bool awake;

        /// <summary>For the tests: work even if no camera looks, and how far the lower edge is from where it would hang in still air.</summary>
        public static bool Always; public float Swing { get; private set; } public float Quick { get; private set; }

        /// <summary>Gives a character with an apron its net. Everybody else gets nothing.</summary>
        public static Apron Find(Animator body)
        {
            if (!body.isHuman) return null;
            foreach (var r in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                int part = Array.FindIndex(r.sharedMaterials, m => m != null && m.name.StartsWith("HushApron")); if (part < 0 || r.sharedMesh == null || !r.sharedMesh.isReadable) continue;
                var need = new[] { HumanBodyBones.Hips, HumanBodyBones.Head, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot }; var at = new int[need.Length]; bool all = true;
                for (int i = 0; i < need.Length; i++) { at[i] = Array.IndexOf(r.bones, body.GetBoneTransform(need[i])); all &= at[i] >= 0; } if (all) return new Apron(body.transform, r, part, at);
            }
            return null;
        }

        Apron(Transform root, SkinnedMeshRenderer skin, int part, int[] at)
        {
            this.root = root; this.skin = skin; var bones = skin.bones; hips = bones[at[0]]; mesh = UnityEngine.Object.Instantiate(skin.sharedMesh); mesh.name = "Body with apron"; var bind = mesh.bindposes; var points = mesh.vertices; var weights = mesh.boneWeights;
            // The model as he stands, in meters, no matter how it was saved.
            Vector3 Joint(int k) => bind[at[k]].inverse.MultiplyPoint3x4(Vector3.zero); Vector3 right = (Joint(3) - Joint(2)).normalized, up = Joint(1) - Joint(0); up = (up - right * Vector3.Dot(up, right)).normalized; var ahead = Vector3.Cross(right, up); float scale = (hips.localToWorldMatrix * bind[at[0]]).MultiplyVector(right).magnitude;
            var body = Matrix4x4.identity; body.SetRow(0, right * scale); body.SetRow(1, up * scale); body.SetRow(2, ahead * scale); rig = bind[at[0]] * body.inverse;

            var mine = new HashSet<int>(mesh.GetTriangles(part)); float hip = body.MultiplyPoint3x4(Joint(0)).y - 0.02f, top = hip + Up, low = top, back = 9f; high = hip - Mathf.Min(body.MultiplyPoint3x4(Joint(6)).y, body.MultiplyPoint3x4(Joint(7)).y) + 0.09f; foreach (int i in mine) { var q = body.MultiplyPoint3x4(points[i]); if (q.y > top) continue; low = Mathf.Min(low, q.y); back = Mathf.Min(back, q.z); }
            back -= 0.02f; float wide = 0; foreach (int i in mine) { var q = body.MultiplyPoint3x4(points[i]); if (q.y <= top) wide = Mathf.Max(wide, Mathf.Abs(Mathf.Atan2(q.x, q.z - back))); }
            Vector2 Place(Vector3 q) => new Vector2((Mathf.Atan2(q.x, q.z - back) / wide * 0.5f + 0.5f) * (Cols - 1), (top - q.y) / (top - low) * (Rows - 1));
            var sum = new float[All];
            foreach (int i in mine)
            {
                var q = body.MultiplyPoint3x4(points[i]); if (q.y > top + 0.08f) continue; var k = Place(q); int c0 = Mathf.RoundToInt(k.x), r0 = Mathf.RoundToInt(k.y);
                for (int r = Mathf.Max(0, r0 - 2); r <= Mathf.Min(Rows - 1, r0 + 2); r++) for (int c = Mathf.Max(0, c0 - 2); c <= Mathf.Min(Cols - 1, c0 + 2); c++) { float w = Mathf.Exp(-11f * ((k.x - c) * (k.x - c) + (k.y - r) * (k.y - r))) + 1e-9f; rest[r * Cols + c] += q * w; sum[r * Cols + c] += w; }
            }
            for (int n = 0; n < All; n++) { rest[n] /= Mathf.Max(sum[n], 1e-12f); rest[n].y = top - n / Cols * (top - low) / (Rows - 1); }

            // The upper row is sewn to the body, so it goes where the body goes at that place.
            tie = new (Transform, Matrix4x4, float)[Cols * 2]; for (int n = 0; n < Cols; n++) { int near = mine.OrderBy(i => (body.MultiplyPoint3x4(points[i]) - rest[n]).sqrMagnitude).First(); var (a, b, k) = Two(weights[near]); tie[n * 2] = (bones[a], bind[a] * body.inverse, k); tie[n * 2 + 1] = (bones[b], bind[b] * body.inverse, 1 - k); }
            // Every knot is a bone of the leather.
            var holder = new GameObject("Apron").transform; holder.SetParent(root, false); var s = root.lossyScale; holder.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z); int first = bones.Length; Array.Resize(ref bones, first + All - Cols); Array.Resize(ref bind, bones.Length);
            for (int n = 0; n < All; n++) { flat[n] = Quaternion.Inverse(Lie(rest, n)); if (n < Cols) continue; var t = new GameObject("Knot").transform; t.SetParent(holder, false); knots[n] = bones[first + n - Cols] = t; bind[first + n - Cols] = Matrix4x4.Translate(-rest[n]) * body; }
            foreach (int i in mine)
            {
                var q = body.MultiplyPoint3x4(points[i]); if (q.y > top) continue; var k = Place(q); int c = Mathf.Clamp((int)k.x, 0, Cols - 2), r = Mathf.Clamp((int)k.y, 0, Rows - 2); float x = Mathf.Clamp01(k.x - c), y = Mathf.Clamp01(k.y - r); int Bone(int row, int col) => first + (row - 1) * Cols + col; var (ta, tb, tk) = Two(weights[i]);
                var w = new[] { (r == 0 ? ta : Bone(r, c), r == 0 ? tk * (1 - y) : (1 - x) * (1 - y)), (r == 0 ? tb : Bone(r, c + 1), r == 0 ? (1 - tk) * (1 - y) : x * (1 - y)), (Bone(r + 1, c), (1 - x) * y), (Bone(r + 1, c + 1), x * y) }; Array.Sort(w, (a, b) => b.Item2.CompareTo(a.Item2));
                weights[i] = new BoneWeight { boneIndex0 = w[0].Item1, weight0 = w[0].Item2, boneIndex1 = w[1].Item1, weight1 = w[1].Item2, boneIndex2 = w[2].Item1, weight2 = w[2].Item2, boneIndex3 = w[3].Item1, weight3 = w[3].Item2 };
            }

            // How thick his legs are in front, measured on the body itself: nine places on each thigh, nine on each calf.
            thick = new NativeArray<float>(36, Allocator.Persistent); for (int j = 0; j < 6; j++) joints[j] = bones[at[2 + j]];
            for (int l = 0; l < 4; l++)
            {
                int from = 2 + l, to = 4 + l; Vector3 a = body.MultiplyPoint3x4(Joint(from)), d = body.MultiplyPoint3x4(Joint(to)) - a; float len = d.magnitude; d /= len; var fat = new float[9]; Transform joint = bones[at[from]], next = bones[at[to]]; var part_ = new bool[bones.Length]; for (int i = 0; i < bones.Length; i++) part_[i] = bones[i] != null && bones[i].IsChildOf(joint) && !bones[i].IsChildOf(next); // The twist bones carry most of the calf.
                for (int i = 0; i < points.Length; i++) { if (!part_[weights[i].boneIndex0] || mine.Contains(i)) continue; var q = body.MultiplyPoint3x4(points[i]) - a; float t = Vector3.Dot(q, d); var o = q - d * t; float far = o.magnitude; if (o.z < far * -0.2f || far > 0.2f) continue; int k = Mathf.Clamp(Mathf.RoundToInt(t / len * 8), 0, 8); fat[k] = Mathf.Max(fat[k], far); }
                for (int k = 0; k < 9; k++) { float r = fat[k]; for (int e = 1; r <= 0 && e < 9; e++) r = Mathf.Max(k - e >= 0 ? fat[k - e] : 0, k + e < 9 ? fat[k + e] : 0); thick[l * 9 + k] = (r > 0 ? r : 0.08f) + (l > 1 ? 0.015f : 0f); }
            }
            foreach (int k in new[] { 6, 7 }) for (int i = 0; i < 3; i++) toes.Add((k - 2, bind[at[k]].MultiplyPoint3x4(body.inverse.MultiplyPoint3x4(body.MultiplyPoint3x4(Joint(k)) + new Vector3(0, -0.03f - 0.02f * i, 0.09f * i)))));

            p = new NativeArray<float3>(All, Allocator.Persistent); v = new NativeArray<float3>(All, Allocator.Persistent); aim = new NativeArray<float3>(All, Allocator.Persistent); made = new NativeArray<float3>(All, Allocator.Persistent); old = new NativeArray<float3>(All, Allocator.Persistent); legs = new NativeArray<float3>(12, Allocator.Persistent); for (int n = 0; n < All; n++) made[n] = rest[n];
            // As the apron was made it touches the legs here and there. That is meant to be, so nothing pushes there.
            spare = new NativeArray<float>(All, Allocator.Persistent); for (int j = 0; j < 6; j++) legs[j] = body.MultiplyPoint3x4(Joint(2 + j)); for (int k = 0; k < 6; k++) legs[6 + k] = legs[4 + k / 3] + new float3(0, -0.03f - 0.02f * (k % 3), 0.09f * (k % 3)); var hang = new Hang { made = made, legs = legs, thick = thick, spare = spare, wide = broad = Enumerable.Range(1, Rows - 1).Max(r => Mathf.Max(rest[r * Cols + Cols - 1].x, -rest[r * Cols].x)) }; for (int n = Cols; n < All; n++) { float lack = 0; for (int e = 0; e < 12; e++) { var q = made[n]; q.z += lack; if (math.lengthsq(hang.Way(q, 0)) < 1e-8f) break; lack += 0.01f; } spare[n] = Give * Mathf.Min(lack, Mathf.Lerp(0.09f, 0f, (n / Cols - 1) / 5f)); }
            mesh.boneWeights = weights; mesh.bindposes = bind; var box = skin.localBounds; skin.sharedMesh = mesh; skin.bones = bones; skin.quality = SkinQuality.Bone4; box.Expand(0.5f / Mathf.Max(0.001f, scale)); skin.localBounds = box;
        }
        public void Drop() { if (mesh != null) { if (Application.isPlaying) UnityEngine.Object.Destroy(mesh); else UnityEngine.Object.DestroyImmediate(mesh); } if (p.IsCreated) { p.Dispose(); v.Dispose(); aim.Dispose(); made.Dispose(); old.Dispose(); legs.Dispose(); thick.Dispose(); spare.Dispose(); } }

        /// <summary>The two bones that move a point most.</summary>
        static (int a, int b, float k) Two(BoneWeight w) { float all = w.weight0 + w.weight1; return all <= 0 ? (w.boneIndex0, w.boneIndex0, 1) : (w.boneIndex0, w.boneIndex1, w.weight0 / all); }

        /// <summary>How the leather lies at a knot.</summary>
        static Quaternion Lie(Vector3[] q, int n)
        {
            int c = n % Cols, r = n / Cols; var across = q[c < Cols - 1 ? n + 1 : n] - q[c > 0 ? n - 1 : n]; var up = q[r > 0 ? n - Cols : n] - q[r < Rows - 1 ? n + Cols : n]; var out_ = Vector3.Cross(across, up); return out_.sqrMagnitude < 1e-10f ? Quaternion.identity : Quaternion.LookRotation(out_, up);
        }

        /// <summary>Called when the body has its pose for this picture.</summary>
        public void Follow(float dt)
        {
            if (dt <= 0) return; if (!skin.enabled || !Always && !skin.isVisible) { awake = false; return; }
            for (int n = 0; n < Cols; n++) { var (ba, ma, ka) = tie[n * 2]; var (bb, mb, kb) = tie[n * 2 + 1]; sewn[n] = ba.TransformPoint(ma.MultiplyPoint3x4(rest[n])) * ka + bb.TransformPoint(mb.MultiplyPoint3x4(rest[n])) * kb; }
            var m = hips.localToWorldMatrix * rig; var front = Vector3.Cross(m.MultiplyVector(Vector3.right), Vector3.up); if (front.sqrMagnitude < 0.04f) front = root.forward; // Taken from his side, because when he bends down his front looks at the floor.
            float yaw = Mathf.Atan2(front.x, front.z) * Mathf.Rad2Deg; var middle = sewn[Cols / 2]; float hipHigh = m.MultiplyPoint3x4(rest[Cols / 2] + Vector3.down * Up).y; var look = Quaternion.Euler(0, yaw, 0); var home = Matrix4x4.TRS(middle, look, Vector3.one).inverse;
            float floor = root.position.y + 0.03f - middle.y; for (int n = 0; n < All; n++) aim[n] = n < Cols ? (float3)home.MultiplyPoint3x4(sewn[n]) : Hang.Fall(aim[n - Cols], made[n] - made[n - Cols], floor);
            for (int j = 0; j < 6; j++) legs[j] = home.MultiplyPoint3x4(joints[j].position); for (int k = 0; k < 6; k++) legs[6 + k] = home.MultiplyPoint3x4(joints[toes[k].joint].TransformPoint(toes[k].local));

            var gone = Quaternion.Inverse(look) * (middle - was); float round = Mathf.DeltaAngle(turned, yaw), h; int steps; bool fresh = !awake || gone.sqrMagnitude > 1f; awake = true; was = middle; turned = yaw;
            if (fresh) { for (int n = 0; n < All; n++) { p[n] = aim[n]; v[n] = 0; } steps = 12; h = 1f / 60f; } else { steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.0125f), 1, 4); h = Mathf.Min(dt, 0.05f) / steps; }
            new Hang { p = p, v = v, aim = aim, made = made, old = old, legs = legs, thick = thick, spare = spare, h = h, wide = broad, steps = steps, floor = floor, firm = Mathf.Lerp(1f, Mathf.InverseLerp(0.51f, 0.64f, (hipHigh - root.position.y) / high), Loose), // Down on his knees the legs stick out to all sides, and the leather simply hangs between them.
                wind = fresh ? float3.zero : (float3)gone * (-Late * Mathf.Min(1f, 2.2f * dt / Mathf.Max(1e-5f, gone.magnitude))), round = fresh ? 0 : math.radians(-round * Late) }.Run();
            float most = 0, quick = 0; for (int n = 0; n < All; n++) { if (!fresh) quick = Mathf.Max(quick, math.distance(lie[n], p[n])); lie[n] = p[n]; if (n >= All - Cols) most = Mathf.Max(most, math.distance(p[n], aim[n])); } Swing = most; Quick = quick;
            for (int n = Cols; n < All; n++) knots[n].SetPositionAndRotation(middle + look * lie[n], look * Lie(lie, n) * flat[n]);
        }

        /// <summary>For the test bench: what the net looks like around a place.</summary>
        public string Tell(Vector3 at)
        {
            var q = Quaternion.Inverse(Quaternion.Euler(0, turned, 0)) * (at - was); string s = "asks for " + q.ToString("0.00") + " legs"; for (int i = 0; i < 6; i++) s += " " + ((Vector3)legs[i]).ToString("0.00"); s += " thick"; for (int i = 0; i < 36; i++) s += " " + thick[i].ToString("0.00"); int c = 0; for (int i = 0; i < Cols; i++) if (Mathf.Abs(p[Cols * 8 + i].x - q.x) < Mathf.Abs(p[Cols * 8 + c].x - q.x)) c = i; foreach (int k in new[] { Mathf.Max(0, c - 1), c, Mathf.Min(Cols - 1, c + 1) }) { s += " | strip " + k; for (int r = 0; r < Rows; r++) s += " " + ((Vector3)p[r * Cols + k]).ToString("0.00"); } return s;
        }

        [BurstCompile]
        struct Hang : IJob
        {
            public NativeArray<float3> p, v, old; [ReadOnly] public NativeArray<float3> aim, made, legs; [ReadOnly] public NativeArray<float> thick, spare; public float h, floor, round, firm, wide; public int steps; public float3 wind;

            public void Execute()
            {
                math.sincos(round, out float sn, out float cs); for (int n = Cols; n < All; n++) { var q = p[n]; p[n] = new float3(q.x * cs + q.z * sn, q.y, q.z * cs - q.x * sn) + wind; } for (int i = 0; i < steps; i++) Step();
            }

            /// <summary>Straight down from the knot above. What is too long for that lies on the floor in front of him.</summary>
            public static float3 Fall(float3 from, float3 step, float floor)
            {
                var q = from + step; if (q.y >= floor) return q; float drop = math.min(0f, floor - from.y); q.y = from.y + drop; q.z = from.z + math.sqrt(math.max(0f, math.lengthsq(step.yz) - drop * drop)); return q;
            }

            void Step()
            {
                float calm = math.exp(-6.5f * h); ulong hit = 0, hit2 = 0;
                for (int n = 0; n < All; n++) { old[n] = p[n]; if (n < Cols) { p[n] = aim[n]; continue; } float r = n / Cols / (float)(Rows - 1); var below = Fall(p[n - Cols], made[n] - made[n - Cols], floor); v[n] = (v[n] + ((below - p[n]) * 110f + (aim[n] - p[n]) * math.lerp(80f, 12f, r)) * h) * calm; var q = p[n] + v[n] * h; q.x = aim[n].x + math.clamp(q.x - aim[n].x, -0.07f * r, 0.07f * r); p[n] = q; }
                // Leather is a sheet and not a bundle of ropes. A strip keeps its place in the width, and what one strip does its neighbours have to follow.
                for (int k = 0; k < 7; k++)
                {
                    for (int n = Cols; n < All; n++)
                    {
                        if (n % Cols == Cols - 1) continue; var d = p[n + 1].yz - p[n].yz - (made[n + 1].yz - made[n].yz); float far = math.length(d), may = 0.75f * math.abs(made[n + 1].x - made[n].x); if (far <= may) continue; d *= (far - may) / far;
                        float a = Hit(n, hit, hit2) ? 0.15f : 1f, b = Hit(n + 1, hit, hit2) ? 0.15f : 1f, all = a + b; var l = p[n]; l.yz += d * (a / all); p[n] = l; l = p[n + 1]; l.yz -= d * (b / all); p[n + 1] = l;
                    }
                    for (int n = Cols; n < All; n++) { var d = p[n].yz - p[n - Cols].yz; float far = math.length(d); if (far < 1e-5f) continue; d *= (far - math.distance(made[n].yz, made[n - Cols].yz)) / far; float up = n < Cols * 2 ? 0 : Hit(n - Cols, hit, hit2) ? 0.1f : 0.35f; var l = p[n]; l.yz -= d * (1 - up); p[n] = l; l = p[n - Cols]; l.yz += d * up; p[n - Cols] = l; }
                    for (int n = Cols; n < All - Cols; n++) { var l = p[n]; l.yz += ((p[n - Cols].yz + p[n + Cols].yz - made[n - Cols].yz - made[n + Cols].yz) * 0.5f + made[n].yz - l.yz) * 0.2f; p[n] = l; }
                    for (int n = Cols; n < All; n++) { int c = n % Cols; if (c == 0 || c == Cols - 1) continue; var l = p[n]; l.yz += ((p[n - 1].yz + p[n + 1].yz - made[n - 1].yz - made[n + 1].yz) * 0.5f + made[n].yz - l.yz) * 0.1f; p[n] = l; }
                    hit = hit2 = 0; for (int n = Cols; n < All; n++) if (Push(n, n)) { if (n < 64) hit |= 1ul << n; else hit2 |= 1ul << (n - 64); }
                    // The leather goes on a little past the last knot, and that strip may not end in a leg either.
                    for (int n = Cols; n < All; n += Cols) { Brim(n, n + 1); Brim(n + Cols - 1, n + Cols - 2); }
                    // Between two knots the leather is straight, and a knee is not.
                    if (k >= 5) for (int n = Cols; n < All; n++) { bool right = n % Cols < Cols - 1; if (right) Push(n, n + 1); Push(n, n - Cols); if (right) Push(n, n - Cols + 1); }
                }
                for (int n = Cols; n < All; n++)
                {
                    var q = p[n]; q.y = math.max(q.y, floor); q.z = math.max(q.z, aim[n % Cols].z + made[n].z - made[n % Cols].z - 0.04f - 0.14f * firm); p[n] = q; var fast = (q - old[n]) / h; if (Hit(n, hit, hit2)) fast = math.lerp(v[n], fast, 0.12f); // A leg lifts the leather, it does not kick it away.
                    float quick = math.length(fast); v[n] = quick > 2.6f ? fast * (2.6f / quick) : fast;
                }
            }
            static bool Hit(int n, ulong hit, ulong hit2) => ((n < 64 ? hit >> n : hit2 >> (n - 64)) & 1) != 0;

            void Brim(int n, int inner) { var way = Way(p[n] + (p[n] - p[inner]) * 0.7f, 0) * firm * (n / Cols == 1 ? 0.5f : 1f); if (math.lengthsq(way) > 1e-10f) p[n] += way; }

            bool Push(int a, int b)
            {
                var way = a == b ? Way(p[a], spare[a]) : Way((p[a] + p[b]) * 0.5f, (spare[a] + spare[b]) * 0.5f); int row = math.max(a, b) / Cols; way *= firm * (row == 1 ? 0.5f : row == 2 ? 0.9f : 1f); // At the waist the leather is tied to him.
                if (math.lengthsq(way) < 1e-10f) return false; if (a == b || b < Cols) { p[a] += b < Cols ? way * 1.5f : way; return true; } p[a] += way; p[b] += way; return true;
            }
            /// <summary>The way out of both legs and both feet.</summary>
            public float3 Way(float3 q, float give)
            {
                var way = Out(q, 0, give); way += Out(q + way, 1, give); q += way; float lack = 0; for (int i = 6; i < 12; i++) { var t = legs[i]; if (t.z + 0.055f + Gap - q.z <= lack) continue; lack = math.max(lack, t.z + Bulge(math.length(q.xy - t.xy), 0.055f) + Gap - q.z); } way.z += lack; return way;
            }

            /// <summary>The front of something round, seen from the front. Beside it the leather falls off like a tent, so that nothing jumps.</summary>
            static float Bulge(float side, float r) => side < r * 0.832f ? math.sqrt(r * r - side * side) : 0.555f * r - 1.5f * (side - 0.832f * r);

            /// <summary>
            /// The shortest way to the front of a leg. Seen from the side a leg is a bent line from the hip over the knee to the foot, and the leather belongs on the front of
            /// that line: in front of a leg that stands, but on top of a thigh that is lifted.
            /// </summary>
            float3 Out(float3 q, int leg, float give)
            {
                float3 hip = legs[leg], knee = legs[2 + leg], foot = legs[4 + leg]; var top = hip + new float3(0, 0.6f, 0); var end = foot + math.normalizesafe(foot - knee) * 0.7f; float best = 1e9f, where = 0; int part = 0; float2 near = default; float3 a = top, b = hip; var qs = new float2(q.y, q.z);
                for (int s = 0; s < 4; s++)
                {
                    if (s == 1) { a = hip; b = knee; } else if (s == 2) { a = knee; b = foot; } else if (s == 3) { a = foot; b = end; }
                    float2 o = new float2(a.y, a.z), d = new float2(b.y, b.z) - o; float t = math.saturate(math.dot(qs - o, d) / math.max(1e-6f, math.lengthsq(d))); var c = o + d * t; float far = math.distance(qs, c); if (far < best - 1e-5f) { best = far; part = s; where = t; near = c; }
                }
                float2 Normal(int s) { float3 u = s == 0 ? top : s == 1 ? hip : s == 2 ? knee : foot, w = s == 0 ? hip : s == 1 ? knee : s == 2 ? foot : end; return math.normalizesafe(new float2(w.z - u.z, u.y - w.y)); }
                var n = Normal(part); if (where >= 1f && part < 3) n = math.normalizesafe(n + Normal(part + 1), n); else if (where <= 0f && part > 0) n = math.normalizesafe(n + Normal(part - 1), n);
                float sign = math.dot(qs - near, n) >= 0 ? 1f : -1f, r, x; if (part == 0) { x = hip.x; r = thick[leg * 9]; } else if (part == 3) { x = foot.x; r = thick[(2 + leg) * 9 + 8]; } else { float k = where * 8; int i = math.min(7, (int)k), row = (part == 1 ? leg : 2 + leg) * 9; r = math.lerp(thick[row + i], thick[row + i + 1], k - i); x = part == 1 ? math.lerp(hip.x, knee.x, where) : math.lerp(knee.x, foot.x, where); }
                float edge = wide, past = math.abs(x) - edge; if (past > 0) x = math.sign(x) * (edge + math.max(0, past - 0.1f)); // A leg that swings a little past the edge still finds the edge in front of it.
                float lack = Bulge(math.abs(q.x - x), r) + Gap - give - sign * best; if (lack <= 0) return 0; var g = best > 1e-4f ? (qs - near) / best * sign : n; return new float3(0, g.x * lack, g.y * lack);
            }
        }
    }
}
