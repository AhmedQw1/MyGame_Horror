using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The factory is one solid block between the street and the two yards behind it. Whatever stands completely behind it can't be seen and is not drawn.
    /// The block is written down as a few boxes that lie inside of the walls. What is behind one box as seen from one point has no dents, so if all eight corners of a thing are hidden by the same box, all of it is.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Behind
    {
        /// <summary>Set by <see cref="Sight"/> in every frame: only under the sky, and not while a row of open doors lets you look through the house.</summary>
        public static bool On { get; private set; }
        static Vector3 eye; static readonly (Vector3, Vector3)[] use = new (Vector3, Vector3)[16]; static int count;

        public static void From(Vector3 from, bool on)
        {
            eye = from; count = 0; if (on) foreach (var b in Map.Blocks) if (count < use.Length && !(from.x > b.Item1.x && from.x < b.Item2.x && from.y > b.Item1.y && from.y < b.Item2.y && from.z > b.Item1.z && from.z < b.Item2.z)) use[count++] = b; On = count > 0;
        }

        /// <summary>Spare is how much bigger the thing counts to the sides, for its shadow and because not everything is asked in every frame.</summary>
        public static bool Hides(Vector3 mid, Vector3 half, float spare)
        {
            if (!On) return false; half.x += spare; half.z += spare; half.y += 0.2f;
            for (int i = 0; i < count; i++)
            {
                var (lo, hi) = use[i]; if (!Cuts(mid, lo, hi)) continue; bool all = true; for (int k = 0; k < 8 && all; k++) all = Cuts(new Vector3(mid.x + ((k & 1) == 0 ? -half.x : half.x), mid.y + ((k & 2) == 0 ? -half.y : half.y), mid.z + ((k & 4) == 0 ? -half.z : half.z)), lo, hi); if (all) return true;
            }
            return false;
        }

        /// <summary>Does the line from the eye to this point go through the box?</summary>
        static bool Cuts(Vector3 to, Vector3 lo, Vector3 hi)
        {
            float a = 0, b = 1; return Slab(eye.x, to.x, lo.x, hi.x, ref a, ref b) && Slab(eye.z, to.z, lo.z, hi.z, ref a, ref b) && Slab(eye.y, to.y, lo.y, hi.y, ref a, ref b);
        }
        static bool Slab(float from, float to, float lo, float hi, ref float a, ref float b)
        {
            float d = to - from; if (d > -1e-6f && d < 1e-6f) return from >= lo && from <= hi; float s = (lo - from) / d, t = (hi - from) / d; if (s > t) (s, t) = (t, s); if (s > a) a = s; if (t < b) b = t; return a <= b;
        }
    }
}
