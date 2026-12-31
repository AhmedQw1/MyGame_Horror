import {ed} from './ed.mjs'
ed('Editor/Outside.cs',[
 ['Signs(); FarTrees();','Signs(); Industry(); FarTrees();'],
 ['Fence(V(1.2f, 0, -121), V(1.2f, 0, -149), true);','Fence(V(1.2f, 0, -121), V(1.2f, 0, -123.4f)); Fence(V(1.2f, 0, -128.6f), V(1.2f, 0, -149), true); RailGate(V(1.2f, 0, -123.4f), V(1.2f, 0, -128.6f), 70);'],
 ['Fence(V(-19.6f, 0, -118), V(-19.6f, 0, -148));','Fence(V(-19.6f, 0, -118), V(-19.6f, 0, -136.8f)); Fence(V(-19.6f, 0, -141.8f), V(-19.6f, 0, -148), true); RailGate(V(-19.6f, 0, -136.8f), V(-19.6f, 0, -141.8f), -105);'],
 [', (-26f, 0f, -141f, 70f, "band green") }',' }'],
 ['new[] { -41.4f, -64.7f, -82f, -93.3f, -184.1f } : new[] { -42.6f, -66f, -108.8f, -162.2f }','new[] { -41.4f, -64.7f, -82f, -93.3f, -131.1f, -132.6f, -184.1f } : new[] { -42.6f, -66f, -108.8f, -136.3f, -137.8f, -162.2f }'],
 ['Wall("wall works brick", -31f, -150, -116, 3.4f, 0);','Wall("wall works brick", -31f, -150, -116, 3.4f, -141f);'],
 ['        static void Silo(Vector3 at, float r, float h)','        /// <summary>Two leaves of wire on wheels, open since the last train. Turn: how far they stand open.</summary>\n        static void RailGate(Vector3 a, Vector3 b, float turn) { using var track_ = Track("rail gate"); foreach (var (h, way, t) in new[] { (a, b - a, turn), (b, a - b, -turn * 0.8f) }) { var u = Quaternion.Euler(0, t, 0) * way.normalized; float L = way.magnitude / 2 - 0.1f; var e = h + u * L; foreach (float y in new[] { 0.15f, 1.1f, 2.0f }) Tube("rust", new[] { h + Vector3.up * y, e + Vector3.up * y }, 0.022f, 6, 0, 0); foreach (var p in new[] { h, e }) Tube("rust", new[] { p, p + Vector3.up * 2.05f }, 0.03f, 6, 0, 0); Tube("rust", new[] { h + Vector3.up * 0.15f, e + Vector3.up * 2f }, 0.016f, 5, 0, 0); Face(Mat("Chainlink"), (h + e) / 2 + Vector3.up * 1.08f, u * L, Vector3.up * 1.85f, (h + e) / 2, 1); } }\n        static void Silo(Vector3 at, float r, float h)'],
])
