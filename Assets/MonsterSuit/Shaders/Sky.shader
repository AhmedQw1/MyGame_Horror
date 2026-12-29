// The night over the forest and the factory: a blue moon behind fast low clouds, a few stars, and very far away a fairground that nobody can reach. Only drawn while you are outside.
Shader "Monster Suit/Night sky"
{
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "RenderPipeline" = "UniversalPipeline" "PreviewType" = "Skybox" } Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct B { float4 c : SV_POSITION; float3 d : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            B V(A i) { B o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.c = TransformObjectToHClip(i.p.xyz); o.d = i.p.xyz; return o; }
            float Hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float Grain(float3 x) { float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(lerp(lerp(Hash(i), Hash(i + float3(1, 0, 0)), f.x), lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x), f.y), lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x), lerp(Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)), f.x), f.y), f.z); }
            float Cloud(float2 q, float t) { float cl = 0, a = 0.5; float3 p = float3(q, t); [unroll] for (int k = 0; k < 4; k++) { cl += a * Grain(p); p = p * 2.1 + 3.7; a *= 0.5; } return cl; }
            half4 F(B i) : SV_Target
            {
                float3 d = normalize(i.d); float up = saturate(d.y), t = _Time.y; float3 moon = normalize(float3(0.498, 0.454, 0.739));
                float3 c = lerp(float3(0.021, 0.036, 0.058), float3(0.0058, 0.0105, 0.0215), pow(up, 0.55)); if (d.y < 0) c *= saturate(1 + d.y * 4) * 0.6;
                // Two layers. The low one is torn and quick, so the moon keeps going in and out.
                float2 q = d.xz / max(d.y + 0.22, 0.05); float high = smoothstep(0.42, 0.78, Cloud(q * 1.5 + t * float2(0.004, 0.0015), t * 0.01)), low = smoothstep(0.47, 0.70, Cloud(q * 0.95 + t * float2(0.034, 0.012), t * 0.02 + 9)), cl = saturate(high * 0.75 + low);
                float m = saturate(dot(d, moon)), disc = smoothstep(0.99945, 0.99962, m), glow = pow(m, 900) * 0.5 + pow(m, 60) * 0.12 + pow(m, 8) * 0.035, craters = 0.72 + 0.4 * Grain(d * 150);
                float3 s = floor(d * 190); float star = step(0.9962, Hash(s)) * (0.3 + 0.7 * Hash(s + 9)); float3 f = frac(d * 190) - 0.5; star *= smoothstep(0.28, 0.02, length(f)) * smoothstep(0.02, 0.25, d.y);
                c += star * 0.22 * float3(0.75, 0.88, 1) * (1 - cl); c += disc * craters * float3(0.56, 0.78, 1.12) * (1 - cl * 0.78) * 0.62; c += glow * float3(0.30, 0.48, 0.78) * 0.55 * (1 - low * 0.35);
                // A cloud in front of the moon gets a bright edge.
                float edge = low * (1 - low) * 4; c = lerp(c, c * 0.5 + float3(0.013, 0.021, 0.034) * (0.35 + glow * 10) + float3(0.25, 0.4, 0.62) * edge * glow * 0.8, cl * 0.8 * smoothstep(-0.02, 0.2, d.y));
                // The fairground on its hill, far away: a wheel that still turns with half of its lamps, a tent, a slide tower and what is left of a coaster. Behind it hangs a warm breath, and that is why you can see its shape at all.
                float3 haze = float3(0.0125, 0.0195, 0.0335); float2 fa = normalize(float2(0.93, 0.37)); float ahead = dot(d.xz, fa); float3 lamps = 0; float hall = 0; if (ahead > 0.6)
                {
                    float2 v = float2(dot(d.xz, float2(fa.y, -fa.x)), d.y) / ahead, w = v - float2(0, 0.186); const float R = 0.075, n = 16; float r = length(w), an = (atan2(w.y, w.x) / 6.28318 + t * 0.006) * n, k = frac(an) - 0.5, id = floor(an) - n * floor(floor(an) / n), g = 0.098;
                    float px = fwidth(r) * 0.7 + 0.0004; float bulb = smoothstep(0.0032 + px, 0.0012, length(float2(r - R, k * 6.28318 * R / n))) * step(0.42, Hash(float3(id, 3, 7))) * (0.7 + 0.3 * sin(t * 2.1 + id * 2)); float3 tint = id % 3 < 1 ? float3(1, 0.62, 0.25) : id % 3 < 2 ? float3(0.85, 0.24, 0.16) : float3(0.55, 0.75, 0.85);
                    c += float3(0.5, 0.23, 0.10) * (exp(-dot((v - float2(-0.03, 0.12)) * float2(0.55, 1.1), (v - float2(-0.03, 0.12)) * float2(0.55, 1.1)) * 30) * 0.10 + exp(-abs(v.y - 0.10) * 22 - v.x * v.x * 9) * 0.05) * (0.85 + 0.15 * sin(t * 0.9)) * (1 - 0.35 * low);
                    float spoke = smoothstep(0.0014 + px, 0.0002, abs(k) * 6.28318 * r / n) * step(r, R) + smoothstep(0.0016 + px, 0.0004, abs(r - R)) + smoothstep(0.0010 + px, 0.0002, abs(r - R * 0.86)); float leg = smoothstep(0.0020 + px, 0.0005, abs(abs(w.x) + w.y * 0.42)) * step(w.y, 0), car = step(length(float2(r - R - 0.006, k * 6.28318 * R / n)), 0.0045);
                    // the big tent with two masts, and a small one beside it
                    float2 e = v - float2(-0.165, g); float roof = 0.052 - abs(abs(e.x) - 0.022) * 0.72 - 0.010 * sin(saturate(abs(e.x) / 0.075) * 3.14); float tent = step(abs(e.x), 0.074) * step(e.y, max(roof, 0.018)) + step(abs(abs(e.x) - 0.022), 0.0009 + px * 0.5) * step(e.y, 0.066); e = v - float2(-0.262, g); tent += step(abs(e.x), 0.030) * step(e.y, max(0.034 - abs(e.x) * 0.9, 0.010));
                    // the slide tower, with a lamp for aeroplanes that nobody switched off
                    e = v - float2(-0.098, g); float tower = step(abs(e.x), 0.0058 + 0.004 * saturate(1 - e.y / 0.085)) * step(e.y, 0.085) + step(abs(e.x), 0.0095 - (e.y - 0.085) * 0.6) * step(0.085, e.y) + step(abs(abs(e.x) - 0.011 + 0.003 * sin(e.y * 190)), 0.0014 + px * 0.4) * step(e.y, 0.07);
                    // the coaster: a track that rises and falls, posts below it, and a piece that is missing
                    float x = v.x - 0.115, track = 0.030 + 0.026 * sin(x * 33 - 0.7) + 0.017 * sin(x * 71 + 1.2) + 0.012; e = float2(frac(x * 62) - 0.5, v.y - g); float span = step(0, x) * step(x, 0.235) * (1 - step(0.128, x) * step(x, 0.147)); float ride = span * (smoothstep(0.0017 + px, 0.0005, abs(e.y - track)) + step(abs(e.x) / 62, 0.0007 + px * 0.4) * step(e.y, track) + step(abs(frac(e.y * 58 + x * 62) - 0.5) / 58, 0.0005 + px * 0.25) * step(e.y, track) * 0.6);
                    hall = saturate(spoke * 0.8 + leg + car + tent + tower + ride); lamps += bulb * tint * 0.9; lamps += float3(0.9, 0.12, 0.07) * smoothstep(0.0042, 0.001, length(v - float2(-0.098, g + 0.104))) * (sin(t * 1.7) > 0.2 ? 0.8 : 0.05); lamps += float3(0.8, 0.42, 0.16) * smoothstep(0.0035, 0.001, length(v - float2(-0.165, g + 0.006))) * 0.6;
                    c = lerp(c, haze * 0.22, hall);
                }
                c += lamps;
                // Three rows of hills. The nearest one carries firs, the farthest is only a line in the haze.
                float3 o = normalize(float3(d.x, 0, d.z)); float back = 0.088 + 0.085 * Grain(o * 2.3 + 11) + 0.022 * Grain(o * 9 + 3), mid = 0.052 + 0.075 * Grain(o * 3.7 + 31) + 0.012 * Grain(o * 23), near = 0.030 + 0.055 * Grain(o * 5.1 + 71); float tooth = Grain(o * 190), wide = Grain(o * 62 + 5); near += 0.011 * tooth * tooth + 0.008 * wide; mid += 0.0045 * tooth; if (dot(o.xz, fa) > 0.90) { float u = saturate((dot(o.xz, fa) - 0.90) / 0.07); back = lerp(back, 0.094, u); mid = lerp(mid, min(mid, 0.082), u); }
                float soft = fwidth(d.y) * 0.8 + 0.0006; float moonly = 0.7 + 0.9 * pow(saturate(dot(o.xz, normalize(moon.xz))), 3); c = lerp(c, haze * moonly * 0.80, smoothstep(back + soft, back - soft, d.y) * 0.92 * (1 - hall)); c = lerp(c, haze * moonly * 0.55, smoothstep(mid + soft, mid - soft, d.y)); c = lerp(c, haze * 0.27, smoothstep(near + soft, near - soft, d.y)); if (d.y < 0) c *= saturate(1 + d.y * 4) * 0.8;
                // A little noise, or the fog around the moon shows steps.
                c *= 1 + (Hash(float3(floor(i.c.xy), floor(t * 24) % 61)) - 0.5) * 0.09; return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
