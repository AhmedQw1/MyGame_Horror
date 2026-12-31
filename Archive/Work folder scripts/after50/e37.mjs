import {ed} from './ed.mjs'
ed('Editor/Outside.cs',[
['        static void FarTrees()\n        {','        /// <summary>Behind the float graveyard somebody once cut a lane through the forest, straight to the fairground. Nothing tall grows there, so from between the floats you can see it.</summary>\n        static bool Lane2(float x, float z, float extra = 0) { var d = new Vector2(x - 36, z - 27); var to = new Vector2(0.93f, 0.37f).normalized; float along = Vector2.Dot(d, to), side = Mathf.Abs(d.x * to.y - d.y * to.x); return along > 16 && side < 3.2f + along * 0.125f + extra; }\n\n        static void FarTrees()\n        {'],
['if (far < 50) return; var r','if (far < 50 || Lane2(p.x, p.z, w * size * 0.42f)) return; var r'],
])
ed('Editor/Grounds.cs',[
['if (R(0, 1) < 0.14f || free != null && !free(a, b)) continue; bool fine','if (R(0, 1) < 0.14f || free != null && !free(a, b)) continue; if (x > 30 && Lane2(a, b, 1.4f)) { if (a < 88) add(thorns[wild.Next(2)], V(a, Level(a, b, false) - 0.05f, b), W(0.7f, 1.2f)); continue; } bool fine'],
['i < 620; i++) { float x = W(23.5f','i < 1150; i++) { float x = W(23.5f'],
['PerlinNoise(x * 0.16f + 71, z * 0.16f + 33) < 0.47f','PerlinNoise(x * 0.16f + 71, z * 0.16f + 33) < 0.44f'],
])
// the crow that sits still is drawn once more for every wing: two sides of a wing are one mesh already
