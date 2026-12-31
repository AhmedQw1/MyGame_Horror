import fs from 'fs';
const E='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
// 1. the moon in the mist
ed(E+'Scripts/Sight.cs',[['        void From(Camera cam)\n        {\n',`#if VOLUMETRIC_FOG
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
`]]);
// 2. the projection booth
let p=E+'Editor/Furnish.Show.cs',t=fs.readFileSync(p,'utf8');
const a0=t.indexOf('            const float y = 4; Table(0, 27.7f, 1f, 1.1f, 0.86f, "iron"'),a1=t.indexOf('            P("Shelf_01", 4.7f, 25.2f, 270, y);');if(a0<0||a1<a0)throw 'booth';
t=t.slice(0,a0)+`            const float y = 4; Cinema(V(0, y, 27.45f), false); Cinema(V(-0.95f, y, 27.45f), true); Solid("Projectors", V(-0.475f, y + 1.15f, 27.5f), V(1.5f, 2.3f, 1.35f));
            // The board both of them hang on, under the window.
            using (Track("switchboard")) { var b = V(0.75f, y + 0.72f, 28.8f); Beam("panel", b, V(0.52f, 0.62f, 0.09f)); Beam("black", b + V(0, 0.02f, -0.047f), V(0.42f, 0.44f, 0.006f), null, 0); foreach (float x in new[] { -0.11f, 0.11f }) { Beam("brass", b + V(x, 0.1f, -0.06f), V(0.05f, 0.1f, 0.02f), null, 0); Beam("brass", b + V(x, 0.02f, -0.085f), V(0.012f, 0.13f, 0.012f), Quaternion.Euler(28, 0, 0), 0); Beam("wood", b + V(x, -0.05f, -0.12f), V(0.07f, 0.022f, 0.022f), Quaternion.Euler(28, 0, 0), 0); } for (int i = 0; i < 4; i++) Lathe("black", b + V(-0.15f + i * 0.1f, -0.15f, -0.05f), Vector3.back, Line(0, 0.026f, 0.024f, 0.022f, 0.024f, 0), 14, 0); foreach (float x in new[] { 0.14f, -0.81f }) Tube("cable", new[] { V(x, y + 0.05f, 28.02f), V(x, y + 0.012f, 28.2f), V(x + 0.1f, y + 0.012f, 28.72f), V(b.x + (x > 0 ? 0.08f : -0.08f), y + 0.012f, 28.78f), V(b.x + (x > 0 ? 0.08f : -0.08f), b.y - 0.29f, 28.8f) }, 0.011f, 6, 0.08f, 0); }
            // The bench where films were wound back, and what is left of the last one.
            Table(0.9f, 23.52f, 2.2f, 0.62f, 0.86f, "bench", true, 0, y); float top = y + 0.86f; foreach (var (x, r) in new[] { (0.35f, 0.19f), (1.25f, 0.15f) }) using (Track("rewinder")) { Beam("iron", V(x, top + 0.012f, 23.45f), V(0.14f, 0.024f, 0.2f)); Beam("iron", V(x, top + 0.14f, 23.4f), V(0.045f, 0.26f, 0.035f)); Tube("steel", new[] { V(x, top + 0.25f, 23.38f), V(x, top + 0.25f, 23.5f) }, 0.012f, 10, 0); Reel(V(x, top + 0.25f, 23.44f), r, Quaternion.identity); }
            Tube("iron", new[] { V(1.25f, top + 0.25f, 23.49f), V(1.33f, top + 0.31f, 23.5f), V(1.33f, top + 0.31f, 23.56f) }, 0.008f, 7, 0.02f, 0); Tube("wood", new[] { V(1.33f, top + 0.31f, 23.53f), V(1.33f, top + 0.31f, 23.6f) }, 0.014f, 9, 0); Beam("black", V(0.8f, top + 0.095f, 23.455f), V(0.9f, 0.002f, 0.032f), Quaternion.Euler(0, 0, 1.6f), 0); Beam("steel", V(0.8f, top + 0.022f, 23.455f), V(0.17f, 0.044f, 0.1f)); Beam("iron", V(0.84f, top + 0.056f, 23.48f), V(0.13f, 0.012f, 0.02f), Quaternion.Euler(0, 0, 9), 0);
            P("filmstrip_projector_8mm", 1.72f, 23.5f, 205, top, 1f, false); for (int i = 0; i < 4; i++) Tin(V(-0.02f + (i % 2) * 0.012f, top + i * 0.034f, 23.47f + (i % 3) * 0.008f), 0.15f, i); for (int i = 0; i < 3; i++) Tin(V(0.5f + (i % 2) * 0.01f, y + 0.24f + i * 0.034f, 23.52f), 0.17f, i + 2); for (int i = 0; i < 5; i++) Tin(V(1.3f - (i % 2) * 0.014f, y + 0.24f + i * 0.034f, 23.5f), 0.15f, i + 1);
            P("folding_wooden_stool", 0.75f, 24.25f, 12, y); P("metal_trash_can", 2.45f, 23.55f, 40, y); for (int k = 0; k < 3; k++) { var o = V(2.45f, y + 0.62f, 23.55f); Tube("black", Enumerable.Range(0, 15).Select(i => { float a = i * 0.62f + k * 2.1f; return o + V(Mathf.Cos(a) * (0.1f + k * 0.03f), 0.02f + 0.06f * Mathf.Sin(a * 0.7f + k) + i * 0.004f, Mathf.Sin(a) * (0.11f - k * 0.02f)); }).ToArray(), 0.006f, 5, 0, 0); }
            Make("Bench lamp", V(0.8f, y + 2.02f, 23.42f), V(0, -1, 0.12f), Lamp.Kind.Main, Styles.Lamp, 2.6f, 3.6f, 96, false, 0, V(0, -0.01f, 0), V(0.07f, 0.05f, 0.07f), "lamp on"); using (Track("bench lamp")) { Tube("iron", new[] { V(0.8f, y + 2.2f, 23.15f), V(0.8f, y + 2.2f, 23.42f), V(0.8f, y + 2.1f, 23.42f) }, 0.011f, 8, 0.05f, 0); Lathe("band green", V(0.8f, y + 2.12f, 23.42f), Vector3.down, Line(0, 0.02f, 0.02f, 0.045f, 0.06f, 0.075f, 0.12f, 0.15f, 0.125f, 0.15f, 0.07f, 0.07f, 0.03f, 0.03f), 22, 0); Lathe("iron", V(0.8f, y + 2.2f, 23.15f), Vector3.forward, Line(0, 0.05f, 0.012f, 0.05f, 0.012f, 0), 14, 0); }
            P("Shelf_01", 4.7f, 26.35f, 270, y); int tin = 0; foreach (var (h, o, n) in new[] { (0.4f, -0.2f, 5), (0.4f, 0.2f, 3), (0.95f, -0.2f, 2), (0.95f, 0.2f, 6), (1.4f, -0.18f, 4), (1.4f, 0.21f, 1) }) for (int i = 0; i < n; i++) Tin(V(4.7f + (tin % 3) * 0.006f, y + h + i * 0.034f, 26.35f + o + (tin++ % 2) * 0.008f), 0.15f, tin);
            Sign("Poster_Still", -2.1f, y + 1.72f, 23.16f, 0, 0.75f, 1.05f); Sign("Poster_Noise", 3.05f, y + 1.72f, 23.16f, 0, 0.6f, 0.84f);
`+t.slice(a1);
t=t.replace('        static void Booth()\n',()=>`        /// <summary>A flat tin for a film, with a lid and a label.</summary>
        static void Tin(Vector3 at, float r, int k)
        {
            using var track_ = Track("film tin"); Lathe(k % 4 == 1 ? "rust" : "steel", at, Vector3.up, Line(0, 0, 0, r - 0.004f, 0.002f, r, 0.014f, r, 0.015f, r + 0.003f, 0.031f, r + 0.003f, 0.033f, r, 0.033f, r - 0.012f, 0.031f, r - 0.016f, 0.031f, 0), 28); var q = Quaternion.Euler(0, k * 67f, 0); Beam("paper", at + V(0, 0.032f, 0) + q * V(0, 0, r * 0.3f), V(r * 0.9f, 0.0012f, r * 0.45f), q, 0);
        }
        /// <summary>A film projector as tall as a person: a foot of cast iron, the house of its lamp with a chimney, the head with the lens, and a drum for the film above and below. The one in the middle waits for a reel.</summary>
        static void Cinema(Vector3 f, bool full)
        {
            using var track_ = Track("cinema projector"); const string coat = "band green";
            Beam("iron", f + V(0, 0.04f, 0.02f), V(0.5f, 0.08f, 1.1f)); foreach (float x in new[] { -0.2f, 0.2f }) foreach (float z in new[] { -0.45f, 0.49f }) Lathe("steel", f + V(x, 0.08f, z), Vector3.up, Line(0, 0.022f, 0.016f, 0.022f, 0.016f, 0), 6, 0);
            Lathe(coat, f + V(0, 0, -0.08f), Vector3.up, Line(0.08f, 0.2f, 0.12f, 0.2f, 0.2f, 0.145f, 0.45f, 0.12f, 0.85f, 0.11f, 1.0f, 0.13f, 1.07f, 0.17f, 1.07f, 0), 26); Beam(coat, f + V(0, 1.13f, -0.08f), V(0.3f, 0.12f, 1.1f));
            // The house of the lamp: door, vents, handle, chimney.
            Beam(coat, f + V(0, 1.48f, -0.42f), V(0.42f, 0.58f, 0.58f)); Beam(coat, f + V(0, 1.785f, -0.42f), V(0.36f, 0.04f, 0.5f)); Beam("black", f + V(0.213f, 1.48f, -0.42f), V(0.008f, 0.45f, 0.45f), null, 0); Beam(coat, f + V(0.219f, 1.48f, -0.42f), V(0.012f, 0.43f, 0.43f), null, 0); foreach (float h in new[] { 1.34f, 1.62f }) Tube("iron", new[] { f + V(0.226f, h - 0.03f, -0.21f), f + V(0.226f, h + 0.03f, -0.21f) }, 0.012f, 8, 0, 0); Tube("brass", new[] { f + V(0.224f, 1.42f, -0.59f), f + V(0.255f, 1.42f, -0.59f), f + V(0.255f, 1.54f, -0.59f), f + V(0.224f, 1.54f, -0.59f) }, 0.008f, 8, 0.012f, 0); Lathe("brass", f + V(0.224f, 1.54f, -0.4f), Vector3.right, Line(0, 0.05f, 0.012f, 0.05f, 0.012f, 0.036f, 0.004f, 0.036f), 20, 0); Lathe("black", f + V(0.224f, 1.54f, -0.4f), Vector3.right, Line(0, 0.037f, 0.004f, 0.037f, 0.004f, 0), 18, 0);
            for (int i = 0; i < 6; i++) Beam("black", f + V(0, 1.36f + i * 0.045f, -0.711f), V(0.26f, 0.014f, 0.006f), null, 0); Lathe("iron", f + V(0, 1.8f, -0.42f), Vector3.up, Line(0, 0.105f, 0.03f, 0.105f, 0.05f, 0.08f), 20); Tube("pipe", new[] { f + V(0, 1.8f, -0.42f), f + V(0, 3.02f, -0.42f) }, 0.07f, 16, 0, 1, true); Lathe("iron", f + V(0, 2.96f, -0.42f), Vector3.up, Line(0, 0.07f, 0, 0.13f, 0.03f, 0.13f), 20, 0);
            // The head: gears, a wheel to turn it by hand, a motor and the lens.
            Beam("black", f + V(0, 1.46f, 0.13f), V(0.2f, 0.54f, 0.34f)); Beam(coat, f + V(0, 1.46f, -0.085f), V(0.14f, 0.24f, 0.1f)); Beam("steel", f + V(0.103f, 1.46f, 0.13f), V(0.008f, 0.48f, 0.28f), null, 0); foreach (var (h, z, r) in new[] { (1.64f, 0.1f, 0.032f), (1.5f, 0.2f, 0.022f), (1.38f, 0.08f, 0.022f), (1.27f, 0.14f, 0.032f) }) Lathe("brass", f + V(0.106f, h, z), Vector3.right, Line(0, r * 0.6f, 0.012f, r * 0.6f, 0.012f, r, 0.02f, r, 0.02f, r * 0.7f, 0.045f, r * 0.7f, 0.045f, r, 0.053f, r, 0.053f, 0), 18, 0);
            Lathe("steel", f + V(-0.1f, 1.42f, 0.13f), Vector3.left, Line(0, 0.02f, 0.03f, 0.02f, 0.03f, 0.1f, 0.055f, 0.1f, 0.055f, 0.08f, 0.04f, 0.075f, 0.04f, 0.025f, 0.075f, 0.025f, 0.075f, 0), 26, 0); Lathe("iron", f + V(-0.2f, 1.2f, -0.18f), Vector3.forward, Line(0, 0, 0, 0.055f, 0.02f, 0.075f, 0.2f, 0.075f, 0.22f, 0.055f, 0.22f, 0.012f, 0.27f, 0.012f, 0.27f, 0), 20);
            Lathe("black", f + V(0, 1.5f, 0.29f), Vector3.forward, Line(0, 0.075f, 0.05f, 0.075f, 0.05f, 0.052f, 0.2f, 0.052f, 0.2f, 0), 24); Lathe("brass", f + V(0, 1.5f, 0.35f), Vector3.forward, Line(0, 0.052f, 0, 0.06f, 0.03f, 0.06f, 0.03f, 0.052f), 24, 0); Lathe("brass", f + V(0, 1.5f, 0.46f), Vector3.forward, Line(0, 0.052f, 0, 0.066f, 0.05f, 0.07f, 0.05f, 0.054f, 0.03f, 0.05f), 24, 0); Ball("glass", f + V(0, 1.5f, 0.488f), V(0.1f, 0.1f, 0.02f), 18, 8, null, null, false, 0);
            // Two open drums, and the film that runs from one to the other.
            foreach (var c in new[] { f + V(0, 2.03f, 0.1f), f + V(0, 0.8f, 0.36f) }) { Lathe("black", c + V(-0.055f, 0, 0), Vector3.right, Line(0, 0, 0, 0.25f, 0.012f, 0.262f, 0.1f, 0.262f, 0.1f, 0.248f, 0.014f, 0.242f, 0.014f, 0), 38); Lathe("steel", c + V(-0.04f, 0, 0), Vector3.right, Line(0, 0.012f, 0.085f, 0.012f, 0.085f, 0), 12, 0); }
            Beam("black", f + V(0, 1.75f, 0.1f), V(0.08f, 0.06f, 0.12f)); Beam("iron", f + V(0, 1.07f, 0.36f), V(0.08f, 0.06f, 0.12f)); Reel(f + V(-0.022f, 0.8f, 0.36f), 0.2f, Quaternion.Euler(0, 90, 0)); if (full) { Reel(f + V(-0.022f, 2.03f, 0.1f), 0.21f, Quaternion.Euler(0, 90, 0)); Beam("black", f + V(0.13f, 1.74f, 0.13f), V(0.03f, 0.22f, 0.003f), Quaternion.Euler(8, 0, 0), 0); Beam("black", f + V(0.13f, 1.12f, 0.2f), V(0.03f, 0.3f, 0.003f), Quaternion.Euler(-24, 0, 0), 0); }
        }

        static void Booth()
`);
fs.writeFileSync(p,t);
ed(E+'Editor/Works.Quests.cs',[['Work(o, 10, V(0, 5.12f, 27.5f), 2.3f);','Work(o, 10, V(0, 5.4f, 26.78f), 2.3f);'],['V(0.13f, 5.36f, 27.75f), Yaw(90)','V(0.006f, 6.03f, 27.55f), Yaw(90)'],['Dot("Projector lamp", t, V(0, 5.3f, 28.1f)','Dot("Projector lamp", t, V(0, 5.5f, 28.15f)']]);
// 3. the cellar under the stage
ed(E+'Editor/Furnish.Cellar.cs',[['            // Pipes, cables and what else a cellar collects.\n',`            // Painted scenery on a cart: a wood at night on one side, a house on the other.
            using (Track("scenery cart"))
            {
                var c = V(-4.6f, y, 43.5f); foreach (var s in new[] { -1, 1 }) { Beam("board", c + V(s * 0.4f, 0.17f, 0), V(0.07f, 0.1f, 2.5f)); foreach (float z in new[] { -1.05f, 1.05f }) Lathe("iron", c + V(s * 0.4f - 0.02f, 0.065f, z), Vector3.right, Line(0, 0, 0, 0.055f, 0.006f, 0.065f, 0.034f, 0.065f, 0.04f, 0.055f, 0.04f, 0), 16); }
                foreach (float z in new[] { -1.05f, 0, 1.05f }) { Beam("board", c + V(0, 0.17f, z), V(0.87f, 0.08f, 0.08f)); foreach (var s in new[] { -1, 1 }) Beam("board", c + V(s * 0.12f, 1.0f, z), V(0.05f, 1.66f, 0.07f), Quaternion.Euler(0, 0, s * 9f)); } Beam("board", c + V(0, 1.8f, 0), V(0.08f, 0.08f, 2.3f));
                List<Vector2> Of(params float[] n) => Line(n).ToList(); List<Vector2> Round(float x, float h, float r) => Enumerable.Range(0, 26).Select(i => new Vector2(x + Mathf.Cos(i * Mathf.PI / 13) * r, h + Mathf.Sin(i * Mathf.PI / 13) * r)).ToList();
                foreach (var s in new[] { -1, 1 })
                {
                    var q = Quaternion.Euler(-9, s * 90, 0); var o = c + V(s * 0.42f, 0.22f, 0); Vector3 At(float z) => o + q * V(0, 0, z);
                    if (s > 0)
                    {
                        Board("sign blue", "board", At(0), q, Of(-1.12f, 0, 1.12f, 0, 1.12f, 1.62f, -1.12f, 1.62f), 0.024f); Board("sign cream", "sign cream", At(0.018f), q, Round(0.62f, 1.26f, 0.2f), 0.012f, 0);
                        foreach (var (x, h, w, z) in new[] { (-0.72f, 1.42f, 0.62f, 0.02f), (0.05f, 1.2f, 0.56f, 0.02f), (0.78f, 0.92f, 0.5f, 0.02f), (-0.28f, 0.8f, 0.46f, 0.04f) }) { var tree = new List<Vector2> { new Vector2(x - 0.045f, 0.02f), new Vector2(x + 0.045f, 0.02f), new Vector2(x + 0.045f, h * 0.18f) }; for (int i = 0; i < 4; i++) { float b = h * (0.18f + i * 0.2f), g = w * (0.5f - i * 0.105f); tree.Add(new Vector2(x + g, b)); tree.Add(new Vector2(x + g * 0.42f, b + h * 0.19f)); } tree.Add(new Vector2(x, h)); for (int i = 3; i >= 0; i--) { float b = h * (0.18f + i * 0.2f), g = w * (0.5f - i * 0.105f); tree.Add(new Vector2(x - g * 0.42f, b + h * 0.19f)); tree.Add(new Vector2(x - g, b)); } tree.Add(new Vector2(x - 0.045f, h * 0.18f)); Board("sign green", "board", At(z), q, tree, 0.016f, 0); }
                    }
                    else
                    {
                        Board("sign cream", "board", At(0), q, Of(-0.95f, 0, 0.95f, 0, 0.95f, 1.02f, 0, 1.6f, -0.95f, 1.02f), 0.024f); Board("card red", "board", At(0.02f), q, Of(-1.08f, 0.98f, -0.98f, 0.9f, 0, 1.5f, 0.98f, 0.9f, 1.08f, 0.98f, 0, 1.66f), 0.018f, 0); Board("sign green", "board", At(0.018f), q, Of(-0.2f, 0, 0.2f, 0, 0.2f, 0.74f, -0.2f, 0.74f), 0.014f, 0); Beam("yellow", o + q * V(0.13f, 0.36f, 0.032f), V(0.035f, 0.035f, 0.012f), q, 0);
                        foreach (float x in new[] { -0.6f, 0.6f }) { Board("sign blue", "board", At(0.018f), q, Of(x - 0.2f, 0.34f, x + 0.2f, 0.34f, x + 0.2f, 0.76f, x - 0.2f, 0.76f), 0.012f, 0); Beam("sign gold", o + q * V(x, 0.55f, 0.03f), V(0.03f, 0.42f, 0.008f), q, 0); Beam("sign gold", o + q * V(x, 0.55f, 0.03f), V(0.4f, 0.03f, 0.008f), q, 0); }
                    }
                }
                Solid("Scenery", c + V(0, 0.95f, 0), V(1.0f, 1.9f, 2.5f));
            }
            // Backdrops of the last shows, rolled up on two trestles.
            using (Track("backdrops"))
            {
                var c = V(6.6f, y, 43.5f); foreach (float x in new[] { -1.0f, 1.0f }) { Beam("board", c + V(x, 0.56f, 0), V(0.09f, 0.09f, 0.95f)); foreach (var s in new[] { -1, 1 }) { Beam("board", c + V(x, 0.27f, s * 0.36f), V(0.07f, 0.56f, 0.07f), Quaternion.Euler(-s * 8, 0, 0)); Beam("board", c + V(x, 0.76f, s * 0.44f), V(0.06f, 0.34f, 0.05f)); } Beam("board", c + V(x, 0.2f, 0), V(0.04f, 0.07f, 0.78f)); }
                foreach (var (look, h, z, r, shift) in new[] { ("cloth white", 0.735f, -0.27f, 0.13f, 0.05f), ("cloth red", 0.725f, 0.0f, 0.12f, -0.08f), ("cloth blue", 0.735f, 0.265f, 0.13f, 0.1f), ("cloth green", 0.935f, -0.135f, 0.11f, -0.04f), ("cloth white", 0.94f, 0.13f, 0.115f, 0.07f) })
                {
                    var o = c + V(shift - 1.5f, h, z); Lathe(look, o, Vector3.right, Line(0, 0.034f, 0.004f, r * 0.45f, 0, r * 0.5f, 0.006f, r * 0.75f, 0, r * 0.8f, 0, r, 3f, r, 3f, r * 0.8f, 2.994f, r * 0.75f, 3f, r * 0.5f, 2.996f, r * 0.45f, 3f, 0.034f), 26); Tube("wood", new[] { o - V(0.07f, 0, 0), o + V(3.07f, 0, 0) }, 0.034f, 12, 0); foreach (float x in new[] { 0.5f, 1.55f, 2.5f }) Lathe("rope", o + V(x, 0, 0), Vector3.right, Line(0, r - 0.002f, 0.004f, r + 0.008f, 0.016f, r + 0.008f, 0.02f, r - 0.002f), 24, 0); Beam("paper", o + V(-0.012f, -r * 0.55f, 0), V(0.002f, 0.07f, 0.045f), Quaternion.Euler(12, 0, 0), 0);
                }
                Solid("Backdrops", c + V(0, 0.55f, 0), V(3.15f, 1.1f, 0.95f));
            }
            // Rope, hung up on the columns.
            foreach (var (x, z, side) in new[] { (4.6f, 45.6f, -1), (8.6f, 41.4f, 1), (-4.6f, 41.4f, -1) }) using (Track("rope coil"))
            {
                var o = V(x, y + 1.36f, z + side * 0.115f); Tube("iron", new[] { o - V(0, 0, side * 0.03f), o + V(0, 0, side * 0.1f), o + V(0, 0.05f, side * 0.115f) }, 0.009f, 7, 0.02f, 0); for (int k = 0; k < 5; k++) { float r = 0.15f + D_(k * 13 + 3) * 0.012f, sag = 0.045f + 0.01f * (k % 3); Tube("rope", Enumerable.Range(0, 23).Select(i => { float a = i * Mathf.PI * 2 / 22; return o + V(Mathf.Sin(a) * r * 0.82f, 0.012f - r - sag / 2 + Mathf.Cos(a) * (r + sag / 2), side * (0.02f + k * 0.017f)); }).ToArray(), 0.0105f, 6, 0, 0); } Tube("rope", new[] { o + V(-0.05f, -0.16f, side * 0.1f), o + V(0.06f, -0.17f, side * 0.105f), o + V(0.03f, -0.42f, side * 0.08f) }, 0.0105f, 6, 0.03f, 0);
            }

            // Pipes, cables and what else a cellar collects.
`]]);
