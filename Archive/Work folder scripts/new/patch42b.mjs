import fs from 'fs';
const S = 'C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad', T = S + '/st2/Assets/MonsterSuit/', X = S + '/proj/Assets/MonsterSuit/Shaders/'; let n = 0;
function edit(f, ...pairs) { let t = fs.readFileSync(f, 'utf8'); const crlf = t.includes('\r\n'); if (crlf) t = t.replaceAll('\r\n', '\n'); for (const [a, b] of pairs) { const c = t.split(a).length - 1; if (c !== 1) { console.log('NOT ONCE (' + c + ') in ' + f.split('/').pop() + ': ' + a.slice(0, 90)); process.exit(1) } t = t.replace(a, () => b); n++ } if (crlf) t = t.replaceAll('\n', '\r\n'); fs.writeFileSync(f, t) }
edit(T + 'Scripts/Map.cs', ['p.y < y + h + 0.5f; /// <summary>How far under its floor a room still counts. The stage reaches down to the cellar, or somebody on the lift would be outside for a moment.</summary>\n            public float deep;',
  'p.y < y + h + 0.5f;\n            /// <summary>How far under its floor a room still counts. The stage reaches down to the cellar, or somebody on the lift would be outside for a moment.</summary>\n            public float deep; public Room Deep(float d) { deep = d; return this; }']);
// The sky outside: a higher moon, more light from above, and something to see in puddles, glass and paint.
edit(T + 'Scripts/OpenAir.cs',
  ['static readonly Color above = new Color(0.062f, 0.084f, 0.128f), beside = new Color(0.036f, 0.049f, 0.075f), below = new Color(0.016f, 0.020f, 0.028f); public const float moonlight = 0.8f; public static readonly Quaternion moonTurn = Quaternion.Euler(27, 202, 0);',
   'static readonly Color above = new Color(0.070f, 0.094f, 0.140f), beside = new Color(0.042f, 0.056f, 0.084f), below = new Color(0.020f, 0.024f, 0.032f);\n        /// <summary>The moon shines a little steeper than it stands in the picture. Otherwise the forest would keep all of its light. Only tests change these.</summary>\n        public static float moonlight = 1.15f, more = 1f; public static Quaternion moonTurn = Quaternion.Euler(41, 202, 0);\n        /// <summary>What smooth things show outside: the night sky. Inside every room has its own picture.</summary>\n        public Texture night, dark;'],
  ['Instance = this; fresh = true; RenderSettings.skybox = sky;', 'Instance = this; fresh = true; RenderSettings.skybox = sky; if (night != null) RenderSettings.customReflectionTexture = night;'],
  ['float k = Mathf.Lerp(0.8f, 1.15f, back);', 'float k = Mathf.Lerp(0.85f, 1.15f, back) * more;'],
  ['void OnDisable() { Air(false, 0);', 'void OnDisable() { Air(false, 0); if (dark != null) RenderSettings.customReflectionTexture = dark;']);
edit(T + 'Scripts/AutoTest.Scout.cs', ['            scout = cam.gameObject.AddComponent<Scout>(); scout.cam = cam;\n', `            scout = cam.gameObject.AddComponent<Scout>(); scout.cam = cam;
            // To try light without building anything: -msmoon pitch,yaw,power -msair 1.5 -msnight 0.03 -msearth 1.6
            if (Arg("-msmoon") is { } moon) { var q = moon.Split(',').Select(F).ToArray(); OpenAir.moonTurn = Quaternion.Euler(q[0], q[1], 0); OpenAir.moonlight = q[2]; if (OpenAir.On) { OpenAir.Show(false); OpenAir.Show(true); } } if (Arg("-msair") is { } air) OpenAir.more = F(air); if (Arg("-msearth") is { } earth) Shader.SetGlobalFloat("_EarthTest", F(earth) - 1);
            if (Arg("-msnight") is { } night) foreach (var v in FindObjectsByType<Volume>(FindObjectsInactive.Include)) if (v.sharedProfile != null && v.sharedProfile.Has<StyleVolume>() && v.profile.TryGet<StyleVolume>(out var style)) style.night.Override(F(night));
`]);
// The beam of the searchlight: haze you can look through, not a plank.
edit(X + 'Beam.shader', ['_Power("Power", Range(0, 2)) = 0.5', '_Power("Power", Range(0, 2)) = 0.12'],
  ['            half4 F(B i) : SV_Target', `            float Hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float Grain(float3 x) { float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(lerp(lerp(Hash(i), Hash(i + float3(1, 0, 0)), f.x), lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x), f.y), lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x), lerp(Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)), f.x), f.y), f.z); }
            half4 F(B i) : SV_Target`],
  ['edge = pow(saturate(abs(dot(normalize(i.n), to / d))), 1.7), along = pow(saturate(1 - i.far_), 1.5) * smoothstep(0, 0.012, i.far_);', 'edge = saturate(abs(dot(normalize(i.n), to / d))), along = pow(saturate(1 - i.far_), 2.4) * smoothstep(0, 0.012, i.far_); edge *= edge * (3 - 2 * edge); edge *= edge;\n                float3 q = i.w * 0.22 - float3(0.16, 0.03, 0.09) * _Time.y; float haze = 0.35 + 0.9 * (Grain(q) * 0.65 + Grain(q * 2.7 + 9) * 0.35);'],
  ['_Power * edge * along * saturate', '_Power * edge * along * haze * saturate']);
// The ground: photographed colors less dark, and puddles that show the sky where trucks have pressed the gravel.
edit(X + 'Road.shader',
  ['            half3 Bump(half4 n, half k)', '            float _EarthTest;\n            half3 Bump(half4 n, half k)'],
  ['half3 c = lerp(ground, gravel, loose); half smooth_ = lerp(0.06, 0.12, loose);', `half3 c = lerp(ground, gravel, loose); half smooth_ = lerp(0.06, 0.12, loose);
                float3 up = normalize(cross(ddy(p), ddx(p))); float low = Cloud(p.xz * 0.19 + 300) + (fine - 0.5) * 0.03, flat_ = smoothstep(0.985, 0.998, abs(up.y)) * loose, damp = smoothstep(0.52, 0.60, low) * flat_, pool = smoothstep(0.605, 0.625, low) * flat_; c *= 1 - 0.42 * damp; smooth_ = lerp(lerp(smooth_, 0.45, damp), 0.95, pool);`],
  ['s.albedo = lerp(c, tar, road);', 's.albedo = saturate(lerp(c, tar, road) * (1.55 + _EarthTest));'],
  ['nStone = Bump(TAKE(_StoneNormal, p.xz / 1.9), 1.1); s.normalTS = normalize(lerp(lerp(nSoil, nStone, loose), nTar, road * (1 - drift * 0.7)));', 'nStone = Bump(TAKE(_StoneNormal, p.xz / 1.9), 1.1); s.normalTS = normalize(lerp(lerp(lerp(nSoil, nStone, loose), half3(0, 0, 1), pool * 0.96), nTar, road * (1 - drift * 0.7)));']);
console.log(n, 'edits');
