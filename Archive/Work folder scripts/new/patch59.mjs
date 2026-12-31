import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Editor/Art.cs',[
 ['{ "carpet red", T(','{ "gum", T("velour_velvet", 0.55f, "6b1a20") }, { "tongue", T("velour_velvet", 0.4f, "a8484a") }, { "carpet red", T('],
]);
sub('Editor/Art.Shapes.cs',[
 ['        /// <summary>A flat piece with four free corners, in order around it.</summary>',
`        /// <summary>A skin over a net of points, shaded round. Its front is the side of the eye. Rows may close to rings.</summary>
        public static void Net(string look, Vector3[,] p, Vector3 eye, Vector3 room, int shadows = 1)
        { using var track_ = Track("net " + look);
            int a = p.GetLength(0), c = p.GetLength(1); var q = In(Mat(look), room, shadows); int s = q.v.Count; bool ring = (p[a / 2, 0] - p[a / 2, c - 1]).sqrMagnitude < 1e-8f; var u = new float[a]; var w = new float[c]; for (int i = 1; i < a; i++) u[i] = u[i - 1] + (p[i, c / 2] - p[i - 1, c / 2]).magnitude; for (int k = 1; k < c; k++) w[k] = w[k - 1] + (p[a / 2, k] - p[a / 2, k - 1]).magnitude;
            Vector3 Along(int i, int k) => p[Mathf.Min(i + 1, a - 1), k] - p[Mathf.Max(i - 1, 0), k]; Vector3 Across(int i, int k) => p[i, k < c - 1 ? k + 1 : ring ? 1 : k] - p[i, k > 0 ? k - 1 : ring ? c - 2 : k];
            float side = Vector3.Dot(Vector3.Cross(Along(a / 2, c / 2), Across(a / 2, c / 2)), eye - p[a / 2, c / 2]) > 0 ? 1 : -1;
            for (int i = 0; i < a; i++) for (int k = 0; k < c; k++) { var l = Along(i, k); var r = Across(i, k); if (r.sqrMagnitude < 1e-10f) r = Across(Mathf.Clamp(i, 1, a - 2), k); var n = Vector3.Cross(l, r).normalized * side; var t = l.normalized; q.v.Add(p[i, k]); q.n.Add(n); q.t.Add(new Vector4(t.x, t.y, t.z, Vector3.Dot(Vector3.Cross(n, t), r) > 0 ? 1 : -1)); q.uv.Add(new Vector2(u[i], w[k])); }
            for (int i = 0; i < a - 1; i++) for (int k = 0; k < c - 1; k++) { int A = s + i * c + k, B = A + c; q.tri.AddRange(side > 0 ? new[] { A, B, B + 1, A, B + 1, A + 1 } : new[] { A, B + 1, B, A, A + 1, B + 1 }); }
        }

        /// <summary>A flat piece with four free corners, in order around it.</summary>`],
]);
sub('Editor/Shell.Show.cs',[
 ['            Shaft("black", -0.9f, 0.9f, 3.9f, 6.1f, -0.3f, 0f, V(0, 0.5f, 3));\n            var ring = new List<Vector3>(); float end = 0; while (Slide.At(end, out _).z < Slide.Mouth - 0.5f) end += 0.05f; for (float d = 0.55f; d < end; d += 0.5f)',
`            Shaft("black", -0.9f, 0.9f, 3.9f, 6.1f, -0.3f, 0f, V(0, 0.5f, 3));
            // Behind his lips the mouth is wide, the pipe is round. One soft skin goes from one to the other, so no edge is left to see. Upper line, lower line, half as wide.
            const float joint = 2.5f; Vector3 End(int s) { var p = Slide.At(joint, out _); var d = (Slide.At(joint + 0.25f, out _) - Slide.At(joint - 0.25f, out _)).normalized; return p + Vector3.up * (Slide.Radius - 0.06f) + Vector3.Cross(d, Vector3.right) * (s * Slide.Radius); }
            var line = new (Vector3 t, Vector3 b, float w)[] { (V(0, 1.985f, 3.25f), V(0, 0.515f, 3.25f), 0.985f), (V(0, 1.985f, 3.5f), V(0, 0.522f, 3.42f), 0.97f), (V(0, 1.965f, 3.78f), V(0, 0.525f, 3.58f), 0.95f), (V(0, 1.9f, 4.08f), V(0, 0.515f, 3.72f), 0.93f), (V(0, 1.77f, 4.38f), V(0, 0.45f, 3.84f), 0.905f), (V(0, 1.57f, 4.66f), V(0, 0.3f, 3.93f), 0.885f), (V(0, 1.32f, 4.9f), V(0, 0.08f, 3.985f), 0.87f), (V(0, 1.05f, 5.1f), V(0, -0.16f, 4.02f), 0.862f), (V(0, 0.7f, 5.32f), V(0, -0.38f, 4.06f), 0.86f), (End(1), End(-1), Slide.Radius) };
            if (line[9].t.y < line[9].b.y) line[9] = (line[9].b, line[9].t, line[9].w);
            (Vector3 t, Vector3 b, float w) Ring_(float u) { int i = Mathf.Clamp((int)u, 0, 8); float f = u - i; var a = line[Mathf.Max(i - 1, 0)]; var b = line[i]; var c = line[i + 1]; var d = line[Mathf.Min(i + 2, 9)]; Vector3 C(Vector3 w, Vector3 x, Vector3 y, Vector3 z) => 0.5f * (2 * x + (y - w) * f + (2 * w - 5 * x + 4 * y - z) * f * f + (3 * x - w - 3 * y + z) * f * f * f); return (C(a.t, b.t, c.t, d.t), C(a.b, b.b, c.b, d.b), Mathf.Lerp(b.w, c.w, f)); }
            Vector3 On(float u, float a, float puff = 0) { var r = Ring_(u); float k = 1 + puff * Mathf.Sin(Mathf.Clamp01(u / 9) * Mathf.PI) * Mathf.Cos(a * 12); return (r.t + r.b) / 2 + Vector3.right * (r.w * k * Mathf.Cos(a)) + (r.b - r.t) / 2 * (k * Mathf.Sin(a)); }
            const int rows = 24, around = 72; var skin = new Vector3[rows + 1, around + 1]; for (int i = 0; i <= rows; i++) for (int k = 0; k <= around; k++) skin[i, k] = On(9f * i / rows, (k % around) * Mathf.PI * 2 / around, 0.011f); var near = V(0, 0.5f, 3); Net("gum", skin, V(0, 0.9f, 4.4f), near); Tube("gum", Enumerable.Range(0, 49).Select(k => On(0, (k % 48) * Mathf.PI / 24)).ToList(), 0.02f, 8, 0, 1, near); Tube("iron", Enumerable.Range(0, 37).Select(k => Vector3.Lerp(On(9, (k % 36) * Mathf.PI / 18), (End(1) + End(-1)) / 2, 0.015f)).ToList(), 0.026f, 8, 0, 1, near);
            // His tongue. It lies on the lower side and hangs down into the throat.
            const int cells = 18; var tongue = new Vector3[25, cells + 1]; for (int i = 0; i <= 24; i++) { float u = 0.02f + 7f * i / 24, tip = Mathf.Min(1, u / 1.3f), root = Mathf.InverseLerp(7.2f, 4.6f, u), half = 0.47f * Mathf.Sqrt(1 - (1 - tip) * (1 - tip)) * Mathf.Lerp(0.55f, 1, root), thick = 0.125f * Mathf.Sqrt(Mathf.Min(1, u / 0.5f)) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(7.1f, 5f, u)); var r = Ring_(u); var up = (r.t - r.b).normalized; for (int k = 0; k <= cells; k++) { float t = k * 2f / cells - 1; tongue[i, k] = On(u, Mathf.Acos(Mathf.Clamp(t * half / r.w, -1, 1))) + up * (thick * Mathf.Sqrt(Mathf.Max(0, 1 - t * t)) - 0.035f * tip * Mathf.Exp(-t * t / 0.016f) * thick / 0.125f + 0.004f); } } Net("tongue", tongue, V(0, 1.4f, 3.6f), near);
            var ring = new List<Vector3>(); float end = 0; while (Slide.At(end, out _).z < Slide.Mouth - 0.5f) end += 0.05f; for (float d = joint; d < end; d += 0.25f)`],
 ['Gut("redpaint", ring, Slide.Radius, 18);','Gut("redpaint", ring, Slide.Radius, 32);'],
 ['float r = radius * (i % 2 == 0 || i >= path.Count - 2 ? 1f : 0.955f);','float r = radius * (i >= path.Count - 3 ? 1f : 0.978f + 0.022f * Mathf.Cos(i * Mathf.PI / 2));'],
]);
sub('Editor/Furnish.Show.cs',[
 [`            // What you see through his mouth: a dark belly, behind the eye sockets and around the way down.
            var belly = c + V(0, -0.6f, 0); var half = V(2.2f, 1.5f, 1.68f); Ball("black", belly, half * 2, 48, 36, u => u.z > 0 && Sq(u.x * half.x / 1.03f) + Sq((u.y * half.y + 0.15f) / 0.78f) < 1, q, true, 0);
`,'            // What you see through his mouth is in Shell.Show.cs, because it goes on below the floor.\n'],
 ['Sconce(x, 2.5f, z, x < 0 ? 90 : 270, 5f, br);','Sconce(x, z == 35f ? 4.5f : 2.5f, z, x < 0 ? 90 : 270, 5f, br);'],
]);
sub('Editor/Check.cs',[
 ['("^SOLID .*(footlight|music stand)", "too light to stop anybody"),','("^SOLID .*(footlight|music stand)", "too light to stop anybody"), ("^WALL .*: Merry at", "he comes out of the floor"), ("^CUT .*(Float_Cake|Order float/Lamp).*(Float_Cake|Order float/Lamp)", "the lamps sit in the icing"), ("^REST falls over carried \\\\d+% : Container_", "one container stands a little crooked on the other"), ("^(HANG|HIDDEN) .*Lit_Fire", "the fire lies deep in the furnace"),'],
]);
sub('Editor/Floors.cs',[
 ['|| r.bounds.max.z < -37 || r.sharedMaterial == null','|| r.bounds.max.z < -37 || r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly || r.sharedMaterial == null'],
 ['|| p.z < 2f && p.x > -40.6f && p.x < -25.2f)) {','|| p.z < 2f && p.x > -40.6f && p.x < -25.2f) && !Physics.CheckSphere(new Vector3(p.x, stand[i] + 0.56f, p.z), 0.2f, ~(1 << See), QueryTriggerInteraction.Ignore)) { // nobody can stand inside a machine'],
]);
sub('Editor/Outside.cs',[
 ['Solid("End of the street", V(-9, 2, -52), V(70, 5, 0.5f)); Solid("Side of the street", V(0, 2, -44), V(0.5f, 5, 17));','Solid("End of the street", V(-9, 2, -50.85f), V(70, 5, 0.5f)); Solid("Side of the street", V(3.32f, 2, -44), V(0.5f, 5, 17));'],
 ['Wall(-24.4f, -11.9f, 4.2f, "wall brick");',`// The walls beside the yard have a back too, one sees it from the forest and from the meadow.
            void Behind(float x0, float x1, float h) { var at = V((x0 + x1) / 2, 2, -34); Face(Mat("wall old brick"), V((x0 + x1) / 2, h / 2, -35.85f), V(x0 - x1, 0, 0), Vector3.up * h, at, 1); Face(Mat("wall old brick"), V(x0, h / 2, -36), V(0, 0, -0.3f), Vector3.up * h, at, 1); Face(Mat("wall old brick"), V(x1, h / 2, -36), V(0, 0, 0.3f), Vector3.up * h, at, 1); } Behind(6.4f, 68, 3.4f); Behind(-86, -31.2f, 3.4f); Behind(-28.2f, -24.4f, 3.4f);
            Wall(-24.4f, -11.9f, 4.2f, "wall brick");`],
]);
sub('Editor/Outside.Drive.cs',[
 ['using (Track("mural")) Mural(); }',`using (Track("mural")) Mural(); using (Track("street end")) End_(); }

        /// <summary>Behind the van the street is closed: a bar that goes up for the car, and a fence on both sides of it. Nobody on foot gets any further.</summary>
        static void End_()
        {
            const float z = bar; Fence(V(-20.35f, 0.1f, z), V(-14.1f, 0.1f, z)); Fence(V(-3.7f, 0.1f, z), V(2.95f, 0.1f, z)); var room = V(-9, 1, z);
            // The box with the motor, and the fork that catches the other end.
            Beam("iron", V(-4.14f, 0.15f, z - 0.24f), V(0.46f, 0.05f, 0.5f), null, 1, room); Beam("yellow", V(-4.14f, 0.66f, z - 0.24f), V(0.34f, 0.98f, 0.36f), null, 1, room); Beam("iron", V(-4.14f, 1.17f, z - 0.24f), V(0.4f, 0.05f, 0.42f), null, 1, room); Beam("black", V(-4.14f, 0.7f, z - 0.054f), V(0.2f, 0.3f, 0.016f), null, 0, room); Lathe("steel", V(-4.25f, 1.0f, z - 0.08f), Vector3.forward, Line(0, 0.07f, 0.03f, 0.07f, 0.03f, 0.055f, 0.16f, 0.055f, 0.18f, 0.04f, 0.18f, 0), 14, 0, room);
            Beam("iron", V(-13.74f, 0.14f, z), V(0.3f, 0.04f, 0.3f), null, 1, room); Tube("yellow", new[] { V(-13.74f, 0.1f, z), V(-13.74f, 0.86f, z) }, 0.045f, 10, 0, 1, room); Tube("yellow", new[] { V(-13.74f, 1.1f, z - 0.09f), V(-13.74f, 0.93f, z - 0.085f), V(-13.74f, 0.87f, z), V(-13.74f, 0.93f, z + 0.085f), V(-13.74f, 1.1f, z + 0.09f) }, 0.02f, 8, 0, 1, room);
            posts.Add(V(-4.14f, 0.28f, z - 0.2f)); posts.Add(V(-13.74f, 0.1f, z));
        }
        const float bar = -50.45f;
        /// <summary>The bar itself, seen from its hinge.</summary>
        static void Bar(Transform on)
        {
            var hinge = Body("Boom", on); hinge.position = V(-4.25f, 1f, bar); Loose("Boom arm", hinge, () =>
            {
                const float to = -9.52f; int n = 15; for (int i = 0; i < n; i++) { float a = Mathf.Lerp(-0.1f, to, i / (float)n), b = Mathf.Lerp(-0.1f, to, (i + 1) / (float)n); Tube(i % 2 == 0 ? "redpaint" : "whitepaint", new[] { V(a, 0, 0), V(b, 0, 0) }, 0.04f, 12, 0); } Lathe("redpaint", V(to, 0, 0), Vector3.left, Line(0, 0.04f, 0.012f, 0.03f, 0.018f, 0), 12, 0);
                Tube("whitepaint", new[] { V(-0.5f, 0, 0), V(-0.62f, -0.48f, 0), V(-9.0f, -0.48f, 0), V(-9.12f, 0, 0) }, 0.02f, 8, 0.05f); for (int i = 1; i < 14; i++) { float x = Mathf.Lerp(-0.62f, -9.0f, i / 14f); if (Mathf.Abs(x + 4.81f) > 0.62f) Tube("whitepaint", new[] { V(x, 0, 0), V(x, -0.48f, 0) }, 0.011f, 6, 0, 0); }
                Tube("iron", new[] { V(-0.1f, 0, 0), V(0.42f, 0, 0) }, 0.045f, 10, 0); Beam("iron", V(0.6f, -0.02f, 0), V(0.38f, 0.3f, 0.2f));
                Beam("sign back", V(-4.81f, -0.24f, 0), V(1.24f, 0.68f, 0.05f)); Face(Mat("Boom_Out"), V(-4.81f, -0.24f, 0.026f), V(-1.2f, 0, 0), V(0, 0.646f, 0), V(-4.8f, 0, 1), 0, true); Face(Mat("Boom_In"), V(-4.81f, -0.24f, -0.026f), V(1.2f, 0, 0), V(0, 0.646f, 0), V(-4.8f, 0, -1), 0, true);
                foreach (var x in new[] { -4.81f, -9.3f }) { Lathe("black", V(x, 0.035f, 0), Vector3.up, Line(0, 0.045f, 0.05f, 0.045f, 0.06f, 0.036f), 12, 0); Ball("lamp red", V(x, 0.125f, 0), V(0.085f, 0.1f, 0.085f), 12, 8, null, null, false, 0); }
            }); hinge.gameObject.AddComponent<Boom>();
        }`],
 ['            Bunting(on); Weather_();','            Bunting(on); Bar(on); Weather_();'],
]);
fs.writeFileSync(root+'Scripts/Boom.cs',`using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The bar across the street, behind everybody who came in. It goes up for the van, on the way in and on the way home, and for nobody on foot.</summary>
    public class Boom : MonoBehaviour
    {
        public float high = -80f, seconds = 1.7f; float part; bool up, ready;

        void Update()
        {
            var a = Arrival.Instance; var van = Van.Instance; if (a == null || van == null || !a.IsSpawned || !van.IsSpawned) return;
            float z = van.transform.position.z; bool open = a.Stage.Value < Trip.Out ? z > -112f && z < -44.6f : van.Mode.Value == Gear.Leave && z > -64f;
            if (open != up) { up = open; if (ready) Sfx.At("door_open", transform.position, 0.5f, 0.62f, 22f); } ready = true;
            float to = up ? 1f : 0f; if (part == to) return; part = Mathf.MoveTowards(part, to, Time.deltaTime / seconds); if (part == 0f) Sfx.At("locker_shut", transform.position, 0.5f, 0.8f, 22f);
            transform.localRotation = Quaternion.Euler(0, 0, high * Mathf.SmoothStep(0, 1, part));
        }
    }
}
`);
