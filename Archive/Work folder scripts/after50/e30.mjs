import {ed} from './ed.mjs'
ed('Editor/Outside.Yard.cs',[
['new Vector3(-9, 2, -29);','new Vector3(-9, 2, -29); const float wallWest = -23.85f, wallEast = 5.85f, wallSouth = -35.85f;'],
['var c = V(x, 1.72f + O(-0.02f, 0.02f), -35.98f);','var c = V(x, 1.72f + O(-0.02f, 0.02f), wallSouth + 0.005f);'],
['var c = V(-23.99f, 1.55f, -24.4f);','var c = V(wallWest + 0.005f, 1.55f, -24.4f);'],
['Vines(V(-23.99f, 0, -30.2f), V(1, 0, 0)','Vines(V(wallWest + 0.01f, 0, -30.2f), V(1, 0, 0)'],
['V(-24, 2.6f, -33.2f)','V(wallWest, 2.6f, -33.2f)'],['V(-24, 0.6f, -26.4f)','V(wallWest, 0.6f, -26.4f)'],['V(6, 2.8f, -25.2f)','V(wallEast, 2.8f, -25.2f)'],['V(6, 0.7f, -32.4f)','V(wallEast, 0.7f, -32.4f)'],['V(-14.6f, 2.9f, -36)','V(-14.6f, 2.9f, wallSouth)'],['V(1.4f, 1.0f, -36)','V(1.4f, 1.0f, wallSouth)'],
['V(-24, 2.9f, -27.4f)','V(wallWest, 2.9f, -27.4f)'],['V(-24, 2.9f, -22.6f)','V(wallWest, 2.9f, -22.6f)'],['V(6, 3f, -23.2f)','V(wallEast, 3f, -23.2f)'],['V(6, 2.9f, -29f)','V(wallEast, 2.9f, -29f)'],['V(-19.6f, 2.9f, -36)','V(-19.6f, 2.9f, wallSouth)'],['V(3f, 2.9f, -36)','V(3f, 2.9f, wallSouth)'],
['V(5.99f, 0, -33.6f)','V(wallEast - 0.01f, 0, -33.6f)'],['V(4.4f, 0, -35.98f)','V(4.4f, 0, wallSouth + 0.01f)'],['V(5.99f, 0, -26.8f)','V(wallEast - 0.01f, 0, -26.8f)'],
['V(-23.9f, 0, -35.6f), V(-23.9f, 0, -21.6f)','V(-23.72f, 0, -35.6f), V(-23.72f, 0, -21.6f)'],['V(5.9f, 0, -35.6f), V(5.9f, 0, -21.6f)','V(5.72f, 0, -35.6f), V(5.72f, 0, -21.6f)'],['V(-23.6f, 0, -35.9f), V(-13.8f, 0, -35.9f)','V(-23.6f, 0, -35.72f), V(-13.8f, 0, -35.72f)'],['V(-1f, 0, -35.9f), V(5.8f, 0, -35.9f)','V(-1f, 0, -35.72f), V(5.7f, 0, -35.72f)'],
['Vector3.down, 3.7f, 1.85f, 0, 0.9f)','Vector3.down, 3.7f, 1.85f, 0, 0.6f)'],
['            // Cracks in the yard,','            // What the first shift read every morning.\n            Ghost("Ghost_Smile", V(wallWest + 0.01f, 2.75f, -29.4f), west, 7.6f, 1.9f, 0.8f);\n            // Cracks in the yard,'],
])
// the bag of the cart: a box of cloth with round corners instead of a sheet that one could see into
let f='st2/Assets/MonsterSuit/Editor/Outside.Yard.cs'; const fs=await import('fs'); let t=fs.readFileSync(f,'utf8'); const a=t.indexOf('            const int n = 28; var net'), b=t.indexOf('            for (int k = 0; k < 7; k++) { var p = P(R(-0.2f'); if(a<0||b<0) throw 'cart'
t=t.slice(0,a)+`            Ball(cloth, P(0, 0.55f, 0), V(w * 1.97f, 0.76f, l * 1.98f), 26, 14, u => u.y > 0.9f, q, false, 1, u => Mathf.Pow(Mathf.Pow(Mathf.Abs(u.x), 5) + Mathf.Pow(Mathf.Abs(u.y), 5) + Mathf.Pow(Mathf.Abs(u.z), 5), -0.2f) * (0.97f + 0.02f * Mathf.Sin(u.x * 9 + seed) * Mathf.Cos(u.z * 11) - 0.05f * Mathf.Max(0, -u.y)));\n`+t.slice(b); fs.writeFileSync(f,t)
ed('Editor/Grounds.cs',[
['        public static void Mascot(int kind, Vector3 at, Quaternion q, float s, int fine = 14)','        static string HeadName(int kind, int fine, bool old) => "Mascot_" + ((kind % 8 + 8) % 8) + (old ? fine >= 14 ? "_old" : "_oldmid" : fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far");\n        public static void Mascot(int kind, Vector3 at, Quaternion q, float s, int fine = 14, bool old = false)'],
['kind = ((kind % 8) + 8) % 8; Put("Mascot_" + kind + (fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far"), at,','Put(HeadName(kind, fine, old), at,'],
['float s, int fine = 14, Vector3? up = null)','float s, int fine = 14, Vector3? up = null, bool old = false)'],
['Lowest("Mascot_" + ((kind % 8 + 8) % 8) + (fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far"), q, s, n) + 0.006f), q, s, fine);','Lowest(HeadName(kind, fine, old), q, s, n) + 0.006f), q, s, fine, old);'],
['Quaternion.Euler(0, R(-20, 20), R(-10, 10)), 0.74f, 12); }','Quaternion.Euler(0, R(-20, 20), R(-10, 10)), 0.74f, 12, null, (k + seed) % 3 > 0); }'],
['Quaternion.Euler(0, 0, R(-24, 24)), s, 16);','Quaternion.Euler(0, 0, R(-24, 24)), s, 16, null, kd != 6 && kd != 1);'],
['s, p.y < 2.4f ? 14 : 9); }','s, p.y < 2.4f ? 14 : 9, i * 7 % 10 < 7); }'],
['Quaternion.Euler(R(-30, 30), R(-50, 50), R(-70, 70)), s, 9); }','Quaternion.Euler(R(-30, 30), R(-50, 50), R(-70, 70)), s, 9, k % 4 > 0); }\n                Overgrown(At, Up);'],
['            // Racks, containers and rubbish along the fence.\n','            Scrap();\n            // Racks, containers and rubbish along the fence.\n'],
['            // Bunting between poles.\n','            Parade();\n            // Bunting between poles.\n'],
// the wagons: planks, hubs, a skirt that is torn, sockets without a bulb
['Beam("floor wood", P(0, 0.8f, 0), V(w, 0.12f, L), q);','Beam("wood old", P(0, 0.775f, 0), V(w - 0.02f, 0.06f, L - 0.02f), q); var aged = new System.Random((int)Mathf.Abs(at.x * 7 + at.z)); float G(float a, float b) => Mathf.Lerp(a, b, (float)aged.NextDouble()); { int boards = Mathf.RoundToInt(L / 0.21f); for (int i = 0; i < boards; i++) Beam(i % 4 == 1 ? "board" : "floor wood", P(G(-0.03f, 0.03f), 0.832f + G(-0.004f, 0.004f), -L / 2 + (i + 0.5f) * L / boards), V(w + G(-0.1f, 0.05f), 0.056f, L / boards - 0.012f), q * Quaternion.Euler(0, G(-0.7f, 0.7f), 0), 0); }'],
['0.1f, 0.3f, 0.1f, 0), 18); }','0.1f, 0.3f, 0.1f, 0), 18); foreach (var z in new[] { -L * 0.33f, L * 0.33f }) Lathe("rust", P(x + Mathf.Sign(x) * 0.09f, 0.34f, z), q * V(Mathf.Sign(x), 0, 0), Line(0, 0.2f, -0.02f, 0.17f, -0.02f, 0.08f, 0.03f, 0.06f, 0.04f, 0), 14, 0); }'],
['P(x * (w / 2 + 0.03f), 0, -L / 2 + (i + 1) * L / 4), at.y + 0.12f, at.y + 0.82f','P(x * (w / 2 + 0.03f), 0, -L / 2 + (i + 1) * L / 4), at.y + (G(0, 1) < 0.35f ? G(0.3f, 0.5f) : G(0.08f, 0.16f)), at.y + 0.82f'],
['Line(0, 0.03f, 0.03f, 0.03f), 7, 0); Ball(lamp++','Line(0, 0.03f, 0.03f, 0.03f), 7, 0); if (lamp % 8 != 0 && lamp * 5 % 7 < 3) { lamp++; return; } Ball(lamp++'],
['Block("Wagon", at + V(0, 0.43f, 0), V(w, 0.86f, L), q); return q;','Block("Wagon", at + V(0, 0.43f, 0), V(w, 0.86f, L), q); Decay(at, q, w, L); return q;'],
])
