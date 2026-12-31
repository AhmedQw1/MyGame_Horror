import fs from 'fs'; import {ed} from './ed.mjs'
ed('Editor/Art.cs',[
 ['key.StartsWith("Fir") || key.StartsWith("Wood")','key.StartsWith("Fir") || key == "Twigs"'],[' || key == "Bush" || key == "Bramble"',' || key == "Bush"'],
 ['tint = new Color(0.42f, 0.42f, 0.42f);','tint = new Color(0.6f, 0.6f, 0.6f);'],
 ['{ "wall gate brick", T(','{ "Shroom", new Look { tint = Hex("6e4a30"), smooth = 0.3f } }, { "wall gate brick", T('],
])
ed('Editor/Outside.cs',[
 // the new kinds
 ['            var list = new List<(float s, Vector4 p, float size, byte kind)>(); var trunks = new List<Vector3>();',`            int T(string n, float far = 200) => Kind(n, new[] { 17f, 52f, far }, true, n + "_0", n + "_1", n + "_2"); int[] pine = { T("Pine0"), T("Pine1") }, dead = { T("Dead0"), T("Dead1", 120) }, bald = { T("Broad0"), T("Broad1") }; int young = T("Young0", 95), old = T("Fir4");
            int[] thorns = { G("Bramble0", 46), G("Bramble1", 40) }, saps = { G("Sapling0", 58), G("Sapling1", 52) }, sticks = { G("Stick0", 34), G("Stick1", 26), G("Stick2", 44) }, shrooms = { G("Shroom0", 13), G("Shroom1", 13) }; int roots = G("Roots0", 30); bool Big(int k) => kinds[k].until.Length == 3; var thick = new Dictionary<int, float>(); foreach (var (k, r) in new[] { (firs[0], 0.26f), (firs[1], 0.26f), (firs[2], 0.26f), (firs[3], 0.12f), (pine[0], 0.31f), (pine[1], 0.27f), (dead[0], 0.24f), (dead[1], 0.29f), (bald[0], 0.40f), (bald[1], 0.34f), (young, 0.06f), (old, 0.24f) }) thick[k] = r;
            // Which tree stands where. The forest is not one plantation: pines with bare trunks here, old trees without leaves there, and in the dark stretch before the tunnel a lot of it is dead.
            var wild = new System.Random(5050); float W(float a, float b) => Mathf.Lerp(a, b, (float)wild.NextDouble());
            int Sort(int kind, float s, float side)
            {
                float a = Mathf.Abs(side), stand = Mathf.PerlinNoise(s * 0.019f + 130, side > 0 ? 3.3f : 7.7f), roll = W(0, 1), pick = W(0, 1); if (kind == firs[3]) return roll < 0.5f ? young : kind; if (a > 34) return roll < 0.3f ? old : kind; bool dark = s > 410 && s < 612;
                if (dark && roll < 0.30f) return dead[pick < 0.65f ? 0 : 1]; if (roll > 0.95f) return dead[pick < 0.5f ? 0 : 1]; if (stand > 0.54f && roll < 0.74f) return pine[pick < 0.55f ? 0 : 1]; if (a > 9.2f && a < 26 && roll < (stand < 0.36f ? 0.46f : dark ? 0.42f : 0.12f)) return bald[pick < 0.55f ? 0 : 1]; return pick < 0.3f ? old : kind;
            }
            var list = new List<(float s, Vector4 p, float size, byte kind)>(); var trunks = new List<Vector3>();`],
 ['float size = D(0.82f, 1.22f); if (Add(firs[kind], ss, side, size, 0.12f) && Mathf.Abs(side) < 16) trunks.Add(new Vector3(p.x, kind == 3 ? 0.12f : 0.26f * size, p.z));','float size = D(0.82f, 1.22f); int what = Sort(firs[kind], ss, side); if (Add(what, ss, side, size, 0.12f) && Mathf.Abs(side) < 16) { trunks.Add(new Vector3(p.x, thick[what] * size, p.z)); if (what != young && what != firs[3] && W(0, 1) < 0.62f) Add(roots, ss, side, size * thick[what] * 3.6f, 0.05f); if (Mathf.Abs(side) < 13 && W(0, 1) < 0.3f) Add(shrooms[wild.Next(2)], ss + W(-0.7f, 0.7f), side - q * W(0.5f, 0.9f), W(0.8f, 1.5f), 0.01f); }'],
 ['foreach (var q in list) if (q.kind < 4) {','foreach (var q in list) if (Big(q.kind)) {'],
 ['if (kind < 4 && Mathf.Abs(side) < 16 && up < 0.3f)','if (Big(kind) && Mathf.Abs(side) < 16 && up < 0.3f)'],
 ['list.Skip(more).Count(q => q.kind < 4)','list.Skip(more).Count(q => Big(q.kind))'],
 ['sorted.Count(q => q.kind < 4) + " trees, " + sorted.Count(q => q.kind >= 4)','sorted.Count(q => Big(q.kind)) + " trees, " + sorted.Count(q => !Big(q.kind))'],
 ['            // Weeds along the walls of the industrial area.',`            // What lies and creeps on the floor of the forest: brambles in thickets, branches that came down, small trees that wait for light. Further in it goes on, thinner, because one sees between bare trunks.
            for (float s = Road.Before + 1; s < 712; s += 1.6f) foreach (var q in new[] { -1f, 1f })
            {
                float a = W(6.4f, 15f), ss = s + W(-0.8f, 0.8f), patch = Mathf.PerlinNoise(ss * 0.055f + 300, q * 6 + 11); var p = Road.At(ss, q * a, out _); if (!Free(p, ss, 5.6f)) continue; if (patch > 0.55f && W(0, 1) < 0.8f) { Add(thorns[wild.Next(2)], ss, q * Mathf.Max(a, 7.2f), W(0.75f, 1.35f), 0.05f); if (W(0, 1) < 0.5f) Add(thorns[wild.Next(2)], ss + W(-1, 1), q * (Mathf.Max(a, 7.2f) + W(0.8f, 1.6f)), W(0.7f, 1.2f), 0.05f); }
                if (W(0, 1) < 0.20f) Add(sticks[wild.Next(3)], s, q * W(5.4f, 17f), W(0.7f, 1.25f), 0.03f); if (W(0, 1) < 0.10f) Add(saps[wild.Next(2)], s, q * W(7.2f, 18f), W(0.6f, 1.15f), 0.06f); if (W(0, 1) < 0.05f) Add(young, s, q * W(7.4f, 16f), W(0.45f, 1f), 0.06f); if (W(0, 1) < 0.03f) Add(sticks[1], s, q * W(3.4f, 4.6f), W(0.5f, 0.8f), 0.0f);
                for (int i = 0; i < 2; i++) { float b = W(17.5f, 33f); float far = W(0, 1); Add(far < 0.42f ? ferns[wild.Next(2)] : far < 0.6f ? thorns[wild.Next(2)] : far < 0.72f ? saps[wild.Next(2)] : far < 0.82f ? sticks[2] : far < 0.9f ? young : bush[wild.Next(3)], s + W(-0.8f, 0.8f), q * b, W(0.9f, 1.5f), 0.04f); }
            }
            // Weeds along the walls of the industrial area.`],
 ['firs, grass, ferns, bush, herbs, rocks); var sorted','firs, grass, ferns, bush, herbs, rocks, pine, dead, bald, thorns, saps, sticks, shrooms, young, old); var sorted'],
 ['string[] models)\n            {','string[] models)\n            {'],
])
ed('Editor/Grounds.cs',[
 ['int[] herbs, int[] rocks)\n        {','int[] herbs, int[] rocks, int[] pine, int[] dead, int[] bald, int[] thorns, int[] saps, int[] sticks, int[] shrooms, int young, int old)\n        {'],
 ['void Fir(float x, float z, float y) => add(firs[rnd.Next(3)], V(x, y - 0.14f, z), R(0.85f, 1.3f));','var wild = new System.Random(61); float W(float a, float b) => Mathf.Lerp(a, b, (float)wild.NextDouble()); void Fir(float x, float z, float y) { int k = firs[rnd.Next(3)]; float roll = W(0, 1), stand = Mathf.PerlinNoise(x * 0.035f + 40, z * 0.035f + 12); if (z < 92 && x > -92 && x < 92) k = roll < 0.06f ? dead[wild.Next(2)] : stand > 0.55f && roll < 0.6f ? pine[wild.Next(2)] : stand < 0.36f && roll < 0.4f ? bald[wild.Next(2)] : roll > 0.8f ? old : k; add(k, V(x, y - 0.14f, z), R(0.85f, 1.3f)); }'],
 ['            for (float z = -33; z < 0; z += 0.8f) foreach (var s in new[] { -1, 1 }) {',`            // On both sides of the path: brambles that somebody cut back, broken branches that all point the same way, and mushrooms along the edge. Who looks for it finds it.
            for (float z = -32.5f; z < -1; z += 1.3f) foreach (var s in new[] { -1, 1 }) { float x = Trail(z) + s * W(1.9f, 3.4f); if (x > -26.8f) x = -26.8f - W(0, 0.4f); if (Mathf.Abs(x - Trail(z)) < 1.6f) continue; float roll = W(0, 1); var p = V(x, Level(x, z, true) - 0.05f, z); if (roll < 0.5f) add(thorns[wild.Next(2)], p, W(0.6f, 1.0f)); else if (roll < 0.62f) add(saps[wild.Next(2)], p, W(0.6f, 1f)); else if (roll < 0.74f) add(sticks[wild.Next(2)], p, W(0.6f, 0.9f)); if (W(0, 1) < 0.34f) { float m = Trail(z + 0.5f) + s * W(0.75f, 1.05f); add(shrooms[wild.Next(2)], V(m, Level(m, z + 0.5f, true) - 0.01f, z + 0.5f), W(0.8f, 1.4f)); } }
            for (int i = 0; i < 130; i++) { bool west = wild.Next(2) == 0; float x = west ? W(-46.4f, -23f) : W(27f, 53.4f), z = W(3.5f, 58.5f), edge = Mathf.Min(west ? x + 47 : 54 - x, z - 2.5f); if (Mathf.Abs(z - Lane) < 3.6f || edge > 3.2f && W(0, 1) < 0.8f || (V(x, 0, z) - hill).magnitude < 8.8f) continue; add(W(0, 1) < 0.7f ? thorns[wild.Next(2)] : saps[1], V(x, Level(x, z, false) - 0.05f, z), W(0.5f, 0.95f)); }
            for (float z = -33; z < 0; z += 0.8f) foreach (var s in new[] { -1, 1 }) {`],
])
