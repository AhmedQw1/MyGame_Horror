import fs from 'fs';
const B = 'st2/Assets/MonsterSuit/';
const E = (f, rs) => { let t = fs.readFileSync(B + f, 'utf8'); for (const [a, b] of rs) { const n = t.split(a).length - 1; if (n !== 1) throw new Error(f + ': ' + n + ' times: ' + a.slice(0, 110)); t = t.replace(a, () => b); } fs.writeFileSync(B + f, t); console.log('ok', f, rs.length); };
// from ... to (without the end) replaced
const Cut = (f, from, to, by) => { let t = fs.readFileSync(B + f, 'utf8'); const i = t.indexOf(from), j = t.indexOf(to, i + from.length); if (i < 0 || j < 0 || t.indexOf(from, i + 1) >= 0) throw new Error(f + ': cut ' + from.slice(0, 80) + ' ' + i + ' ' + j); fs.writeFileSync(B + f, t.slice(0, i) + by + t.slice(j)); console.log('ok cut', f); };

E('Editor/Art.cs', [
[`        /// <summary>The highest thing drawn below these points, between two heights.`,
`        /// <summary>How far the lowest point of a model lies from its own zero point, turned and scaled like this. This is how heads of every shape stand on a shelf.</summary>
        public static float Lowest(string name, Quaternion turn, float scale, Vector3? up = null)
        {
            var n = up ?? Vector3.up; float low = float.MaxValue; var place = Matrix4x4.TRS(Vector3.zero, turn, Vector3.one * scale); foreach (var f in Asset(name).GetComponentsInChildren<MeshFilter>()) { var m = place * f.transform.localToWorldMatrix; foreach (var v in f.sharedMesh.vertices) low = Mathf.Min(low, Vector3.Dot(n, m.MultiplyPoint3x4(v))); } return low;
        }

        /// <summary>The highest thing drawn below these points, between two heights.`],
[`            if (key == "VanGauge") { m.SetTexture("_EmissionMap", color); }`,
`            if (key == "VanGauge") { m.SetTexture("_EmissionMap", color); }
            // Things as big as a car would look like plastic from close by, so the weave of the cloth is laid over their own picture.
            bool cloth = key == "Merry" || key.StartsWith("Float_"); Key(m, "_DETAIL_MULX2", cloth);
            if (cloth) { m.SetTexture("_DetailAlbedoMap", Tex("Surfaces/velour_velvet_detail")); m.SetTexture("_DetailNormalMap", Tex("Surfaces/velour_velvet_normal")); m.SetTextureScale("_DetailAlbedoMap", Vector2.one * (key == "Merry" ? 26 : 18)); m.SetFloat("_DetailAlbedoMapScale", 1f); m.SetFloat("_DetailNormalMapScale", 0.6f); }`],
]);

E('Editor/ArtImport.cs', [
[`bool data = Name.EndsWith("_mask") ||`, `bool data = Name.EndsWith("_mask") || Name.EndsWith("_detail") ||`],
[`bool sheet = Name.StartsWith("Mascots_"); // eight heads share it`, `bool sheet = Name.StartsWith("Mascots_"), half = Name.StartsWith("Merry_") || Name.StartsWith("Containers_"); // eight heads share the first one`],
[`t.maxTextureSize = sheet ? data ? 2048 : 4096 : data ? 1024 : big ? 2048 : 1024;`, `t.maxTextureSize = sheet ? data ? 2048 : 4096 : data ? 1024 : big || half ? 2048 : 1024;`],
[`!assetPath.Contains("/Decals/") && !Name.StartsWith("Mascots_"))`, `!assetPath.Contains("/Decals/") && !Own(Name))`],
[`        /// <summary>Unity wants metal in red, shade in green and smoothness in alpha.`, `        /// <summary>Pictures that were made for this game. They are right as they are.</summary>
        static bool Own(string name) => name.StartsWith("Mascots_") || name.StartsWith("Merry_") || name.StartsWith("Containers_") || name.StartsWith("Float_");

        /// <summary>Unity wants metal in red, shade in green and smoothness in alpha.`],
]);

