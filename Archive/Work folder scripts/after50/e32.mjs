import {ed} from './ed.mjs'
import fs from 'fs'
ed('Editor/Outside.cs',[['            for (float s = 706; s < 896; s += 0.9f) foreach (var q in new[] { -1f, 1f }) { if',`            // Nobody has cut the edge of this road for years: low grass in patches from the gravel to the ditch, thick where the ground is wet, open in between.
            {
                var own = new System.Random(3131); float O(float a, float b) => Mathf.Lerp(a, b, (float)own.NextDouble());
                for (float s = Road.Before + 2; s < 700; s += 0.62f) foreach (var q in new[] { -1f, 1f })
                {
                    float patch = Mathf.PerlinNoise(s * 0.075f + 900, q * 5 + 21), a = 3.95f + Mathf.Pow(O(0, 1), 0.8f) * 3.6f, ss = s + O(-0.4f, 0.4f), roll = O(0, 1), size = O(0.55f, 1.15f), one = O(0, 1); if (patch < 0.40f || roll > (patch - 0.40f) * 4.5f + 0.25f) continue; var p = Road.At(ss, q * a, out _); if (!Free(p, ss, 3.8f)) continue;
                    if (one < 0.80f) Add(grass[own.Next(3)], ss, q * a, size * Mathf.Lerp(0.75f, 1.45f, (a - 3.95f) / 3.6f), 0.02f); else if (one < 0.93f) Add(herbs[own.Next(2)], ss, q * a, size, 0.02f); else if (a > 5.2f) Add(ferns[own.Next(2)], ss, q * a, size, 0.02f);
                }
            }
            for (float s = 706; s < 896; s += 0.9f) foreach (var q in new[] { -1f, 1f }) { if`]])
let f='after50/ground.mjs',t=fs.readFileSync(f,'utf8'); const a='smoothstep(0.3, 0.75, water)) * (1 - 0.6 * damp'; if(t.split(a).length!==2) throw 'g'; t=t.replace(a,'0.32 * smoothstep(0.3, 0.75, water)) * (1 - 0.6 * damp'); fs.writeFileSync(f,t)
