import fs from 'fs';
const S = 'C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad', T = S + '/st2/Assets/MonsterSuit/'; let n = 0;
function edit(f, ...pairs) { let t = fs.readFileSync(f, 'utf8'); const crlf = t.includes('\r\n'); if (crlf) t = t.replaceAll('\r\n', '\n'); for (const [a, b] of pairs) { const c = t.split(a).length - 1; if (c !== 1) { console.log('NOT ONCE (' + c + ') in ' + f.split('/').pop() + ': ' + a.slice(0, 90)); process.exit(1) } t = t.replace(a, () => b); n++ } if (crlf) t = t.replaceAll('\n', '\r\n'); fs.writeFileSync(f, t) }
edit(T + 'Editor/Outside.cs', ['o.sky = Sky(); o.look = Air();', 'o.sky = Sky(); o.look = Air(); o.night = Factory.NightSky(); o.dark = Factory.Dark();']);
edit(T + 'Editor/Factory.cs', ['        static Cubemap Dark()\n', `        /// <summary>The night sky as a small picture on a cube, for puddles, glass and paint outside. The same colors as in Sky.shader, with the moon as a soft spot.</summary>
        public static Cubemap NightSky()
        {
            string path = Art.Root + "/Prefabs/Night sky.cubemap"; AssetDatabase.DeleteAsset(path); const int n = 64; var c = new Cubemap(n, TextureFormat.RGBAHalf, true) { name = "Night sky" }; var moon = new Vector3(0.334f, 0.454f, 0.826f).normalized;
            foreach (CubemapFace f in System.Enum.GetValues(typeof(CubemapFace)))
            {
                if (f == CubemapFace.Unknown) continue; var px = new Color[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2 - 1, v = 1 - (y + 0.5f) / n * 2; var d = (f switch { CubemapFace.PositiveX => new Vector3(1, v, -u), CubemapFace.NegativeX => new Vector3(-1, v, u), CubemapFace.PositiveY => new Vector3(u, 1, -v), CubemapFace.NegativeY => new Vector3(u, -1, v), CubemapFace.PositiveZ => new Vector3(u, v, 1), _ => new Vector3(-u, v, -1) }).normalized;
                    float up = Mathf.Pow(Mathf.Clamp01(d.y), 0.55f), m = Mathf.Clamp01(Vector3.Dot(d, moon)), cloud = Mathf.PerlinNoise(d.x / (Mathf.Abs(d.y) + 0.3f) * 1.4f + 20, d.z / (Mathf.Abs(d.y) + 0.3f) * 1.4f + 20); var q = Color.Lerp(new Color(0.030f, 0.050f, 0.078f), new Color(0.010f, 0.018f, 0.034f), up) * (0.65f + 0.8f * cloud) + new Color(0.30f, 0.48f, 0.78f) * (Mathf.Pow(m, 60) * 0.35f + Mathf.Pow(m, 8) * 0.05f + Mathf.Pow(m, 900) * 1.6f); if (d.y < 0) q *= Mathf.Lerp(1f, 0.25f, Mathf.Clamp01(-d.y * 4)); q.a = 1; px[y * n + x] = q;
                }
                c.SetPixels(px, f);
            }
            c.SmoothEdges(2); c.Apply(true); c.wrapMode = TextureWrapMode.Clamp; AssetDatabase.CreateAsset(c, path); return c;
        }

        internal static Cubemap Dark()
`]);
console.log(n, 'edits');
