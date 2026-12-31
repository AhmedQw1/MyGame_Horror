import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Art.cs',[
[`            for (int i = 0; i < count; i++)
            {
                float q = Mathf.Sqrt(R()) * 1.1f, a = R() * 6.283f, sz = size`,`            stones.Clear(); for (int i = 0; i < count; i++)
            {
                float q = Mathf.Sqrt(R()) * 1.1f, a = R() * 6.283f, sz = size`],
[`var turn = Quaternion.Euler(R() * 360, R() * 360, R() * 360); var pts = ico`,`stones.Add((c, sz * 0.86f, sz * 0.8f)); var turn = Quaternion.Euler(R() * 360, R() * 360, R() * 360); var pts = ico`],
[`        public static SphereCollider Mound(string name, Vector3 at, float radius, float height)
        {
            float r = (radius * radius + height * height) / (2 * height); var t = Body(name, level); t.localPosition = at + Vector3.up * (height - r); var c = t.gameObject.AddComponent<SphereCollider>(); c.radius = r; return c;
        }`,`        public static MeshCollider Mound(string name, Vector3 at, float radius)
        {
            // Its shape comes from the stones of the heap that was drawn last, smoothed, so that nobody stands above it or sinks into it.
            const int rings = 9, parts = 22; float Top(float x, float z) { float h = 0; foreach (var (c, r, up) in stones) { float q = ((x - c.x) * (x - c.x) + (z - c.z) * (z - c.z)) / (r * r); if (q < 1) h = Mathf.Max(h, c.y - at.y + up * Mathf.Sqrt(1 - q)); } return h; }
            float Soft(float x, float z) { float sum = 0, all = 0; for (int i = -2; i <= 2; i++) for (int k = -2; k <= 2; k++) { float w = Mathf.Exp(-(i * i + k * k) * 0.35f); sum += w * Top(x + i * 0.06f, z + k * 0.06f); all += w; } return sum / all; }
            var v = new List<Vector3> { Vector3.up * Soft(at.x, at.z) }; var tri = new List<int>(); radius *= 1.2f; for (int r = 1; r <= rings; r++) for (int s = 0; s < parts; s++) { float a = s * Mathf.PI * 2 / parts, d = radius * r / rings; v.Add(new Vector3(Mathf.Cos(a) * d, r == rings ? -0.03f : Mathf.Max(-0.01f, Soft(at.x + Mathf.Cos(a) * d, at.z + Mathf.Sin(a) * d) - 0.01f), Mathf.Sin(a) * d)); }
            for (int s = 0; s < parts; s++) { int e = (s + 1) % parts; tri.AddRange(new[] { 0, 1 + e, 1 + s }); for (int r = 0; r < rings - 1; r++) { int p = 1 + r * parts, q = p + parts; tri.AddRange(new[] { p + s, p + e, q + s, p + e, q + e, q + s }); } }
            string file = Root + "/Prefabs/Mound " + Mathf.RoundToInt(at.x * 10) + " " + Mathf.RoundToInt(at.z * 10) + ".asset"; AssetDatabase.DeleteAsset(file); var m = new Mesh { name = name }; m.SetVertices(v); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds(); AssetDatabase.CreateAsset(m, file); var t = Body(name, level); t.localPosition = at; var c2 = t.gameObject.AddComponent<MeshCollider>(); c2.sharedMesh = m; return c2;
        }
        /// <summary>The stones of the last heap: middle, half width and half height.</summary>
        static readonly List<(Vector3 at, float r, float up)> stones = new List<(Vector3, float, float)>();
        /// <summary>A fallen piece of wall: real bricks, whole and broken, on a core of rubble.</summary>
        public static void Bricks(Vector3 at, float radius, float height, int count, int seed)
        {
            using var track_ = Track("bricks"); var rnd = new System.Random(seed); float R() => (float)rnd.NextDouble(); stones.Clear(); Lathe("joint sand", at, Vector3.up, Line(0, radius * 0.86f, height * 0.3f, radius * 0.62f, height * 0.62f, radius * 0.32f, height * 0.8f, 0), 13); for (int i = 0; i < 26; i++) { float q = i / 26f, a = i * 2.39996f; stones.Add((at + new Vector3(Mathf.Cos(a) * q * radius * 0.8f, height * 0.78f * (1 - q) - 0.1f, Mathf.Sin(a) * q * radius * 0.8f), 0.16f, 0.1f)); }
            for (int i = 0; i < count; i++)
            {
                float q = Mathf.Sqrt((i + 0.5f) / count) * 1.12f, a = i * 2.39996f + R() * 0.7f; bool half = R() < 0.35f; var size = new Vector3(half ? 0.09f + R() * 0.05f : 0.215f, 0.065f, 0.103f); bool loose = q > 0.92f; var outward = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); float slope = loose ? 0 : Mathf.Atan2(height, radius) * Mathf.Rad2Deg * 0.9f;
                var turn = Quaternion.AngleAxis(slope, Vector3.Cross(Vector3.up, outward)) * Quaternion.Euler(loose ? 0 : (R() - 0.5f) * 34, R() * 360, loose ? 0 : (R() - 0.5f) * 34); var c = at + outward * (q * radius) + Vector3.up * (loose ? 0.031f : Mathf.Max(0.03f, height * 0.84f * (1 - q) + 0.05f + R() * 0.04f)); Beam(R() < 0.72f ? "brick" : "brick dark", c, size, turn, 1, at); stones.Add((c, size.x * 0.52f, 0.045f));
            }
        }`],
