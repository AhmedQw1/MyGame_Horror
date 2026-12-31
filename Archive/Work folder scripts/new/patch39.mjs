import fs from 'fs'; const D='st2/Assets/MonsterSuit/'; const E=(f,...rs)=>{ let t=fs.readFileSync(D+f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+' '+t.split(a).length+' '+a.slice(0,90); t=t.replace(a,()=>b); } fs.writeFileSync(D+f,t); };
// ---- the ground: no hole behind the laundry, no slit along the bank ----
E('Editor/Grounds.cs',
 ['x < 0 ? 1 - S(-35, -31, z) : S(26, 29, x));','x < 0 ? 1 - S(-35, -31, z) : S(26, 29, x) * S(0, 6, Bank - z));'],
 ['.Concat(new[] { -21f, Bank, 29f, 49f, Lane })','.Concat(new[] { -21f, Bank, 27f, 29f, 49f, Lane })'],
 ['new Rect(-22, -21, 48, 50), new Rect(-12, 29, 34, 20)','new Rect(-22, -21, 48, 48), new Rect(-12, 27, 38, 2), new Rect(-12, 29, 34, 20)'],
 [`                var mesh = new Mesh { name = "Grounds " + part };`,`                // The two halves meet at the bank. Where one lies higher, a step of earth joins them.
                for (int i = part * 20; i < Mathf.Min(part * 20 + 20, xs.Count - 1); i++)
                {
                    float x0 = xs[i], x1 = xs[i + 1]; if (x0 >= -22.1f && x1 <= 26.1f) continue; float a0 = Level(x0, Bank, true), b0 = Level(x0, Bank, false), a1 = Level(x1, Bank, true), b1 = Level(x1, Bank, false); if (Mathf.Abs(a0 - b0) + Mathf.Abs(a1 - b1) < 0.002f) continue;
                    foreach (int s in new[] { -1, 1 }) { int q = v.Count; foreach (var (x, y) in new[] { (x0, Mathf.Min(a0, b0) - 0.02f), (x0, Mathf.Max(a0, b0)), (x1, Mathf.Min(a1, b1) - 0.02f), (x1, Mathf.Max(a1, b1)) }) { v.Add(V(x, y, Bank)); n.Add(V(0, 0.5f, s).normalized); t.Add(new Vector4(1, 0, 0, -1)); uv.Add(new Vector2(-(Lane - Bank) - 24 - y, 640 + x * 0.5f)); } tri.AddRange(s < 0 ? new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 } : new[] { q, q + 2, q + 1, q + 2, q + 3, q + 1 }); }
                }
                var mesh = new Mesh { name = "Grounds " + part };`],
 // ---- outer walls that meet must not lie in the same plane ----
 ['static void Outer(string look, bool alongX','static int outers;\n        static void Outer(string look, bool alongX'],
 ['float face = line + way * 0.25f; Vector3 P(float u','float own = 0.045f + 0.011f * (outers++ % 5); float face = line + way * 0.25f; Vector3 P(float u'],
 ['Beam(look, P(u, (y0 + y1) / 2, 0.06f), Size(0.46f, y1 - y0, 0.2f), null, 1, room);','Beam(look, P(u, (y0 + y1) / 2, own), Size(0.42f + own, y1 - y0, 0.2f), null, 1, room);'],
 ['const string red = "wall brick", old = "wall old brick"; const float up = 7.9f, tall = 9.8f;','const string red = "wall brick", old = "wall old brick"; const float up = 7.9f, tall = 9.8f; outers = 0;'],
 ['Outer(old, false, -22, -1, 9, 27.2f, 0, 4.2f, true,','Outer(old, false, -22, -1, 9.2f, 27.2f, 0, 4.2f, true,']);
// ---- the gate of the yard gets the rail its bars once rolled over ----
E('Editor/Outside.cs',['            // Two open gates of iron bars.','            Beam("floor plate", V(-9, -0.004f, -36.02f), V(5.1f, 0.03f, 0.46f), null, 0, room);\n            // Two open gates of iron bars.']);
// ---- roof windows: frames hang a little lower than the roof, and there is a sky behind them ----
E('Editor/Shell.cs',
 [`        static readonly (string, float, float, float, float)[] skylights = { ("Hall", -6.6f, -4.6f, -9.6f, 9.6f), ("Hall", 0.4f, 2.4f, -9.6f, 9.6f), ("Dye", 4f, 6.4f, 14f, 24f), ("Store", 15f, 17f, -9.6f, -0.4f) };`,`        static (string, float, float, float, float)[] skylights => Map.Skylights;`],
 ['var c = new Vector3((x0 + x1) / 2, top + up / 2, (a + b) / 2);','const float low = 0.025f; var c = new Vector3((x0 + x1) / 2, top + (up - low) / 2, (a + b) / 2);'],
 ['new Vector3(x1 - x0 + 0.1f, up, 0.08f), null, 2, mid); Beam("iron", c + new Vector3(q * (x1 - x0) / 2, 0, 0), new Vector3(0.08f, up, b - a), null, 2, mid);','new Vector3(x1 - x0 + 0.1f, up + low, 0.08f), null, 2, mid); Beam("iron", c + new Vector3(q * (x1 - x0) / 2, 0, 0), new Vector3(0.08f, up + low - 0.004f, b - a), null, 2, mid);']);
E('Scripts/Map.cs',['public static Room[] rooms =>','/// <summary>Roof windows: room, from and to on z, from and to on x.</summary>\n        public static readonly (string, float, float, float, float)[] Skylights = { ("Hall", -6.6f, -4.6f, -9.6f, 9.6f), ("Hall", 0.4f, 2.4f, -9.6f, 9.6f), ("Dye", 4f, 6.4f, 14f, 24f), ("Store", 15f, 17f, -9.6f, -0.4f) };\n        public static Room[] rooms =>']);
E('Scripts/OpenAir.cs',
 ['var cam = Camera.main; if (cam != null) Set(cam, false); RenderSettings.skybox = null; var sun','var cam = Camera.main; if (cam != null) Set(cam, false); var sun'],
 ['public static void Set(Camera cam, bool open) { cam.clearFlags = open ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.farClipPlane','/// <summary>The sky is always there: from inside it shows through the windows in the roof.</summary>\n        public static void Set(Camera cam, bool open) { var air = Find(); if (air != null && air.sky != null) RenderSettings.skybox = air.sky; cam.clearFlags = air != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.farClipPlane']);
// ---- the stage: the opening has sides and a top, and the slide begins at its mouth ----
E('Editor/Shell.Show.cs',
 ['Beam("wood", V(0, 0.965f, 40.9f), V(20f, 0.08f, 0.36f), null, 1, front);','Beam("wood", V(0, 0.965f, 40.9f), V(20.3f, 0.08f, 0.36f), null, 1, front); foreach (var s in new[] { -1, 1 }) Beam("wood", V(s * 10.05f, 3.6f, 41.02f), V(0.12f, 5.3f, 0.36f), null, 1, front); Beam("wood", V(0, 6.25f, 41.02f), V(20.3f, 0.12f, 0.36f), null, 1, front);'],
 ['float end = 0; while (Slide.At(end, out _).z < Slide.Mouth) end += 0.25f;','float end = 0; while (Slide.At(end, out _).z < Slide.Mouth + 0.12f) end += 0.05f;']);