Cut('Editor/Outside.cs', `        static void Container(Vector3 at, float yaw, string look)`, `        // ---------- the front of the factory ----------`,
`        /// <summary>A shipping container, see ArtSource/Costume Works/container.py. Red, blue, green or rust.</summary>
        static void Container(Vector3 at, float yaw, string look, bool far = false) => Put("Container_" + look.Replace("band ", "") + (far ? "_far" : ""), at, yaw);

`);

Cut('Editor/Grounds.cs', `        /// <summary>The first draft of the heads, made of balls.</summary>`, `        // ---------- the scrapyard ----------`,
`        /// <summary>The same, but it stands on something: the point is where it touches.</summary>
        public static void Rest(int kind, Vector3 on, Quaternion q, float s, int fine = 14, Vector3? up = null)
        {
            var n = up ?? Vector3.up; Mascot(kind, on - n * (Lowest("Mascot_" + ((kind % 8 + 8) % 8) + (fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far"), q, s, n) + 0.006f), q, s, fine);
        }

`);
E('Editor/Grounds.cs', [
[`Mascot(k + seed + (y > 1 ? 3 : 0), V(x, y + 0.36f, z) + q * V(-1.6f + k * 1.07f, 0, 0),`, `Rest(k + seed + (y > 1 ? 3 : 0), V(x, y + 0.03f, z) + q * V(-1.6f + k * 1.07f, 0, 0),`],
[`{ Mascot(kd, V(x, s * 0.42f - 0.05f, z), Quaternion.LookRotation(`, `{ Rest(kd, V(x, On(x, z) - 0.04f, z), Quaternion.LookRotation(`],
[`new[] { "band red", "band green", "rust", "band blue" }[k % 4]); Beam("iron", V(x, 5.36f, 69)`, `new[] { "band red", "band green", "rust", "band blue" }[k % 4], true); Beam("iron", V(x, 5.36f, 69)`],
]);
E('Editor/Works.Fun.cs', [[`Outside.Mascot(i * 3 + many, V(0, 0.24f, 0), Quaternion.identity, 0.52f, 14)`, `Outside.Rest(i * 3 + many, Vector3.zero, Quaternion.identity, 0.52f, 14)`]]);
E('Editor/Outside.Drive.cs', [[`Mascot(4, P(0, 1.0f, -0.9f), q * Quaternion.Euler(8, 200, 0), 1.7f, 20);`, `Rest(4, P(0, 0.08f, -0.9f), q * Quaternion.Euler(8, 200, 0), 1.7f, 20, q * Vector3.up);`]]);
E('Editor/Works.Quests.cs', [
[`Outside.Mascot(k, V(0, 0.2f, 0), Quaternion.identity, 0.5f, 10)`, `Outside.Rest(k, V(0, -0.05f, 0), Quaternion.identity, 0.5f, 10)`],
[`Outside.Mascot(k, V(0, 0.3f, 0), Quaternion.identity, 0.62f, 18)`, `Outside.Rest(k, Vector3.zero, Quaternion.identity, 0.62f, 18)`],
[`Ball("merry", V(0, -0.15f, 0) * big, V(0.27f, 0.31f, 0.17f) * big, 14, 9)); l.localPosition = V(e * 0.2f, 0.27f, 0.405f) * big;`, `Ball("merry", V(0, -0.095f, 0) * big, V(0.196f, 0.2f, 0.19f) * big, 18, 12)); l.localPosition = V(e * 0.19f, 0.232f, 0.388f) * big;`],
[`Look(eye[0], t, On(0.36f, 0.42f, -0.24f), 0.98f, true, 180).gameObject, Look(eye[1], t, On(-0.36f, 0.42f, -0.24f), 0.98f, true, 180).gameObject, Look(nose, t, On(0, 0.1f, 0.26f), 0.9f, false, 180).gameObject }`, `Look(eye[0], t, c + V(-0.9f, 1.26f, -1.25f), 0.98f, true, 180).gameObject, Look(eye[1], t, c + V(0.9f, 1.26f, -1.25f), 0.98f, true, 180).gameObject, Look(nose, t, c + V(0, 0.42f, -2.0f), 0.9f, false, 180).gameObject }`],
]);

