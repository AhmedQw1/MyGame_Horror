import {ed} from './ed.mjs'
ed('Editor/Outside.Industry.cs',[
 ['Put("old_tyre", V(x - deep - 0.13f, 0.62f, z), Quaternion.Euler(O(-9, 9), 0, 90), Vector3.one * 0.95f, true, At.Middle)','Tyre(V(x - deep - 0.17f, 0.62f + O(-0.05f, 0.05f), z), V(1, O(-0.08f, 0.08f), O(-0.08f, 0.08f)), 0.33f, 0.2f)'],
 ['Put("old_tyre", P(s * 0.92f, 0.46f, z), q * Quaternion.Euler(0, 0, 90), Vector3.one * 1.22f, true, At.Middle);','Tyre(P(s * 0.92f, 0.44f, z), q * Vector3.right, 0.44f, 0.24f, true);'],
 ['q * Quaternion.Euler(tilt, 20, 0), Vector3.one * 0.62f, true, At.Middle)','q * Quaternion.Euler(tilt, 20, 0), Vector3.one * 0.62f)'],
 ['        /// <summary>A wooden wheel for cable.</summary>','        static void Tyre(Vector3 c, Vector3 axis, float r, float w, bool rim = false) { axis = axis.normalized; Lathe("rubber", c - axis * w / 2, axis, Line(w * 0.5f, r * 0.56f, 0, r * 0.62f, 0, r * 0.9f, w * 0.16f, r * 0.985f, w * 0.84f, r * 0.985f, w, r * 0.9f, w, r * 0.62f, w * 0.5f, r * 0.56f), 20); if (rim) foreach (var s in new[] { -1, 1 }) Lathe("rust", c, axis * s, Line(w * 0.2f, 0, w * 0.2f, r * 0.2f, w * 0.05f, r * 0.24f, w * 0.05f, r * 0.5f, w * 0.42f, r * 0.62f), 14, 0); }\n        /// <summary>A wooden wheel for cable.</summary>'],
])
