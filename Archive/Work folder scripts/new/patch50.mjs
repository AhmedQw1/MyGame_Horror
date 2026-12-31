import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
// The river gets a far bank: the fine ground goes on to x 90, and the coarse land starts behind it.
sub('Editor/Outside.cs',[
 ['float dx = Mathf.Max(0, Mathf.Abs(p.x + 9) - 77), dz','float dx = Mathf.Max(0, Mathf.Max(-86 - p.x, p.x - 88)), dz'],
]);
sub('Editor/Grounds.cs',[
 ['static float River(float x, float z) => 2.8f * (1 - S(4.5f, 8.5f, Mathf.Abs(x - 66 - 1.6f * Mathf.Sin(z * 0.09f)))) * (1 - S(58, 64, z));',
  'static float River(float x, float z) => 2.8f * (1 - S(3.9f, 8.3f, Mathf.Abs(x - Stream(z)) + 0.9f * (Mathf.PerlinNoise(x * 0.3f + 20, z * 0.24f + 5) - 0.5f))) * (1 - S(58, 64, z)) * S(-35, -25, z);\n        /// <summary>The middle of the river.</summary>\n        static float Stream(float z) => 66 + 1.6f * Mathf.Sin(z * 0.09f);'],
 ['Enumerable.Range(0, 80).Select(i => -88f + i * 2)','Enumerable.Range(0, 90).Select(i => -88f + i * 2)'],
 ['for (int part = 0; part < 4; part++)','for (int part = 0; part < 5; part++)'],
 ['bool fine = a > -86 && a < 68 && b < 82;','bool fine = a > -86 && a < 88 && b < 82;'],
 ['Wood(-86, 70, 79, 104, 4.8f, null);','Wood(-86, 88, 79, 104, 4.8f, null);'],
 ['for (float x = -88; x < 70; x += 8) foreach (var s in new[] { -0.72f, 0.72f }) Beam("rail"','for (float x = -88; x < 88; x += 8) foreach (var s in new[] { -0.72f, 0.72f }) Beam("rail"'],
 ['for (float x = -87; x < 70; x += 1.1f) Beam("board", V(x, 4.42f, 69)','for (float x = -87; x < 88; x += 1.1f) Beam("board", V(x, 4.42f, 69)'],
 ['for (int i = 0; i < 60; i++) { float z = R(-30, 60), x = 66 + (rnd.Next(2) * 2 - 1) * R(5.5f, 8); add(rocks[rnd.Next(5)], V(x, Level(x, z, false) - 0.2f, z), R(0.3f, 0.9f)); }',
  `for (int i = 0; i < 90; i++) { float z = R(-28, 60), x = Stream(z) + (rnd.Next(3) == 0 ? 1 : -1) * R(4.4f, 7.4f); add(rocks[rnd.Next(5)], V(x, Level(x, z, z < Bank) - 0.2f, z), R(0.3f, 0.95f)); }
            // Reeds and long grass along the water, thick in some places and thin in others, and a few bushes that hang over it.
            for (int i = 0; i < 520; i++) { float z = R(-26, 60); bool west = rnd.Next(4) != 0; float x = Stream(z) + (west ? -1 : 1) * R(4.6f, 7.8f); if (Mathf.Abs(z - Lane) < 3.4f || Mathf.PerlinNoise(z * 0.16f + 4, west ? 3 : 9) < 0.36f) continue; var p = V(x, Level(x, z, z < Bank) - 0.04f, z); if (R(0, 1) < 0.86f) add(grass[rnd.Next(3)], p, R(1.7f, 3.1f)); else add(R(0, 1) < 0.5f ? bush[rnd.Next(3)] : ferns[rnd.Next(2)], p, R(0.5f, 0.9f)); }`],
]);