// Merry in the hall: the sculpted head.
E('Editor/Furnish.Show.cs', [
[`            Vector3 On(float x, float y, float off = 0) { var u = V(x, y, Mathf.Sqrt(Mathf.Max(0, 1 - x * x - y * y))); var n = V(u.x / size.x, u.y / size.y, u.z / size.z).normalized; return c + q * (Vector3.Scale(u, size / 2) + n * off); }
            Ball("merry", c, size, 84, 60, Cut, q); Ball("black", c, size * 0.965f, 60, 44, Cut, q, true, 0);
`, `            // Sewn from teddy, see ArtSource/Costume Works/big.py. One unit of it is five meters. His eyes, his nose and his teeth belong to the first order.
            Put("Merry", c, q, Vector3.one * 5f, true, At.Origin);
            // What you see through his mouth: a dark belly, behind the eye sockets and around the way down.
            var belly = c + V(0, -0.6f, 0); var half = V(2.2f, 1.5f, 1.68f); Ball("black", belly, half * 2, 48, 36, u => u.z > 0 && Sq(u.x * half.x / 1.03f) + Sq((u.y * half.y + 0.15f) / 0.78f) < 1, q, true, 0);
`]]);
Cut('Editor/Furnish.Show.cs', `            void Loop(string look, float x, float y, float rx, float ry, float thick, float off = 0)`, `            Solid("Merrys sign",`, ``);
Cut('Editor/Furnish.Show.cs', `            foreach (var s in new[] { -1, 1 }) { Ball("cloth red", On(s * 0.68f, -0.02f, -0.06f)`, `            SolidBall("Merry", c, size, 28, 20, Cut, q);`, ``);

// Merry on the roof: the same head, six times as big as the model and half again.
Cut('Editor/Outside.Drive.cs', `                var size = V(6.6f, 6.4f, 5.8f); Vector3 On(float x, float y, float off = 0)`, `                foreach (var s in new[] { -1, 1 }) Lathe("cloth red", V(0, -3.0f, 1.0f)`,
`                // The same face as in the hall. He sits on his ring, one eye has come loose, and his teeth are too long.
                const float s6 = 6f; Vector3 M(float x, float y, float z) => V(x, y, z) * s6 + V(0, -0.55f, 0); Put("Merry_mid", M(0, 0, 0), Quaternion.identity, Vector3.one * s6, true, At.Origin);
                Ball("bone", M(-0.18f, 0.2f, 0.3f), V(1.16f, 1.16f, 1.16f), 22, 14, null, null, false, 0); Lathe("dye green", M(-0.18f, 0.2f, 0.3f), V(-0.12f, -0.45f, 1), Line(0.47f, 0.34f, 0.53f, 0.26f, 0.57f, 0.14f, 0.59f, 0), 20, 0); Lathe("black", M(-0.18f, 0.2f, 0.3f), V(-0.12f, -0.45f, 1), Line(0.555f, 0.19f, 0.58f, 0.12f, 0.6f, 0), 16, 0); Ball("iron", M(0.18f, 0.252f, 0.235f), V(1.2f, 1.2f, 0.9f), 20, 14, null, null, false, 0);
                Ball("hazard red", M(0, 0.084f, 0.405f), V(1.2f, 1.1f, 1.1f), 24, 16); for (int i = -3; i <= 3; i++) { float a = Mathf.PI / 2 + i * 0.27f; Beam("bone", M(Mathf.Cos(a) * 0.185f, -0.165f + Mathf.Sin(a) * 0.12f, 0.33f - Mathf.Abs(i) * 0.008f), V(0.27f, 0.42f, 0.13f), Quaternion.Euler(0, -i * 7f, i * 6f)); }
`);
E('Editor/Outside.Drive.cs', [
[`Lathe("cloth red", V(0, -3.0f, 1.0f), V(s, 0.12f, 0),`, `Lathe("cloth red", V(0, -2.86f, 2.1f), V(s, 0.12f, 0),`],
[`eye.transform.localPosition = V(1.18f, 1.1f, 2.62f);`, `eye.transform.localPosition = V(1.08f, 0.96f, 1.62f);`],
[`Ball("lamp on", Vector3.zero, V(1.3f, 1.3f, 0.62f), 22, 14, null, null, false, 0)`, `Ball("lamp on", Vector3.zero, V(1.08f, 1.08f, 0.7f), 22, 14, null, null, false, 0)`],
[`eye.bulb.transform.localPosition = V(0, 0, 0.5f);`, `eye.bulb.transform.localPosition = V(0, 0, 0.6f);`],
]);