[`{ "joint sand", T("gravel_floor", 0.8f, "4c463c") },`,`{ "joint sand", T("gravel_floor", 0.8f, "4c463c") }, { "brick", T("concrete_wall_008", 0.8f, "6b3a2a", 0.4f) }, { "brick dark", T("concrete_wall_008", 0.7f, "4a2a22", 0.4f) },`]]);
ed('Editor/Furnish.cs',[
[`210, 0.13f, 3); Mound("Coal", new Vector3(22.7f, 0, -14.1f), 0.94f, 0.54f);`,`210, 0.13f, 3); Mound("Coal", new Vector3(22.7f, 0, -14.1f), 0.94f);`],
[`void Curtain(Vector3 a, Vector3 b, string look) { Shell.Drape(look, a, b, 0.03f, 2.88f, 0.12f, 0.05f); Tube("brass", new[] { a + Vector3.up * 2.93f, b + Vector3.up * 2.93f }, 0.016f, 10); var d = b - a;`,`void Curtain(Vector3 a, Vector3 b, string look, Vector3 wall) { Shell.Drape(look, a, b, 0.03f, 2.898f, 0.12f, 0.05f); Tube("brass", new[] { a + Vector3.up * 2.93f, b + Vector3.up * 2.93f }, 0.016f, 10); foreach (var e in new[] { a, b }) { var p = Vector3.Lerp(e, (a + b) / 2, 0.02f) + Vector3.up * 2.93f; Tube("brass", new[] { p, p + wall }, 0.011f, 8, 0, 0); Lathe("brass", p + wall, -wall.normalized, Line(0, 0.034f, 0.008f, 0.034f, 0.014f, 0.012f), 14, 0); Lathe("brass", e + Vector3.up * 2.93f, (e - (a + b) / 2).normalized, Line(-0.004f, 0.016f, 0.004f, 0.026f, 0.022f, 0.028f, 0.036f, 0.016f, 0.04f, 0), 12, 0); } var d = b - a;`],
[`Curtain(new Vector3(2.3f, 0, 18.7f), new Vector3(3.5f, 0, 18.7f), "cloth red"); Curtain(new Vector3(8.5f, 0, 18.7f), new Vector3(11.7f, 0, 18.7f), "cloth red"); Curtain(new Vector3(2.35f, 0, 16.6f), new Vector3(2.35f, 0, 18.7f), "cloth red");`,`Curtain(new Vector3(2.42f, 0, 18.7f), new Vector3(3.5f, 0, 18.7f), "cloth red", Vector3.forward * 0.15f); Curtain(new Vector3(8.5f, 0, 18.7f), new Vector3(11.7f, 0, 18.7f), "cloth red", Vector3.forward * 0.15f); Curtain(new Vector3(2.3f, 0, 16.6f), new Vector3(2.3f, 0, 18.58f), "cloth red", Vector3.left * 0.15f);`]]);
ed('Editor/Grounds.cs',[[`Heap("wall old brick", V(-30.9f, 0, -36.8f), 0.9f, 0.34f, 46, 0.17f, 5); Heap("wall old brick", V(-28.4f, 0, -35.5f), 0.8f, 0.4f, 40, 0.17f, 9); { var was = level; level = solids; Mound("Bricks", V(-30.9f, 0, -36.8f), 0.94f, 0.38f); Mound("Bricks", V(-28.4f, 0, -35.5f), 0.84f, 0.44f); level = was; }`,`{ var was = level; Bricks(V(-30.9f, 0, -36.8f), 0.9f, 0.34f, 78, 5); level = solids; Mound("Bricks", V(-30.9f, 0, -36.8f), 0.94f); level = was; Bricks(V(-28.4f, 0, -35.5f), 0.8f, 0.4f, 66, 9); level = solids; Mound("Bricks", V(-28.4f, 0, -35.5f), 0.84f); level = was; }`]]);
