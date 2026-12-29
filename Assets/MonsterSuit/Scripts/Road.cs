using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The road to the factory in numbers: where it runs, how it climbs and what the ground beside it does. It starts in the forest at 0 and ends
    /// at the gate of the yard. The builder and the game both read it, so the van always drives on what you see.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class Road
    {
        /// <summary>The clown tunnel through the old railway bank: where it is, half its length, half the width of its wall, and how far the foot of the bank reaches.</summary>
        public const float Tunnel = 674f, TunnelDeep = 6f, TunnelWall = 7.6f, BankFoot = 11.8f;
        public const float Before = -300f, Length = 900f, District = 690f, Half = 3.3f, Lane = 1.55f; public static readonly Vector3 Gate = new Vector3(-9f, 0, -36f);
        static Vector3[] at; static float[] yaw; const float Step = 1f;

        static float Smooth(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        /// <summary>1 in the forest, 0 on the straight and level last part.</summary>
        static float Wild(float s) => 1f - Smooth(560f, 715f, s);
        static float Heading(float s) => Wild(s) * (0.52f * Mathf.Sin(s * 0.0209f + 0.7f) + 0.12f * Mathf.Sin(s * 0.0537f + 2f));
        public static float Rise(float s) => (1f - Smooth(600f, 770f, s)) * (2.1f * Mathf.Sin(s * 0.0299f + 1.2f) + 0.55f * Mathf.Sin(s * 0.0757f));

        static void Make()
        {
            int n = Mathf.RoundToInt((Length - Before) / Step) + 1; at = new Vector3[n]; yaw = new float[n]; var p = Gate; for (int i = n - 1; i >= 0; i--) { float s = Before + i * Step; yaw[i] = Heading(s); at[i] = new Vector3(p.x, Rise(s), p.z); float mid = Heading(s - Step / 2); p -= new Vector3(Mathf.Sin(mid), 0, Mathf.Cos(mid)) * Step; }
        }

        /// <summary>The middle of the road after this many meters. Behind the gate it goes on straight into the yard.</summary>
        public static Vector3 At(float s, out Quaternion turn)
        {
            if (at == null) Make(); if (s >= Length) { turn = Quaternion.identity; return Gate + Vector3.forward * (s - Length); }
            float f = Mathf.Clamp((s - Before) / Step, 0, at.Length - 1.001f); int i = (int)f; f -= i; turn = Quaternion.Euler(0, Mathf.Lerp(yaw[i], yaw[i + 1], f) * Mathf.Rad2Deg, 0); return Vector3.Lerp(at[i], at[i + 1], f);
        }
        /// <summary>A spot beside the middle: right is positive.</summary>
        public static Vector3 At(float s, float side, out Quaternion turn) { var p = At(s, out turn) + turn * Vector3.right * side; p.y += Ground(s, side); return p; }

        /// <summary>How far along the road a point is. The guess makes the search short.</summary>
        public static float Near(Vector3 p, float guess = float.NaN)
        {
            if (at == null) Make(); if (p.z > Gate.z - 0.5f) return Length + p.z - Gate.z; int a = 0, b = at.Length - 1; if (!float.IsNaN(guess)) { int g = (int)((guess - Before) / Step); a = Mathf.Clamp(g - 30, 0, b); b = Mathf.Clamp(g + 30, 0, b); }
            int best = a; float d = float.MaxValue; for (int i = a; i <= b; i++) { float x = at[i].x - p.x, z = at[i].z - p.z, q = x * x + z * z; if (q < d) { d = q; best = i; } }
            float s = Before + best * Step; var c = At(s, out var t); return s + Vector3.Dot(p - c, t * Vector3.forward);
        }
        /// <summary>How much of a roof is over a point outside: 1 in the tunnel, under the canopy of Merry Gas and in the shelter of the bus, 0 under the open sky.</summary>
        public static float Shelter(Vector3 p)
        {
            float bus = Mathf.Max(Mathf.Abs(p.x + 16.75f) - 0.95f, Mathf.Abs(p.z + 46.2f) - 2.3f); if (p.y < 2.6f && bus < 0) return Mathf.Clamp01(-bus * 3f); if (p.z > -60f) return 0f; float s = Near(p), side = Side(p, s), deep = TunnelDeep - Mathf.Abs(s - Tunnel); if (deep > -1f && Mathf.Abs(side) < 5.5f) return Mathf.Clamp01((deep + 0.3f) * 0.6f);
            float roof = Mathf.Min(2.6f - Mathf.Abs(side - 9.4f), 4.8f - Mathf.Abs(s - 246f)); return roof > 0 && p.y - At(s, out _).y < 3.8f ? Mathf.Clamp01(roof * 1.6f) : 0f;
        }

        /// <summary>How far beside the middle a point is.</summary>
        public static float Side(Vector3 p, float s) { var c = At(s, out var t); return Vector3.Dot(p - c, t * Vector3.right); }

        /// <summary>The ground beside the road, compared to the height of the road: a slight crown, a ditch, then a bank up to the trees.</summary>
        public static float Ground(float s, float side)
        {
            float a = Mathf.Abs(side), flat = Mathf.Max(Smooth(District - 40f, District + 15f, s), side > 0 ? Smooth(219f, 231f, s) * (1f - Smooth(262f, 274f, s)) : 0f), crown = 0.05f * (1f - Mathf.Min(1f, a * a / 11f)); if (a < 3.6f) return crown;
            float dip = -0.5f * Mathf.Exp(-(a - 6.1f) * (a - 6.1f) / 1.7f), seed = side > 0 ? 31.7f : 7.3f, bank = Smooth(7f, 15f, a) * (0.25f + 1.9f * Mathf.PerlinNoise(s * 0.021f, seed)) + Smooth(9f, 30f, a) * 1.6f * (Mathf.PerlinNoise(s * 0.055f, seed + a * 0.06f) - 0.35f), small = 0.16f * (Mathf.PerlinNoise(s * 0.41f, seed + a * 0.37f) - 0.5f) * Smooth(4.4f, 7f, a);
            return (dip + bank + small) * (1f - flat) + crown * (1 - Smooth(3.6f, 4.6f, a)) + flat * 0.02f * (Mathf.PerlinNoise(s * 0.3f, a * 0.3f) - 0.5f);
        }
    }
}