// ---------- the check of what a player sees ----------
E('Scripts/Scout.cs', [
[`b.DrawRenderer(p.r, m, s, turned ? 1 : 0); }`, `if (turned) b.DrawRenderer(p.r, m, s, 2); else { b.DrawRenderer(p.r, m, s, 0); b.DrawRenderer(p.r, m, s, 1); } }`],
]);
E('Scripts/AutoTest.Scout.cs', [
[`inside = back > front; known = true;`, `inside = back > front; known = true; m.SetFloat("_First_", inside ? 2 : 1); m.SetFloat("_Then_", inside ? 1 : 2);`],
[`if (id == 0) { if ((seen & 1) == 0) Add("HOLE", room, eye + dir * 3);`, `if (id == 0) { if ((seen & 1) == 0) { if (!Roof(eye, dir)) Add("HOLE", room, eye + dir * 3); }`],
[`        static Vector3 Turn(Found f)`, `        /// <summary>Does this look go through one of the roof windows? There the sky is what you should see.</summary>
        static bool Roof(Vector3 eye, Vector3 dir)
        {
            if (dir.y < 0.02f) return false; foreach (var (name, z0, z1, x0, x1) in Map.Skylights) { var r = Map.Get(name); foreach (float up in new[] { 0f, 0.5f }) { float k = (r.y + r.h + up - eye.y) / dir.y; if (k <= 0) continue; var p = eye + dir * k; if (p.x > x0 - 0.1f && p.x < x1 + 0.1f && p.z > z0 - 0.1f && p.z < z1 + 0.1f) return true; } } return false;
        }
        static Vector3 Turn(Found f)`],
]);
let sh = 'proj/Assets/MonsterSuit/Resources/Numbers.shader', t = fs.readFileSync(sh, 'utf8');
if (!t.includes('_First_')) {
  const a = t.indexOf('        // Everything, with the side you see.'), b = t.indexOf('        // Only another piece in exactly');
  const one = (cull, off, note) => `        // ${note}\n        Pass { Cull [${cull}] ${off} HLSLPROGRAM\n            #pragma vertex Vert\n            #pragma fragment Frag\n            float4 Frag(V i, bool front : SV_IsFrontFace) : SV_Target { return float4(_Id, Far(i), _Both > 0.5 ? 2 : front ? 1 : 0, 1); }\n            ENDHLSL }\n`;
  t = t.slice(0, a) + one('_First_', 'Offset 1, 1', 'Everything, with the side you see. The backs first and a hair further away: where a cloth has a face on both sides, the front counts.') + one('_Then_', '', 'Then the fronts.') + t.slice(b);
  t = t.replace('Shader "Hidden/Monster Suit/Numbers"\n{', 'Shader "Hidden/Monster Suit/Numbers"\n{\n    Properties { _First_ ("Drawn first", Float) = 1 _Then_ ("Drawn then", Float) = 2 }');
  fs.writeFileSync(sh, t); console.log('ok shader', t.includes('_First_ ("'));
}
