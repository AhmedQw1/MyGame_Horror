import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
// The ground: squares, puddles
sub('proj/Assets/MonsterSuit/Shaders/Road.shader',[
 ['float Hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }',
  '// Whole numbers only. With fractions the four corners of a square were rounded differently from those of its neighbour, and the ground showed tiles.\n            float Hash(float2 p) { uint2 q = asuint(int2(p)) * uint2(1597334677u, 3812015801u); uint n = (q.x ^ q.y) * 1597334677u; n ^= n >> 15; n *= 2246822519u; return (n >> 8) * (1.0 / 16777216.0); }'],
 ['c *= 1 - 0.42 * damp; smooth_ = lerp(lerp(smooth_, 0.45, damp), 0.95, pool);','c *= 1 - 0.42 * damp; smooth_ = lerp(lerp(smooth_, 0.34, damp), 0.93, pool);'],
 ['lerp(lerp(lerp(nSoil, nStone, loose), half3(0, 0, 1), pool * 0.96), nTar, road * (1 - drift * 0.7))','lerp(lerp(lerp(nSoil, nStone, loose), half3(0, 0, 1), max(pool * 0.97, damp * 0.6)), nTar, road * (1 - drift * 0.7))'],
]);
// The moon in the picture stands where the light comes from.
sub('proj/Assets/MonsterSuit/Shaders/Sky.shader',[
 ['float3 moon = normalize(float3(0.334, 0.454, 0.826));','float3 moon = normalize(float3(0.498, 0.454, 0.739));'],
]);
sub('st2/Assets/MonsterSuit/Scripts/Map.cs',[
 ['        public const uint Outdoors = 1u | 1u << 14;','        public const uint Outdoors = 1u | Moonlit;\n        /// <summary>What stands under the open sky. The moon lights only this, so it never reaches into a room. One bit, because the engine rounds the mask of its main light.</summary>\n        public const uint Moonlit = 1u << 14;'],
]);
sub('st2/Assets/MonsterSuit/Scripts/OpenAir.cs',[
 ['/// <summary>The moon shines a little steeper than it stands in the picture. Otherwise the forest would keep all of its light. Only tests change these.</summary>\n        public static float moonlight = 1.15f, more = 1f; public static Quaternion moonTurn = Quaternion.Euler(41, 202, 0);',
  '/// <summary>The one moon, for inside and outside. It shines a little steeper than it stands in the picture. Otherwise the forest would keep all of its light. Only tests change these.</summary>\n        public static float moonlight = 1.6f, more = 1f; public static Quaternion moonTurn = Quaternion.Euler(38, 214, 0);'],
 ['sun.GetUniversalAdditionalLightData().renderingLayers = Map.Outdoors; moon = sun.intensity;','moon = sun.intensity;'],
 ['using UnityEngine.Rendering.Universal;\n',''],
]);
sub('st2/Assets/MonsterSuit/Editor/Factory.cs',[
 ['l.transform.rotation = Quaternion.Euler(56, 24, 0); l.type = LightType.Directional; l.color = Styles.Moon; l.intensity = 1.35f;','l.transform.rotation = OpenAir.moonTurn; l.type = LightType.Directional; l.color = Styles.Moon; l.intensity = OpenAir.moonlight;'],
 ['// Only these two layers. The engine hands the mask of its main light over as a fraction with 24 bits: "every layer" became a number that fits none, and the moon lit nothing but the mist.','// Only this layer. The engine hands the mask of its main light over as a fraction with 24 bits: "every layer" became a number that fits none, and the moon lit nothing but the mist.'],
 ['d.renderingLayers = Map.Outdoors; d.usePipelineSettings = false;','d.renderingLayers = Map.Moonlit; d.usePipelineSettings = false;'],
]);
sub('st2/Assets/MonsterSuit/Editor/Styles.cs',[['s.night.Override(0.06f);','s.night.Override(0.04f);']]);
// Things that move: under a roof the moon does not see them.
sub('st2/Assets/MonsterSuit/Scripts/Sight.cs',[
 ['if (look) t.where = Where(t.r); bool hide','if (look) { t.where = Where(t.r); uint m = t.r.renderingLayerMask; if (m == 1u || m == Map.Outdoors) { uint want = (t.where & 1) != 0 ? Map.Outdoors : 1u; if (m != want) t.r.renderingLayerMask = want; } } bool hide'],
]);
