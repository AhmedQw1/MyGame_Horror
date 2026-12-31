import {ed} from './ed.mjs'
ed('Editor/Outside.cs',[
['        static void Ground()\n',`        /// <summary>How high the ground is where one sees it. It is drawn in triangles, and in a bend of the ditch they lie some centimeters off the real curve: enough for a small plant to float.</summary>
        static float Drawn(float s, float a)
        {
            const float step = 2.5f; if (s <= Road.Before || s >= Road.Length - 0.01f || Mathf.Abs(a) >= across[across.Length - 1]) return Road.At(s, a, out _).y; float H(float ss, float aa) => Road.At(ss, aa, out _).y;
            float s0 = Road.Before + Mathf.Floor((s - Road.Before) / step) * step, u = (s - s0) / step; int k = 0; float b = Mathf.Abs(a); while (k < across.Length - 2 && across[k + 1] < b) k++; float a0 = across[k], a1 = across[k + 1]; if (a < 0) (a0, a1) = (-a1, -a0); float v = Mathf.Clamp01((a - a0) / (a1 - a0));
            return u + v <= 1 ? H(s0, a0) * (1 - u - v) + H(s0 + step, a0) * u + H(s0, a1) * v : H(s0 + step, a1) * (u + v - 1) + H(s0, a1) * (1 - u) + H(s0 + step, a0) * (1 - v);
        }
        static void Ground()
`],
['{ var p = Road.At(s, side, out _); float turn = D(0, 360); if (Clear(','{ var p = Road.At(s, side, out _); p.y = Drawn(s, side); float turn = D(0, 360); if (Clear('],
])
