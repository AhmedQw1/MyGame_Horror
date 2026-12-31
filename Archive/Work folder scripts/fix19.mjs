import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,90));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const P='proj/Assets/MonsterSuit/Editor/';
rep(P+'Art.cs',[
['{ "sky", G(','{ "hazard red", C("9a1d12", 0.32f) }, { "panel", T("rusty_painted_metal", 1.6f, "626b62", 0.5f) }, { "rope", C("6f5534", 0.04f) }, { "coal", C("0b0b0c", 0.32f) }, { "soot", C("0d0a08", 0.05f) }, { "sky", G('],
['        public static void Disc(string look,',`        /// <summary>A round part, turned around an axis like on a lathe. Each point of the outline is (how far along, radius). Corners sharper than 40 degrees stay sharp.</summary>
        public static void Lathe(string look, Vector3 at, Vector3 axis, IList<Vector2> line, int sides = 24, int shadows = 1, Vector3? room = null)
        {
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
        {
            var b = In(Mat(look), at, 1); front = front.normalized; var side = Vector3.Cross(front, Vector3.up).normalized; var up = Vector3.Cross(side, front); int s = b.v.Count;
            for (int k = 0; k <= sides; k++) { float a = k * Mathf.PI * 2 / sides; var r = side * Mathf.Cos(a) + up * Mathf.Sin(a); foreach (var p in new[] { at + r * radius, hole + r * holeRadius }) { b.v.Add(p); b.n.Add(front); b.t.Add(new Vector4(side.x, side.y, side.z, 1)); b.uv.Add(new Vector2(Vector3.Dot(p, side), Vector3.Dot(p, up))); } }
            for (int k = 0; k < sides; k++) { int q = s + k * 2; bool turn = Vector3.Dot(Vector3.Cross(b.v[q + 1] - b.v[q], b.v[q + 2] - b.v[q]), front) > 0; b.tri.AddRange(turn ? new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 } : new[] { q, q + 2, q + 1, q + 2, q + 3, q + 1 }); }
        }

        /// <summary>Rivet heads in a ring.</summary>
        public static void Rivets(string look, Vector3 center, Vector3 axis, Vector3 outward, float radius, int count, float size, bool flat)
        {
            axis = axis.normalized; var side = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized; var up = Vector3.Cross(side, axis);
            for (int k = 0; k < count; k++) { float a = (k + 0.5f) * Mathf.PI * 2 / count; var r = side * Mathf.Cos(a) + up * Mathf.Sin(a); Lathe(look, center + r * radius, flat ? outward : r, Line(0, size, size * 0.55f, size * 0.72f, size * 0.8f, 0), 6, 0, center); }
        }

        /// <summary>A heap of broken pieces, such as coal.</summary>
        public static void Heap(string look, Vector3 at, float radius, float height, int count, float size, int seed)
        {
            var b = In(Mat(look), at, 1); var rnd = new System.Random(seed); float R() => (float)rnd.NextDouble(); float g = 1.618f;
            var ico = new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) };
            var f = new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
            for (int i = 0; i < count; i++)
            {
                float q = Mathf.Sqrt(R()) * 1.1f, a = R() * 6.283f, sz = size * (0.55f + R() * 0.9f) * (q > 0.95f ? 0.7f : 1f); var c = at + new Vector3(Mathf.Cos(a) * q * radius, Mathf.Max(0, height * (1 - q * q)) * (0.8f + 0.25f * R()) + sz * 0.25f, Mathf.Sin(a) * q * radius); var turn = Quaternion.Euler(R() * 360, R() * 360, R() * 360); var pts = ico.Select(p => c + turn * Vector3.Scale(p.normalized, new Vector3(1, 0.7f, 0.85f)) * sz * (0.72f + R() * 0.5f)).ToArray();
                for (int k = 0; k < f.Length; k += 3) { Vector3 x = pts[f[k]], y = pts[f[k + 1]], z = pts[f[k + 2]]; var n = Vector3.Cross(y - x, z - x).normalized; bool ok = Vector3.Dot(n, (x + y + z) / 3 - c) > 0; if (!ok) n = -n; int s = b.v.Count; foreach (var p in ok ? new[] { x, y, z } : new[] { x, z, y }) { b.v.Add(p); b.n.Add(n); b.t.Add(new Vector4(1, 0, 0, 1)); b.uv.Add(new Vector2(p.x, p.z)); } b.tri.AddRange(new[] { s, s + 1, s + 2 }); }
            }
        }

        public static void Disc(string look,`],
]);
rep(P+'Furnish.cs',[
['using System.Collections.Generic;','using System.Collections.Generic;\nusing System.Linq;'],
['Hang(9.8f, 12.2f, 4.6f, 1.7f, 10, true, 0.7f);','Hang(9.8f, 12.2f, 4.6f, 1.7f, 10, true, 0.7f); Tube("cable", new[] { new Vector3(9.8f, 4.6f, 15f), new Vector3(9.8f, 3.02f, 15f) }, 0.012f, 6, 0, 0); Lathe("black", new Vector3(9.8f, 2.94f, 15f), Vector3.up, Line(0, 0, 0, 0.026f, 0.09f, 0.026f, 0.11f, 0), 12, 0); Lathe("lamp on", new Vector3(9.8f, 2.83f, 15f), Vector3.up, Line(0, 0, 0.012f, 0.03f, 0.045f, 0.042f, 0.08f, 0.034f, 0.12f, 0.016f), 14, 0); Glow("Hook light", new Vector3(9.8f, 2.8f, 15f), new Color(1f, 0.74f, 0.46f), 5f, 6.5f, Lamp.Kind.Always);'],
['var b = Put("boiler", new Vector3(23.4f, -0.05f, -10.6f), 0, 1.35f); Solid("Boiler", b.center, Vector3.Scale(b.size, new Vector3(0.8f, 1, 0.86f)));','Kettle(); Pumps();'],
['Tube("rust", new[] { new Vector3(23.8f, 1.6f, -11.4f), new Vector3(23.8f, 5f, -11.4f) }, 0.32f, 16, 0, 1, true); Tube("pipe", new[] { new Vector3(23.2f, 1.7f, -9f), new Vector3(23.2f, 3.9f, -9f), new Vector3(12.4f, 3.9f, -9f) }, 0.13f, 12, 0.4f, 1, true);','Tube("rust", new[] { new Vector3(24.9f, 2.3f, -10.6f), new Vector3(24.9f, 5f, -10.6f) }, 0.32f, 20, 0, 1, true); Tube("pipe", new[] { new Vector3(23.4f, 2.8f, -10.6f), new Vector3(23.4f, 3.9f, -10.6f), new Vector3(23.4f, 3.9f, -9f), new Vector3(12.4f, 3.9f, -9f) }, 0.13f, 14, 0.4f, 1, true);'],
['        // ---------- south ----------',`        /// <summary>The boiler with its furnace. The open fire door looks west, into the room.</summary>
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
                var c = new Vector3(X - 0.05f, 2.02f, Z + z); Lathe("iron", c, west, Line(0, 0.25f, 0.03f, 0.25f, 0.045f, 0.235f, 0.06f, 0.1f, 0.065f, 0), 24); Rivets("iron", c + west * 0.035f, west, west, 0.215f, 10, 0.012f, true); Beam("rust", c + west * 0.085f, new Vector3(0.035f, 0.06f, 0.56f), Quaternion.Euler(z > 0 ? 25 : -25, 0, 0)); Wheel("rust", c + west * 0.14f, west, 0.085f);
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

        // ---------- south ----------`],
]);
rep(P+'Works.cs',[['mouth + new Vector3(0.25f, -0.15f, 0)','mouth + new Vector3(0.8f, -0.14f, 0)']]);
rep('draft_ui/Style.uss',[
['.call { position: absolute; left: 12%; right: 12%; top: 20%; padding: 44px 0;','.call { position: absolute; left: 6%; right: 6%; top: 17%; padding: 70px 0;'],
['.prline { flex-direction: row; align-items: center; padding: 14px 70px; margin-top: -14px;','.prline { flex-direction: row; align-items: center; padding: 22px 96px; margin-top: -22px;'],
['.why { font-size: 25px; color: #f0705c; text-shadow: 0 2px 6px rgba(0, 0, 0, 0.9); margin-top: 6px; }','.why { font-size: 27px; color: #ff9a86; text-shadow: 0 2px 6px black; margin-top: -6px; padding: 14px 80px; background-image: resource("Pictures/Band"); -unity-background-scale-mode: stretch-to-fill; }'],
]);
let m=fs.readFileSync('uiart/make.mjs','utf8'); m=m.replace('stop-opacity=".82"/><stop offset=".45" stop-color="#070605" stop-opacity=".62"/><stop offset=".75" stop-color="#070605" stop-opacity=".22"','stop-opacity=".9"/><stop offset=".5" stop-color="#070605" stop-opacity=".8"/><stop offset=".78" stop-color="#070605" stop-opacity=".34"'); if(!m.includes('stop-opacity=".34"'))throw 'band'; fs.writeFileSync('uiart/make.mjs',m);
