import fs from 'fs'; const B='st2/Assets/MonsterSuit/Scripts/';
const ed=(f,rs)=>{let s=fs.readFileSync(B+f,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(s.split(a).length!==2)throw f+' '+(s.split(a).length-1)+'x: '+a.slice(0,110);s=s.replace(a,()=>b)}fs.writeFileSync(B+f,s)};
const cutTo=(f,from,to,b)=>{let s=fs.readFileSync(B+f,'utf8').replace(/\r\n/g,'\n');const i=s.indexOf(from),j=s.indexOf(to,i);if(i<0||j<0)throw f+' cut '+from.slice(0,60);s=s.slice(0,i)+b+s.slice(j);fs.writeFileSync(B+f,s)};
ed('Apron.cs',[
["readonly List<Transform> limbs = new List<Transform>(); readonly List<(int limb, Vector3 local, float r)> balls = new List<(int, Vector3, float)>();","readonly Transform[] joints = new Transform[6]; readonly List<(int joint, Vector3 local)> toes = new List<(int, Vector3)>();"],
[" readonly Matrix4x4[] turns = new Matrix4x4[8];",""],
["NativeArray<float3> p, v, aim, made, old; NativeArray<float4> legs;","NativeArray<float3> p, v, aim, made, old, legs; NativeArray<float> thick;"],
["public static bool Always; public float Swing { get; private set; }","public static bool Always; public float Swing { get; private set; } public float Quick { get; private set; }"],
["legs = new NativeArray<float4>(balls.Count, Allocator.Persistent);","legs = new NativeArray<float3>(12, Allocator.Persistent);"],
["old.Dispose(); legs.Dispose();","old.Dispose(); legs.Dispose(); thick.Dispose();"],
["for (int l = 0; l < limbs.Count; l++) turns[l] = home * limbs[l].localToWorldMatrix; for (int b = 0; b < balls.Count; b++) { var (limb, local, r) = balls[b]; var q = turns[limb].MultiplyPoint3x4(local); legs[b] = new float4(q.x, q.y, q.z, r); }","for (int j = 0; j < 6; j++) legs[j] = home.MultiplyPoint3x4(joints[j].position); for (int k = 0; k < 6; k++) legs[6 + k] = home.MultiplyPoint3x4(joints[toes[k].joint].TransformPoint(toes[k].local));"],
["legs = legs, h = h","legs = legs, thick = thick, h = h"],
["float most = 0; for (int n = 0; n < All; n++) { lie[n] = p[n]; if","float most = 0, quick = 0; for (int n = 0; n < All; n++) { if (!fresh) quick = Mathf.Max(quick, math.distance(lie[n], p[n])); lie[n] = p[n]; if"],
["Swing = most;\n","Swing = most; Quick = quick;\n"]]);
cutTo('Apron.cs',"            // How thick his legs are in front, measured","            p = new NativeArray",`            // How thick his legs are in front, measured on the body itself: nine places on each thigh, nine on each calf.
            thick = new NativeArray<float>(36, Allocator.Persistent); for (int j = 0; j < 6; j++) joints[j] = bones[at[2 + j]];
            for (int l = 0; l < 4; l++)
            {
                int from = 2 + l, to = 4 + l; Vector3 a = body.MultiplyPoint3x4(Joint(from)), d = body.MultiplyPoint3x4(Joint(to)) - a; float len = d.magnitude; d /= len; var fat = new float[9];
                for (int i = 0; i < points.Length; i++) { if (weights[i].boneIndex0 != at[from] || mine.Contains(i)) continue; var q = body.MultiplyPoint3x4(points[i]) - a; float t = Vector3.Dot(q, d); var o = q - d * t; float far = o.magnitude; if (o.z < far * 0.35f || far > 0.2f) continue; int k = Mathf.Clamp(Mathf.RoundToInt(t / len * 8), 0, 8); fat[k] = Mathf.Max(fat[k], far); }
                for (int k = 0; k < 9; k++) { float r = fat[k]; for (int e = 1; r <= 0 && e < 9; e++) r = Mathf.Max(k - e >= 0 ? fat[k - e] : 0, k + e < 9 ? fat[k + e] : 0); thick[l * 9 + k] = r > 0 ? r : 0.08f; }
            }
            foreach (int k in new[] { 6, 7 }) for (int i = 0; i < 3; i++) toes.Add((k - 2, bind[at[k]].MultiplyPoint3x4(body.inverse.MultiplyPoint3x4(body.MultiplyPoint3x4(Joint(k)) + new Vector3(0, -0.03f - 0.02f * i, 0.09f * i)))));

`);
cutTo('Apron.cs',"        [BurstCompile]","    }\n}",`        [BurstCompile]
        struct Hang : IJob
        {
            public NativeArray<float3> p, v, old; [ReadOnly] public NativeArray<float3> aim, made, legs; [ReadOnly] public NativeArray<float> thick; public float h, floor, round; public int steps; public float3 wind;

            public void Execute()
            {
                math.sincos(round, out float sn, out float cs); for (int n = Cols; n < All; n++) { var q = p[n]; p[n] = new float3(q.x * cs + q.z * sn, q.y, q.z * cs - q.x * sn) + wind; } for (int i = 0; i < steps; i++) Step();
            }

            void Step()
            {
                float calm = math.exp(-3.4f * h); ulong hit = 0, hit2 = 0;
                for (int n = 0; n < All; n++) { old[n] = p[n]; if (n < Cols) { p[n] = aim[n]; continue; } float r = n / Cols / (float)(Rows - 1); v[n] = (v[n] + (aim[n] - p[n]) * (math.lerp(200f, 46f, r) * h)) * calm; p[n] += v[n] * h; }
                for (int k = 0; k < 6; k++)
                {
                    for (int n = Cols; n < All; n++) { var d = p[n] - p[n - Cols]; float far = math.length(d); if (far < 1e-5f) continue; d *= (far - math.distance(made[n], made[n - Cols])) / far; if (n < Cols * 2) p[n] -= d; else { p[n] -= d * 0.65f; p[n - Cols] += d * 0.35f; } }
                    for (int n = Cols; n < All; n++) { if (n % Cols == Cols - 1) continue; var d = p[n + 1] - p[n]; float far = math.length(d); if (far < 1e-5f) continue; d *= (far - math.distance(made[n + 1], made[n])) / far * 0.45f; p[n] += d; p[n + 1] -= d; }
                    for (int n = Cols; n < All; n++) if (Push(n, n)) { if (n < 64) hit |= 1ul << n; else hit2 |= 1ul << (n - 64); }
                    // Between two knots the leather is straight, and a knee is not.
                    for (int n = Cols; n < All; n++) { bool right = n % Cols < Cols - 1; if (right) Push(n, n + 1); Push(n, n - Cols); if (right) Push(n, n - Cols + 1); }
                }
                for (int n = Cols; n < All; n++)
                {
                    var q = p[n]; q.y = math.max(q.y, floor); p[n] = q; var fast = (q - old[n]) / h; if ((n < 64 ? hit >> n & 1 : hit2 >> (n - 64) & 1) != 0) fast = math.lerp(v[n], fast, 0.35f); // A leg lifts the leather, it does not kick it away.
                    float quick = math.length(fast); v[n] = quick > 3.2f ? fast * (3.2f / quick) : fast;
                }
            }

            bool Push(int a, int b)
            {
                var q = a == b ? p[a] : (p[a] + p[b]) * 0.5f; var way = Out(q, 0) ; way += Out(q + way, 1); float lack = 0; q += way;
                for (int i = 6; i < 12; i++) { var t = legs[i]; if (t.z + 0.055f + Gap - q.z <= lack) continue; lack = math.max(lack, t.z + Bulge(math.length(q.xy - t.xy), 0.055f) + Gap - q.z); } way.z += lack;
                if (math.lengthsq(way) < 1e-10f) return false; if (a == b || b < Cols) { p[a] += b < Cols ? way * 2f : way; return true; } p[a] += way; p[b] += way; return true;
            }

            /// <summary>The front of something round, seen from the front. Beside it the leather falls off like a tent, so that nothing jumps.</summary>
            static float Bulge(float side, float r) => side < r * 0.832f ? math.sqrt(r * r - side * side) : 0.555f * r - 1.5f * (side - 0.832f * r);

            /// <summary>
            /// The shortest way to the front of a leg. Seen from the side a leg is a bent line from the hip over the knee to the foot, and the leather belongs on the front of
            /// that line: in front of a leg that stands, but on top of a thigh that is lifted.
            /// </summary>
            float3 Out(float3 q, int leg)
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
                float lack = Bulge(math.abs(q.x - x), r) + Gap - sign * best; if (lack <= 0) return 0; var g = best > 1e-4f ? (qs - near) / best * sign : n; return new float3(0, g.x * lack, g.y * lack);
            }
        }
`);
// the measuring moves into a class of its own, so that the game and the test bench measure the same
let s=fs.readFileSync(B+'AutoTest.Scout.cs','utf8').replace(/\r\n/g,'\n');
const i=s.indexOf("            var skin = body.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending"),j=s.indexOf("            var acts = new (string name");if(i<0||j<0)throw 'cut';
s=s.slice(0,i)+'            var check = new ApronCheck(t); Log("APRON " + (body.Leather != null ? "with its net" : "as before") + ", " + check + ", weights " + QualitySettings.skinWeights);\n'+s.slice(j);
s=s.replace("var (n, far) = Through(); seen++;","var (n, far, _) = check.Look(); seen++;").replace("jump = Mathf.Max(jump, Mathf.Abs(body.Leather.Swing - was)); was = body.Leather.Swing;","jump = Mathf.Max(jump, body.Leather.Quick);").replace("high = 0, swing = 0, jump = 0, was = 0;","high = 0, swing = 0, jump = 0;");
fs.writeFileSync(B+'AutoTest.Scout.cs',s);
fs.writeFileSync(B+'ApronCheck.cs',`using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>For the tests: seen from the front, which parts of the legs lie in front of the apron although the apron should cover them.</summary>
    public class ApronCheck
    {
        const int W = 120, H = 170; readonly Transform root; readonly SkinnedMeshRenderer skin; readonly int[] tris, legs; readonly Mesh baked = new Mesh(); readonly List<Vector3> spots = new List<Vector3>(); readonly float[] map = new float[W * H];
        public ApronCheck(Transform root)
        {
            this.root = root; skin = root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(q => q.sharedMesh.vertexCount).First(); tris = skin.sharedMesh.GetTriangles(Array.FindIndex(skin.sharedMaterials, q => q.name.StartsWith("HushApron"))); var names = skin.bones.Select(q => q.name).ToArray(); var weights = skin.sharedMesh.boneWeights; var leather = new HashSet<int>(tris);
            legs = Enumerable.Range(0, weights.Length).Where(i => !leather.Contains(i) && names[weights[i].boneIndex0] is var n && (n.StartsWith("thigh") || n.StartsWith("calf") || n.StartsWith("foot"))).ToArray();
        }
        public override string ToString() => legs.Length + " points of the legs, " + tris.Length / 3 + " faces of leather";

        /// <summary>How many points come through, how far the worst one, and where it is: to the side, up, to the front.</summary>
        public (int n, float far, Vector3 at) Look()
        {
            skin.BakeMesh(baked, true); baked.GetVertices(spots); var m = root.worldToLocalMatrix * skin.transform.localToWorldMatrix; for (int i = 0; i < spots.Count; i++) spots[i] = m.MultiplyPoint3x4(spots[i]); Array.Fill(map, -9f);
            for (int k = 0; k < tris.Length; k += 3)
            {
                Vector3 a = spots[tris[k]], b = spots[tris[k + 1]], c = spots[tris[k + 2]]; float area = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y); if (Mathf.Abs(area) < 1e-7f) continue; int x0 = Mathf.Max(0, (int)((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) + 0.6f) * 100)), x1 = Mathf.Min(W - 1, (int)((Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 0.6f) * 100) + 1), y0 = Mathf.Max(0, (int)(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) * 100)), y1 = Mathf.Min(H - 1, (int)(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) * 100) + 1);
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float px = x * 0.01f - 0.6f, py = y * 0.01f, u = ((b.x - px) * (c.y - py) - (c.x - px) * (b.y - py)) / area, w = ((c.x - px) * (a.y - py) - (a.x - px) * (c.y - py)) / area, s = 1 - u - w; if (u < 0 || w < 0 || s < 0) continue; int at = y * W + x; map[at] = Mathf.Max(map[at], a.z * u + b.z * w + c.z * s); }
            }
            int n = 0; float far = 0; Vector3 worst = default; foreach (int i in legs) { var q = spots[i]; int x = Mathf.RoundToInt((q.x + 0.6f) * 100), y = Mathf.RoundToInt(q.y * 100); if (x < 0 || y < 0 || x >= W || y >= H) continue; float d = map[y * W + x]; if (d < -5 || q.z < d + 0.003f) continue; n++; if (q.z - d > far) { far = q.z - d; worst = q; } } return (n, far, worst);
        }
    }
}
`);
fs.writeFileSync('st2/Assets/MonsterSuit/Editor/ApronLab.cs',`using System.IO;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace MonsterSuit.EditorTools
{
    /// <summary>A test bench for the apron of Mr. Hush: every movement he has, without building the game. Counts what comes through and draws one strip of pictures for each movement.</summary>
    public static class ApronLab
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void Run()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); string dir = Arg("-out"); Directory.CreateDirectory(dir); RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.32f, 0.33f, 0.38f);
            var sun = new GameObject("Light").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.6f; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(38, 200, 0);
            var cam = new GameObject("Camera").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.45f, 0.5f, 0.55f); cam.fieldOfView = 34; const int P = 380; var rt = new RenderTexture(P, P, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt;
            var acts = new (string name, string clip, float speed, float pace)[] { ("still", "idle-subtle", 0, 1), ("walk", "walk-formal", 1.9f, 0.95f), ("search", "walk-formal", 2.7f, 1.35f), ("stride", "walk-large", 3.1f, 1.55f), ("chase", "sprint", 4.6f, 0.82f), ("sprint", "sprint", 5.6f, 1f), ("back", "walk-backwards", -1.5f, 0.75f), ("inspect", "tired-hunched", 0, 0.35f), ("grab", "zombie-idle", 0, 1), ("rail", "rope-hang", 3.6f, 0.7f), ("listen", "idle-listening", 0, 1), ("yell", "zombie-yell", 0, 0.9f) };
            Apron.Always = true; int bad = 0; float worst = 0; float rate = float.Parse(Arg("-rate") ?? "60"); foreach (var a in acts)
            {
                var body = Works.Person("Hush", null); var t = body.transform; t.position = Vector3.zero; t.rotation = Quaternion.identity; var animator = body.GetComponent<Animator>(); animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; var clip = body.book.Get(a.clip); var graph = PlayableGraph.Create("lab"); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual); var play = AnimationClipPlayable.Create(graph, clip); play.SetApplyFootIK(true); play.SetSpeed(a.pace); AnimationPlayableOutput.Create(graph, "Body", animator).SetSourcePlayable(play); graph.Play();
                var leather = Arg("-before") != null ? null : Apron.Find(animator); var check = new ApronCheck(t); int hits = 0, seen = 0, most = 0; float high = 0, quick = 0; Vector3 where = default; int frames = (int)(rate * 2.6f), shot = 0; var strip = new Texture2D(P * 6, P, TextureFormat.RGB24, false); string when = "";
                for (int i = 0; i < frames; i++)
                {
                    float dt = 1f / rate; t.position += t.forward * a.speed * dt; graph.Evaluate(dt); if (clip.isLooping == false && play.GetTime() > clip.length) play.SetTime(clip.length); leather?.Follow(dt); if (i < rate * 0.4f) continue; if (leather != null) quick = Mathf.Max(quick, leather.Quick);
                    var (n, far, at) = check.Look(); seen++; if (n > 0) hits++; most = Mathf.Max(most, n); if (far > high) { high = far; where = at; when = i.ToString(); }
                    if (shot < 6 && i >= rate * 0.8f + shot * rate * 0.13f) { var eye = t.position + Quaternion.AngleAxis(shot % 2 == 0 ? 34 : -34, Vector3.up) * t.forward * 4.3f + Vector3.up * 1.25f; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(t.position + Vector3.up * 1.05f - eye)); cam.Render(); RenderTexture.active = rt; strip.ReadPixels(new Rect(0, 0, P, P), P * shot, 0); RenderTexture.active = null; shot++; }
                }
                File.WriteAllBytes(Path.Combine(dir, a.name + ".jpg"), strip.EncodeToJPG(88)); bad += hits; worst = Mathf.Max(worst, high); Debug.Log("[MonsterSuit] LAB " + a.name + ": through in " + hits + " of " + seen + ", at most " + most + " points, " + (high * 100).ToString("0.0") + " cm at " + where.ToString("0.00") + " picture " + when + ", quickest " + (quick * 100).ToString("0.0") + " cm"); graph.Destroy(); Object.DestroyImmediate(body.gameObject); leather?.Drop();
            }
            Debug.Log("[MonsterSuit] LAB all: through in " + bad + ", worst " + (worst * 100).ToString("0.0") + " cm");
        }
    }
}
`);
