using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The few things outside that are alive or seem to be, and the sound of every place. All of it is rare: crows that fly off, moths around three lamps, a sign that swings, and one head that looks another way than before.</summary>
    public static partial class Outside
    {
        static void Living(Transform on)
        {
            // Crows: on the road in the deep forest, and between the heads.
            Flock(on, "Crows on the road", new[] { Road.At(203.5f, 1.2f, out _), Road.At(204.6f, 2.6f, out _), Road.At(205.8f, 0.4f, out _), Road.At(206.6f, 3.5f, out _), Road.At(204.0f, 4.4f, out _) }, 27f, Road.At(203, out var way) == default ? Vector3.up : way * V(0.75f, 0.55f, 0.75f));
            Flock(on, "Crows between the heads", new[] { (-42.6f, 13.6f), (-41.7f, 14.9f), (-43.4f, 15.2f) }.Select(p => V(p.Item1, On(p.Item1, p.Item2), p.Item2)).ToArray(), 9f, V(-0.8f, 0.62f, -0.35f));
            // Moths, only where a lamp is on.
            foreach (var (at, n, wide) in new[] { (GasAt(8.2f, 3.6f, 0, out _), 7, 0.62f), (G(-tower, 3.28f, towerFront - 0.62f), 6, 0.42f), (V(-24.95f, 3.05f, -30.2f), 5, 0.4f) })
            {
                var t = Body("Moths", on); t.position = at; t.gameObject.AddComponent<MeshFilter>(); var r = t.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = Mat("bone"); r.shadowCastingMode = ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.renderingLayerMask = Map.Outdoors; var m = t.gameObject.AddComponent<Moths>(); m.count = n; m.wide = wide;
            }
            // Under the prices hangs what the last one of them wrote. The wind plays with it, and you hear it before you see it.
            GasAt(0, 0, 0, out var q); Vector3 P(float x, float y, float z) => GasAt(x, y + 0.08f, z, out _); { var t = Body("Hanging sign", on); t.SetPositionAndRotation(P(6.1f, 2.05f, 10.6f), q); var s = t.gameObject.AddComponent<Swinger>(); s.axis = Vector3.right; s.swing = 17f; s.every = 2.1f; s.windy = true; Loose("Back in five", t, () => { Beam("sign back", V(0, -0.43f, 0), V(0.68f, 0.44f, 0.02f), Quaternion.Euler(0, 0, 2.4f), 1); Face(Mat("Gas_Hang"), V(0, -0.43f, -0.0112f), Quaternion.Euler(0, 0, 2.4f) * V(0.66f, 0, 0), Quaternion.Euler(0, 0, 2.4f) * V(0, 0.42f, 0), V(0, -0.4f, -4), 0, true); foreach (int e in new[] { -1, 1 }) Tube("rust", new[] { V(e * 0.27f, 0, 0), V(e * 0.275f, -0.22f + e * 0.012f, 0) }, 0.006f, 5, 0, 0); }); }
            // The head beside the lamp of the scrapyard.
            { const float x = -27.9f, z = 17.9f; var turn = Quaternion.Euler(-3, 104, 4); var t = Body("Head that turns", on); var at = V(x, On(x, z) - Lowest("Mascot_2_old", turn, 0.8f) - 0.012f, z); t.position = at; Loose("Turned head", t, () => Mascot(2, Vector3.zero, turn, 0.8f, 14, true)); t.gameObject.AddComponent<Turned>(); }

            // ---------- sounds ----------
            var places = Body("Places", null).gameObject.AddComponent<Places>(); places.tunnel = T(0, 0, 2f); { float best = 99f; for (float t = 0; t < 4.99f; t += 0.01f) { var p = Siding(t, out _); if (Mathf.Abs(p.x + 9f) < best) { best = Mathf.Abs(p.x + 9f); places.rails = p.z; } } } var spots = new List<Places.Spot>(); void Once(string sound, Vector3 at, float every, float volume, float range, bool gust = false) => spots.Add(new Places.Spot { sound = sound, at = at, every = every, volume = volume, range = range, gust = gust });
            Once("sign_creak", P(6.1f, 2f, 10.6f), 8f, 0.62f, 24f, true); foreach (var (ds, side, every) in new[] { (-3.4f, 1.6f, 4.6f), (1.2f, -1.9f, 5.8f), (4.2f, 1.1f, 7.4f) }) Once("tunnel_drip", T(ds, side, 0.4f), every, 0.8f, 34f);
            Once("iron_loose", V(3.4f, 6.4f, -114f), 24f, 0.75f, 46f, true); Once("iron_loose", V(-23.4f, 7f, -172f), 31f, 0.7f, 46f, true); Once("iron_loose", V(-3f, 10f, -20f), 34f, 0.55f, 40f, true); Once("iron_loose", V(-23f, 5.6f, 12f), 38f, 0.5f, 36f, true);
            Once("cloth_flap", V(38f, 2.4f, 33f), 13f, 0.7f, 32f, true); Once("cloth_flap", V(47.4f, 1.8f, 45f), 17f, 0.7f, 28f, true); Once("cloth_flap", V(45f, 1.6f, 15f), 15f, 0.65f, 28f, true); Once("cloth_flap", V(2.7f, 6f, -62f), 15f, 0.5f, 18f, true); Once("chain_wind", crane + CraneTurn * V(-0.62f, 6f, -1.9f), 26f, 0.4f, 18f, true); places.spots = spots.ToArray();
            places.hums = new[] { (GasAt(8.2f, 3.9f, 0, out _), 0.5f, 9f), (G(-0.6f, 4.9f, -2f), 0.35f, 8f), (T(1.5f, 0.6f, 4.8f), 0.4f, 9f), (V(-24.9f, 3.2f, -30.2f), 0.4f, 7f), (mural + V(-1.3f, 2f, 5.6f), 0.35f, 9f) }.Select(h => new Places.Hum { sound = "lamp_buzz", at = h.Item1, volume = h.Item2, range = h.Item3 }).ToArray();
        }

        /// <summary>Crows that sit on the ground. Every bird is a body with two wings that it folds.</summary>
        static void Flock(Transform on, string name, Vector3[] at, float near, Vector3 away)
        {
            var t = Body(name, on); var mid = Vector3.zero; foreach (var p in at) mid += p / at.Length; t.position = mid; var c = t.gameObject.AddComponent<Crows>(); c.near = near; c.away = away; c.birds = new Transform[at.Length]; c.left = new Transform[at.Length]; c.right = new Transform[at.Length]; var rnd = new System.Random(name.Length * 7 + 3); Transform bird = null, wingL = null, wingR = null;
            for (int i = 0; i < at.Length; i++)
            {
                Transform b; if (i == 0)
                {
                    b = Body("Crow", t); Loose("Crow", b, () =>
                    {
                        var lean = Quaternion.Euler(-24, 0, 0); Ball("coal", V(0, 0.155f, 0), V(0.125f, 0.13f, 0.27f), 12, 9, null, lean); Ball("coal", V(0, 0.245f, 0.125f), V(0.088f, 0.088f, 0.105f), 10, 8); Lathe("black", V(0, 0.243f, 0.165f), V(0, -0.12f, 1), Line(0, 0.021f, 0.035f, 0.016f, 0.066f, 0.002f), 7, 0); Beam("coal", V(0, 0.105f, -0.175f), V(0.062f, 0.012f, 0.15f), Quaternion.Euler(-14, 0, 0), 0);
                        foreach (int e in new[] { -1, 1 }) { Tube("black", new[] { V(e * 0.03f, 0.105f, 0.012f), V(e * 0.034f, 0.005f, 0.02f), V(e * 0.036f, 0.004f, 0.055f) }, 0.0055f, 4, 0, 0); Ball("bone", V(e * 0.037f, 0.256f, 0.152f), V(0.011f, 0.011f, 0.011f), 5, 4, null, null, false, 0); }
                    });
                    Transform Wing(int e) { var w = Body(e < 0 ? "Left wing" : "Right wing", b); w.localPosition = V(e * 0.045f, 0.195f, 0.03f); Loose("Crow wing", w, () => { var n = new Vector3[5, 4]; for (int k = 0; k < 5; k++) for (int j = 0; j < 4; j++) { float u = k / 4f, back = Mathf.Lerp(0.17f, 0.10f, u) + (k == 4 ? 0.05f : 0); n[k, j] = V(e * u * 0.33f, 0.012f * Mathf.Sin(u * 3), Mathf.Lerp(0.055f - 0.05f * u * u, -back - j % 2 * 0.012f * u, j / 3f)); } Net("coal", n, V(0, 9, 0), V(0, 9, 0), 0); Net("coal", n, V(0, -9, 0), V(0, -9, 0), 0); }); return w; }
                    wingL = Wing(-1); wingR = Wing(1); bird = b;
                }
                else { b = UnityEngine.Object.Instantiate(bird.gameObject, t).transform; b.name = "Crow"; }
                b.SetPositionAndRotation(at[i], Quaternion.Euler(0, (float)rnd.NextDouble() * 360f, 0)); b.localScale = Vector3.one * (0.94f + 0.14f * (float)rnd.NextDouble()); c.birds[i] = b; c.left[i] = b.Find("Left wing"); c.right[i] = b.Find("Right wing"); c.left[i].localRotation = Quaternion.Euler(0, 0, 66f); c.right[i].localRotation = Quaternion.Euler(0, 0, -66f);
            }
        }
    }
}
