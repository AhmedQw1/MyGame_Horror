import {ed} from './ed.mjs'
import fs from 'fs'
ed('Editor/Grounds.cs',[
['        /// <summary>The forest that closes the view, and what grows between the scrap.</summary>',`        /// <summary>Where nothing may grow: on the wagons, on the empty balloon, between the flags that lie on the ground, and where the crew has to find something small.</summary>
        static bool Bare(float x, float z)
        {
            foreach (var (a, b, r) in new[] { (38f, 33f, 4.1f), (45f, 15f, 4.0f), (32f, 12f, 3.7f), (47.4f, 45f, 3.6f), (33.6f, 47.4f, 4.4f), (40.6f, 43.4f, 2.0f), (47f, 7.4f, 2.7f), (44.4f, 7.9f, 1.7f), (50.4f, 31f, 1.3f), (27.4f, 12.8f, 0.9f), (32.4f, 20.6f, 2.3f), (35.6f, 22.4f, 2.3f), (33.2f, 44.6f, 1.6f), (25f, 10.2f, 1.6f), (24.8f, 1.2f, 1.6f), (-24f, 23.4f, 1.5f), (-21f, 22.6f, 1.4f), (-19.9f, 8.3f, 1.4f), (-38.6f, 8.2f, 1.6f), (-26.9f, 28.2f, 1.2f), (-27.4f, 34.2f, 1.2f), (-29.8f, 22.8f, 1.2f), (-34.4f, 21.6f, 1.2f), (-39.4f, 21.8f, 1.2f), (-28.8f, 38.2f, 1.2f), (-32.6f, 39.4f, 1.2f), (-24.6f, 31.2f, 1.2f), (-26.4f, 24.2f, 1.2f), (-36.4f, 17.4f, 1.2f) }) if ((x - a) * (x - a) + (z - b) * (z - b) < r * r) return true; return false;
        }

        /// <summary>The forest that closes the view, and what grows between the scrap.</summary>`],
['            Action<int, Vector3, float> none = (_, _, _) => { };','            var every = add; add = (k, p, size) => { if (p.z < 1 || !Bare(p.x, p.z)) every(k, p, size); }; Action<int, Vector3, float> none = (_, _, _) => { };'],
['V(x, Level(x, z, false) - 0.03f, z), W(1.6f, 2.9f)); }','V(x, Level(x, z, false) - 0.03f, z), W(0.85f, 1.65f)); }'],
['if (R(0, 1) < 0.72f) add(grass[rnd.Next(3)], p, R(1f, 1.9f));','if (R(0, 1) < 0.72f) add(grass[rnd.Next(3)], p, R(0.7f, 1.3f));'],
['if (R(0, 1) < 0.86f) add(grass[rnd.Next(3)], p, R(1.7f, 3.1f));','if (R(0, 1) < 0.86f) add(grass[rnd.Next(3)], p, R(1.1f, 2.0f));'],
])
ed('Editor/Outside.cs',[
['Add(grass[dice.Next(3)], ss, q * a, D(1f, 1.9f), 0.01f); else if','Add(grass[dice.Next(3)], ss, q * a, D(0.75f, 1.4f), 0.01f); else if'],
['size = O(0.55f, 1.15f), one','size = O(0.5f, 1.0f), one'],
])
ed('Editor/Outside.Graves.cs',[
['(-34.8f, 20.8f, 200f), (-44.0f','(-32.2f, 20.2f, 200f), (-44.0f'],['(-27.6f, 32.6f, 40f)','(-25.9f, 32.8f, 40f)'],
['z = hill.z + Mathf.Sin(a) * r * 0.95f; Eye(','z = hill.z + Mathf.Sin(a) * r * 0.95f; if (Bare(x, z)) continue; Eye('],
])
ed('Editor/Outside.Living.cs',[['Lowest("Mascot_2", turn, 0.8f)','Lowest("Mascot_2_old", turn, 0.8f)'],['Mascot(2, Vector3.zero, turn, 0.8f)','Mascot(2, Vector3.zero, turn, 0.8f, 14, true)']])
let f='s3tree/grass.py',t=fs.readFileSync(f,'utf8'); t=t.replace("high * .17, thick * 1.1, 5 + q % 2, .5, 2)","high * .10, thick * .62, 5 + q % 2, .4, 2)").replace("Vector((0, 0, q * .03 * high / .6))","Vector((0, 0, q * .035 * high / .6))").replace('c = c * (1 - dry) + np.array((.40, .33, .19)) * dry;','c = (c * (1 - dry) + np.array((.40, .33, .19)) * dry) * .46;').replace("* .35 + Vector((at.x, at.y, 0)) * .5).normalized()","* .8 + Vector((at.x, at.y, 0)) * 1.2).normalized()"); fs.writeFileSync(f,t)
