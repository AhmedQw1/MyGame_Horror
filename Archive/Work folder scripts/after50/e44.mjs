import {ed} from './ed.mjs'
ed('Editor/Art.cs',[['            if (key.StartsWith("Road_")) tint','            if (key == "shrub_03") tint = new Color(0.58f, 0.60f, 0.56f); if (key.StartsWith("Barrel_0")) tint = new Color(0.60f, 0.56f, 0.52f); /* old paint, not toys */\n            if (key.StartsWith("Road_")) tint']])
ed('Editor/Grounds.cs',[
['                Overgrown(At, Up);','                for (int k = 0; k < 22; k++) { float a = (k + 0.5f) * Mathf.PI * 2 / 22 + 0.06f * Mathf.Sin(k * 5), s = 1.22f + 0.2f * Mathf.Sin(k * 3.1f), r = 0.955f + 0.02f * Mathf.Sin(k * 9); var p = At(a, r); p += V(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.12f; p.y = s * 0.5f + 0.55f * (0.5f + 0.5f * Mathf.Sin(k * 2.7f)); Mascot(k * 5 + 4, p, Quaternion.LookRotation(V(Mathf.Cos(a), 0.2f, Mathf.Sin(a))) * Quaternion.Euler(20 * Mathf.Sin(k * 4), 28 * Mathf.Sin(k * 6), 50 * Mathf.Sin(k * 2.2f)), s, 14, true); }\n                Overgrown(At, Up);'],
['Styles.Strip, 38, 17, 72, 0.15f, "lamp cold")','Styles.Strip, 27, 17, 72, 0.15f, "lamp cold")'],
['V(x, Level(x, z, false) - 0.03f, z), W(0.85f, 1.65f)); }','V(x, Level(x, z, false) - 0.03f, z), W(1.15f, 2.15f)); }'],
])
