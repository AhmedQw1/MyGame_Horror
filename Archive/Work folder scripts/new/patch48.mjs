import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
function cut(file, from, to, put){ let t=fs.readFileSync(root+file,'utf8'); const a=t.indexOf(from), b=t.indexOf(to,a); if(a<0||b<0||t.indexOf(from,a+1)>=0){ console.log('NO RANGE in '+file+': '+from.slice(0,60)); process.exitCode=1; return; } t=t.slice(0,a)+put+t.slice(b); fs.writeFileSync(root+file,t); console.log('ok '+file+' range'); }

cut('Editor/Grounds.cs','            // The hill. All of them look at the door.','            // Racks, containers and rubbish along the fence.',
`            Hill(); Crane();
`);
sub('Editor/Grounds.cs',[
 ['            // Racks, containers and rubbish along the fence.','            var rnd = new System.Random(31); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble());\n            // Racks, containers and rubbish along the fence.'],
 ['        // ---------- the parade floats ----------',
`        /// <summary>Sixty years of heads, old costumes and cloth, thrown on one heap. Every head looks at the door.</summary>
        static void Hill()
        {
            var rnd = new System.Random(31); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); string[] rags = { "hessian", "cloth red", "fur brown", "cloth green", "hessian dark", "cloth blue", "fur gray", "felt green", "cloth gray", "leather", "cloth white", "merry" };
            Vector3 At(float a, float r) => hill + V(Mathf.Cos(a) * 8 * r, -0.9f + 5.2f * Mathf.Sqrt(Mathf.Max(0, 1 - r * r)), Mathf.Sin(a) * 7 * r); Vector3 Up(Vector3 p) { var d = p - hill + V(0, 0.9f, 0); return V(d.x / 64f, d.y / 27f, d.z / 49f).normalized; }
            Func<Vector3, float> Fold(int k) => u => 1 + 0.10f * Mathf.Sin(u.x * 6 + k) * Mathf.Cos(u.z * 5 + k * 1.7f) + 0.045f * Mathf.Sin(u.x * 14 + u.z * 9 + k * 2.3f);
            using (Track("hill of heads"))
            {
                Ball("hessian dark", hill + V(0, -0.9f, 0), V(15.7f, 10.2f, 13.7f), 32, 18, u => u.y < -0.05f, null, false, 1, u => 1 + 0.03f * Mathf.Sin(u.x * 9 + 1) * Mathf.Cos(u.z * 8) + 0.015f * Mathf.Sin(u.x * 21 + u.z * 17));
                // Coats and suits nobody took home.
                for (int k = 0; k < 34; k++) { var p = At(k * 2.39996f + 0.7f, Mathf.Sqrt((k + 0.6f) / 34.5f) * 0.985f); var n = Up(p); Ball(rags[k % rags.Length], p - n * 0.24f, V(R(2.5f, 3.9f), R(1.0f, 1.5f), R(1.8f, 2.8f)), 22, 12, u => u.y < -0.3f, Quaternion.FromToRotation(Vector3.up, n) * Quaternion.Euler(R(-8, 8), R(0, 360), R(-8, 8)), false, 1, Fold(k)); }
                // Arms of costumes hang out of it.
                for (int k = 0; k < 12; k++) { var p = At(k * 2.39996f + 1.9f, R(0.66f, 0.96f)); var n = Up(p); var side = (Vector3.ProjectOnPlane(Vector3.down, n).normalized + Vector3.Cross(n, Vector3.up).normalized * R(-0.7f, 0.7f)).normalized; string fur = new[] { "fur brown", "felt white", "merry", "fur black", "felt pink", "fur gray" }[k % 6]; var end = p + n * 0.26f + side * 1.0f; Tube(fur, new[] { p - n * 0.2f, p + n * 0.44f + side * 0.12f, p + n * 0.5f + side * 0.5f, end }, 0.125f, 12, 0.3f); Ball(fur, end + side * 0.08f, V(0.36f, 0.24f, 0.4f), 14, 9, null, Quaternion.LookRotation(side, n)); for (int f = -1; f < 2; f++) Ball(fur, end + side * 0.26f + Vector3.Cross(n, side) * f * 0.1f, V(0.12f, 0.12f, 0.17f), 9, 7, null, Quaternion.LookRotation(side, n)); }
                int i = 0; foreach (var (ring, count, size) in new[] { (0.97f, 19, 1.35f), (0.8f, 15, 1.5f), (0.58f, 10, 1.45f), (0.32f, 5, 1.6f), (0.89f, 18, 1.2f), (0.69f, 13, 1.25f), (0.45f, 8, 1.15f) }) for (int k = 0; k < count; k++, i++) { float a = (k + R(-0.2f, 0.2f)) * Mathf.PI * 2 / count + ring * 9, r = ring + R(-0.04f, 0.04f), s = size * R(0.72f, 1.22f); var p = At(a, r) + V(0, s * 0.24f, 0); p.y = Mathf.Max(p.y, s * 0.42f); Mascot(i * 5 + k, p, Quaternion.LookRotation(exit + V(0, 0.5f, 0) - p) * Quaternion.Euler(R(-12, 12), R(-16, 16), R(-28, 28)), s, p.y < 2.4f ? 14 : 9); }
                // Small ones roll into the gaps.
                for (int k = 0; k < 30; k++) { float s = R(0.55f, 0.9f); var p = At(k * 2.39996f + 2.6f, Mathf.Sqrt((k + 0.5f) / 30f) * 0.96f); p += Up(p) * s * 0.42f; p.y = Mathf.Max(p.y, s * 0.4f); Mascot(k * 3 + 1, p, Quaternion.LookRotation(exit - p) * Quaternion.Euler(R(-30, 30), R(-50, 50), R(-70, 70)), s, 9); }
                Mascot(0, Topmost(out var topTurn, out float topSize), topTurn, topSize, 34);
            }
            var was = level; level = solids; SolidBall("Hill of heads", hill + V(0, -0.9f, 0), V(17.2f, 11.4f, 15.2f), 24, 14, null, Quaternion.identity); level = was;
        }

        static readonly Vector3 crane = new Vector3(-26.8f, 0, 43.6f);
        static Quaternion CraneTurn { get { var d = hill - crane; d.y = 0; return Quaternion.LookRotation(d.normalized); } }
        /// <summary>The crane that made the hill. Its driver never went home.</summary>
        static void Crane()
        {
            var c = crane; var turn = CraneTurn; Vector3 C(float x, float y, float z) => c + turn * V(x, y, z);
            using (Track("crane"))
            {
                // The mast on its foot, with a ladder inside.
                Beam("wall concrete", c + V(0, 0.16f, 0), V(2.6f, 0.62f, 2.6f)); foreach (var x in new[] { -0.55f, 0.55f }) foreach (var z in new[] { -0.55f, 0.55f }) { Beam("yellow", c + V(x, 5.5f, z), V(0.13f, 10.2f, 0.13f)); Beam("iron", c + V(x, 0.5f, z), V(0.36f, 0.06f, 0.36f)); foreach (var b in new[] { -0.12f, 0.12f }) Lathe("iron", c + V(x + b, 0.52f, z + b), Vector3.up, Line(0, 0.028f, 0.05f, 0.028f, 0.055f, 0), 6, 0); }
                for (int k = 0; k <= 8; k++) { float y = 0.62f + k * 1.16f; foreach (var s in new[] { -0.55f, 0.55f }) { Beam("yellow", c + V(0, y, s), V(1.04f, 0.07f, 0.07f), null, 0); Beam("yellow", c + V(s, y, 0), V(0.07f, 0.07f, 1.04f), null, 0); if (k == 8) continue; Tube("yellow", new[] { c + V(k % 2 == 0 ? -0.55f : 0.55f, y, s), c + V(k % 2 == 0 ? 0.55f : -0.55f, y + 1.16f, s) }, 0.032f, 6, 0); Tube("yellow", new[] { c + V(s, y, k % 2 == 0 ? 0.55f : -0.55f), c + V(s, y + 1.16f, k % 2 == 0 ? -0.55f : 0.55f) }, 0.032f, 6, 0); } }
                foreach (var s in new[] { -0.2f, 0.2f }) Tube("rust", new[] { c + V(s, 0.47f, -0.36f), c + V(s, 10.4f, -0.36f) }, 0.02f, 6, 0, 0); for (float y = 0.75f; y < 10.3f; y += 0.32f) Tube("rust", new[] { c + V(-0.2f, y, -0.36f), c + V(0.2f, y, -0.36f) }, 0.012f, 5, 0, 0);
                // What turns: a ring, a platform and the frame for the ropes.
                Lathe("iron", c + V(0, 10.5f, 0), Vector3.up, Line(0, 0, 0, 0.74f, 0.05f, 0.8f, 0.2f, 0.8f, 0.24f, 0.7f, 0.3f, 0.66f, 0.3f, 0), 28); Beam("yellow", C(0, 10.88f, -0.2f), V(1.36f, 0.18f, 2.1f), turn); foreach (var s in new[] { -1, 1 }) { Tube("yellow", new[] { C(s * 0.5f, 10.95f, 0.5f), C(s * 0.07f, 13.5f, -0.4f) }, 0.055f, 8, 0); Tube("yellow", new[] { C(s * 0.42f, 11f, -2.4f), C(s * 0.07f, 13.5f, -0.4f) }, 0.045f, 8, 0); Beam("yellow", C(s * 0.42f, 11f, 2.55f), V(0.1f, 0.13f, 12.7f), turn); }
                Lathe("iron", C(-0.16f, 13.5f, -0.4f), turn * Vector3.right, Line(0, 0, 0, 0.13f, 0.32f, 0.13f, 0.32f, 0), 14, 0); Ball("lamp red", C(0, 13.74f, -0.4f), V(0.17f, 0.2f, 0.17f), 12, 8, null, null, false, 0);
                // The arm, its ties and the ropes that hold it.
                Beam("yellow", C(0, 11.82f, 4.0f), V(0.1f, 0.1f, 9.4f), turn); for (int k = 0; k < 9; k++) { float z = -0.5f + k * 1.04f; foreach (var s in new[] { -0.42f, 0.42f }) { Tube("yellow", new[] { C(s, 11f, z), C(0, 11.82f, z + 0.52f), C(s, 11f, z + 1.04f) }, 0.026f, 6, 0); } Beam("yellow", C(0, 11f, z), V(0.8f, 0.05f, 0.05f), turn, 0); } Beam("yellow", C(0, 11.3f, 8.88f), V(0.94f, 0.7f, 0.07f), turn); Lathe("iron", C(-0.1f, 11.1f, 9.02f), turn * Vector3.right, Line(0, 0, 0, 0.17f, 0.05f, 0.13f, 0.15f, 0.13f, 0.2f, 0.17f, 0.2f, 0), 16, 0);
                foreach (var z in new[] { 4.2f, 8.4f }) Tube("cable", new[] { C(0, 13.5f, -0.3f), C(0, 11.86f, z) }, 0.02f, 6, 0, 0); foreach (var s in new[] { -0.4f, 0.4f }) Tube("cable", new[] { C(0, 13.5f, -0.5f), C(s, 11.06f, -3.5f) }, 0.02f, 6, 0, 0);
                // Weights and the winch.
                for (int k = 0; k < 3; k++) { Beam("wall concrete", C(0, 10.5f, -2.72f - k * 0.4f), V(1.12f, 1.24f, 0.36f), turn); foreach (var s in new[] { -0.36f, 0.36f }) Beam("iron", C(s, 11.1f, -2.72f - k * 0.4f), V(0.07f, 0.2f, 0.12f), turn, 0); } Lathe("iron", C(-0.36f, 11.3f, -1.5f), turn * Vector3.right, Line(0, 0, 0, 0.3f, 0.04f, 0.3f, 0.04f, 0.17f, 0.08f, 0.21f, 0.64f, 0.21f, 0.68f, 0.17f, 0.68f, 0.3f, 0.72f, 0.3f, 0.72f, 0), 20); Tube("cable", new[] { C(0.1f, 11.48f, -1.4f), C(0.02f, 11.24f, 8.9f) }, 0.014f, 5, 0, 0);
                // The cab beside the mast, with somebody in it.
                { Vector3 K(float x, float y, float z) => C(1.32f + x, 9.62f + y, 0.45f + z); Beam("yellow", K(0, 0, 0), V(1.14f, 0.1f, 1.44f), turn); Beam("yellow", K(0, 1.74f, 0), V(1.26f, 0.08f, 1.6f), turn); foreach (var x in new[] { -0.53f, 0.53f }) { foreach (var z in new[] { -0.68f, 0.68f }) Beam("yellow", K(x, 0.86f, z), V(0.07f, 1.7f, 0.07f), turn); Beam("yellow", K(x, 0.36f, 0), V(0.05f, 0.66f, 1.34f), turn); Beam("yellow", K(x, 0.72f, 0), V(0.07f, 0.06f, 1.34f), turn, 0); } Beam("yellow", K(0, 0.86f, -0.68f), V(1.02f, 1.68f, 0.05f), turn); Beam("yellow", K(0, 0.3f, 0.69f), V(1.02f, 0.5f, 0.05f), turn); Beam("yellow", K(0, 1.1f, 0.69f), V(0.05f, 1.2f, 0.05f), turn, 0);
                  Beam("iron", K(-0.6f, 1.1f, 0), V(0.3f, 0.14f, 0.9f), turn, 0); Beam("cloth black", K(0, 0.42f, -0.2f), V(0.5f, 0.12f, 0.5f), turn, 0); Beam("cloth black", K(0, 0.76f, -0.46f), V(0.5f, 0.7f, 0.1f), turn, 0); foreach (var s in new[] { -0.3f, 0.3f }) { Tube("iron", new[] { K(s, 0.05f, 0.28f), K(s, 0.78f, 0.2f) }, 0.014f, 6, 0, 0); Ball("hazard red", K(s, 0.8f, 0.2f), V(0.07f, 0.07f, 0.07f), 9, 7, null, null, false, 0); }
                  Ball("fur gray", K(0, 0.72f, -0.16f), V(0.52f, 0.7f, 0.4f), 16, 11, null, turn); Mascot(1, K(0, 1.2f, -0.12f), Quaternion.LookRotation(exit - K(0, 1.2f, 0)) * Quaternion.Euler(0, 0, 7), 0.6f, 12); }
                // The trolley, the ropes, the block and the claw.
                Vector3 H(float x, float y, float z) => C(x, y, 7.4f + z); Beam("iron", H(0, 11.09f, 0), V(1.02f, 0.1f, 0.62f), turn); foreach (var x in new[] { -0.42f, 0.42f }) foreach (var z in new[] { -0.2f, 0.2f }) Lathe("iron", H(x - 0.03f, 11.1f, z), turn * Vector3.right, Line(0, 0, 0, 0.09f, 0.06f, 0.09f, 0.06f, 0), 12, 0); foreach (var s in new[] { -0.13f, 0.13f }) Tube("cable", new[] { H(s, 11.05f, 0), H(s, 9.1f, 0) }, 0.015f, 5, 0, 0);
                foreach (var s in new[] { -0.07f, 0.07f }) Beam("yellow", H(0, 9.02f, s), V(0.46f, 0.42f, 0.03f), turn); Lathe("iron", H(0, 9.06f, -0.05f), turn * Vector3.forward, Line(0, 0, 0, 0.18f, 0.03f, 0.14f, 0.07f, 0.14f, 0.1f, 0.18f, 0.1f, 0), 16, 0); Tube("iron", new[] { H(0, 8.82f, 0), H(0, 8.6f, 0) }, 0.04f, 8, 0); Lathe("iron", H(0, 8.42f, 0), Vector3.up, Line(0, 0, 0, 0.3f, 0.06f, 0.34f, 0.16f, 0.34f, 0.2f, 0.1f, 0.24f, 0), 18);
                for (int k = 0; k < 5; k++) { var q = Quaternion.Euler(0, k * 72, 0); Vector3 L(float o, float y) => H(0, y, 0) + q * V(o, 0, 0); Tube("iron", new[] { L(0.28f, 8.5f), L(0.86f, 8.26f), L(1.0f, 7.7f), L(0.8f, 7.16f), L(0.44f, 6.92f) }, 0.062f, 9, 0.22f); Lathe("rust", L(0.46f, 6.93f), (L(0.3f, 6.8f) - L(0.46f, 6.93f)).normalized, Line(0, 0.07f, 0.05f, 0.08f, 0.22f, 0), 10, 0); Tube("chrome", new[] { L(0.12f, 8.58f), L(0.84f, 8.06f) }, 0.022f, 7, 0, 0); }
                Mascot(5, H(0, 7.72f, 0), Quaternion.LookRotation(exit - H(0, 7.7f, 0)), 1.4f, 12);
            }
            Block("Crane", c + V(0, 2, 0), V(2.4f, 5, 2.4f)); Sign("Sign_Crane", c.x + 0.64f, 1.72f, c.z, 90, 0.92f, 0.62f);
        }

        // ---------- the parade floats ----------`],
 // a parade wagon has lamps all around its deck; a few still burn
 ['            Tube("rust", new[] { P(0, 0.5f, L / 2), P(0, 0.42f, L / 2 + 1.5f) }, 0.05f, 7, 0); Block("Wagon"',
  '            int lamp = (int)Mathf.Abs(at.z); void Bulb(float x, float z) { Lathe("brass", P(x, 0.8f, z), q * V(Mathf.Abs(x) > w / 2 ? Mathf.Sign(x) : 0, 0, Mathf.Abs(x) > w / 2 ? 0 : Mathf.Sign(z)), Line(0, 0.03f, 0.03f, 0.03f), 7, 0); Ball(lamp++ % 8 == 0 ? "lamp on" : "bone", P(x + (Mathf.Abs(x) > w / 2 ? Mathf.Sign(x) * 0.05f : 0), 0.8f, z + (Mathf.Abs(x) > w / 2 ? 0 : Mathf.Sign(z) * 0.05f)), V(0.075f, 0.075f, 0.075f), 9, 6, null, null, false, 0); } for (float z = -L / 2 + 0.2f; z < L / 2 - 0.1f; z += 0.42f) foreach (var s in new[] { -1, 1 }) Bulb(s * (w / 2 + 0.005f), z); for (float x = -w / 2 + 0.2f; x < w / 2 - 0.1f; x += 0.42f) foreach (var s in new[] { -1, 1 }) Bulb(x, s * (L / 2 + 0.005f));\n            Tube("rust", new[] { P(0, 0.5f, L / 2), P(0, 0.42f, L / 2 + 1.5f) }, 0.05f, 7, 0); Block("Wagon"'],
 // the wagon of the band: a striped roof with a fringe, and what they left behind
 ['Beam("cloth red", c + V(0, 3.16f, 0), V(3.2f, 0.12f, 5.3f), q); for (int i = 0; i < 3; i++) Block("Chair"',
  `using (Track("band roof")) { Vector3 B(float x, float y, float z) => c + q * V(x, y, z); const int n = 10; for (int i = 0; i < n; i++) { float z0 = -2.62f + i * 5.24f / n, z1 = z0 + 5.24f / n; string stripe = i % 2 == 0 ? "cloth red" : "cloth white"; foreach (var s in new[] { -1, 1 }) { var a = B(s * 1.6f, 3.1f, z0); var b = B(s * 1.6f, 3.1f, z1); var top = B(0, 3.74f, z1); var top0 = B(0, 3.74f, z0); Quad(stripe, a, b, top, top0, q * V(s, 2.4f, 0), 2); Quad(stripe, a, b, top, top0, q * V(-s, -2.4f, 0), 0); } } foreach (var s in new[] { -1, 1 }) { Shell.Drape("cloth red", B(s * 1.61f, 0, -2.62f), B(s * 1.61f, 0, 2.62f), c.y + 2.82f, c.y + 3.13f, 0.26f, 0.03f); Quad("cloth white", B(-1.6f, 3.1f, s * 2.6f), B(1.6f, 3.1f, s * 2.6f), B(0.02f, 3.74f, s * 2.6f), B(-0.02f, 3.74f, s * 2.6f), q * V(0, 0, s), 2); Quad("cloth white", B(-1.6f, 3.1f, s * 2.59f), B(1.6f, 3.1f, s * 2.59f), B(0.02f, 3.74f, s * 2.59f), B(-0.02f, 3.74f, s * 2.59f), q * V(0, 0, -s), 0); } Ball("brass", B(0, 3.82f, 2.6f), V(0.18f, 0.18f, 0.18f), 14, 9); Ball("brass", B(0, 3.82f, -2.6f), V(0.18f, 0.18f, 0.18f), 14, 9); }
              using (Track("bass drum")) { var d = c + q * V(0.72f, 1.36f, 1.72f); var along = q * V(1, 0, 0.25f).normalized; Lathe("dye red", d - along * 0.22f, along, Line(0, 0.47f, 0.44f, 0.47f), 28); foreach (var s in new[] { 0f, 0.44f }) Lathe("wood", d + along * (s - 0.22f), along, Line(-0.03f, 0.465f, -0.03f, 0.5f, 0.03f, 0.5f, 0.03f, 0.465f), 28); foreach (var s in new[] { -1, 1 }) Lathe("bone", d + along * s * 0.222f, along * s, Line(0, 0.465f, 0.004f, 0), 28, 0); for (int k = 0; k < 8; k++) { var e = Quaternion.AngleAxis(k * 45, along) * Vector3.up * 0.485f; Tube("rope", new[] { d - along * 0.2f + e, d + along * 0.2f + Quaternion.AngleAxis(k * 45 + 22, along) * Vector3.up * 0.485f }, 0.008f, 5, 0, 0); } }
              foreach (var (x, z, a) in new[] { (0.62f, -1.5f, 200f), (0.85f, 0.1f, 262f) }) using (Track("music stand")) { var f = c + q * V(x, 0.86f, z); Tube("black", new[] { f, f + V(0, 1.0f, 0) }, 0.012f, 7, 0); for (int k = 0; k < 3; k++) Tube("black", new[] { f + V(0, 0.16f, 0), f + Quaternion.Euler(0, k * 120 + a, 0) * V(0, 0.012f, 0.28f) }, 0.008f, 5, 0, 0); var h = q * Quaternion.Euler(-24, a, 0); Beam("black", f + V(0, 1.12f, 0), V(0.46f, 0.32f, 0.012f), h, 0); Beam("paper", f + V(0, 1.13f, 0) + h * V(0, 0, 0.012f), V(0.4f, 0.27f, 0.004f), h, 0); }
              for (int i = 0; i < 3; i++) Block("Chair"`],
 // signs of the back doors stood in front of a pillar of the wall
 ['("Laundry", -22.262f, 18f, 270f), ("Theater", -12.262f, 36.5f, 270f)','("Laundry", -22.262f, 14.75f, 270f), ("Theater", -12.262f, 33.3f, 270f)'],
 // lamps on the walls that look away from the moon
 ['            Door(-22.27f, 2.75f, 16.5f, 270, Lamp.Kind.Always);',
`            // Gerald's bosses saved on everything but these.
            Goose(V(-22.46f, 4.3f, 5.08f), Vector3.left, 17, 0, 0.85f, false, 11); Goose(V(-22.46f, 3.5f, 22.7f), Vector3.left, 15, 0.2f, 0.85f, false, 10); Goose(V(-12.46f, 4.7f, 40.73f), Vector3.left, 17, 0, 0.85f, false, 11); Goose(V(-4.1f, 4.7f, 49.46f), Vector3.forward, 16, 0, 0.85f, false, 11); Goose(V(8.1f, 4.7f, 49.46f), Vector3.forward, 0); Goose(V(22.46f, 4.3f, 33.05f), Vector3.right, 15, 0.1f, 0.85f, false, 11); Goose(V(26.46f, 4.2f, 25.2f), Vector3.right, 0); Goose(V(26.46f, 4.3f, 9f), Vector3.right, 16, 0, 0.85f, false, 11);
            Put("caged_hanging_light", V(-13.6f, 3.73f, 30.7f), 90, 1, false, At.Top); Out(Shell.Make("Cage lamp", V(-13.6f, 3.04f, 30.7f), Vector3.down, Lamp.Kind.Always, Styles.Lamp, 10, 8, 146, false, 0.15f, V(0, -0.005f, 0), V(0.07f, 0.03f, 0.92f), "lamp on", false));
            // The lamp in the cab of the crane.
            Out(Shell.Make("Cab lamp", crane + CraneTurn * V(1.32f, 11.2f, 0.62f), V(0, -1, 0), Lamp.Kind.Always, Styles.Lamp, 2.4f, 3.2f, 160, false, 0.1f, V(0, 0.06f, 0), V(0.16f, 0.03f, 0.16f), "lamp on", false));
            Door(-22.27f, 2.75f, 16.5f, 270, Lamp.Kind.Always);`],
]);
sub('Editor/Outside.cs',[
 ['fog.volumetricFogDensity.Override(0.022f); fog.cutoffDistance.Override(60f);','fog.volumetricFogDensity.Override(0.02f); fog.volumetricFogAlbedo.Override(new Color(0.38f, 0.46f, 0.58f)); fog.anisotropy.Override(0.45f); fog.cutoffDistance.Override(60f);'],
]);
// ---- speed test: several settings in one go, only some places
sub('Scripts/AutoTest.cs',[
 ['string presets = Arg("-mspresets") ?? "0123"; foreach (char p in presets)\n','string presets = Arg("-mspresets") ?? "0123"; if (Arg("-msat") is string here) at = at.Where(q => here.Split(\',\').Contains(Map.At(q + Vector3.up).name)).ToArray(); foreach (char p in presets) foreach (string own in (Arg("-msown") ?? "").Split(\';\'))\n'],
 ['string own = Arg("-msown"); if (own != null) foreach','if (own != "") foreach'],
 ['Log("PRESET " + p + " average "','Log("PRESET " + p + (own != "" ? " [" + own + "]" : "") + " average "'],
]);
sub('Editor/Check.cs',[
 ['("^SOLID (plastic_broom|desk_lamp)", "too light to stop anybody"),','("^SOLID (plastic_broom|desk_lamp)", "too light to stop anybody"), ("^REST carried \\\\d+% : Container_", "containers touch each other at their corners"), ("^CUT .*Merry", "Merry sits where he was built in"), ("^SOLID .*(footlight|music stand)", "too light to stop anybody"),'],
]);
