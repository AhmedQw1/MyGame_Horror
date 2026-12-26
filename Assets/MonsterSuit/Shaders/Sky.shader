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
                // The fairground: a wheel that still turns, half of its lamps, and a warm breath over the hills.
                float2 fa = normalize(float2(0.93, 0.37)); float ahead = dot(d.xz, fa); if (ahead > 0.6)
                {
                    float2 w = float2(dot(d.xz, float2(fa.y, -fa.x)), d.y) / ahead - float2(0, 0.168); const float R = 0.075, n = 16; float r = length(w), an = (atan2(w.y, w.x) / 6.28318 + t * 0.006) * n, k = frac(an) - 0.5, id = floor(an) - n * floor(floor(an) / n);
                    float px = fwidth(r) * 0.7 + 0.0004; float bulb = smoothstep(0.0032 + px, 0.0012, length(float2(r - R, k * 6.28318 * R / n))) * step(0.42, Hash(float3(id, 3, 7))) * (0.7 + 0.3 * sin(t * 2.1 + id * 2)); float3 tint = id % 3 < 1 ? float3(1, 0.62, 0.25) : id % 3 < 2 ? float3(1, 0.22, 0.2) : float3(0.4, 0.95, 0.85);
                    float spoke = smoothstep(0.0014 + px, 0.0002, abs(k) * 6.28318 * r / n) * step(r, R) + smoothstep(0.0012 + px, 0.0002, abs(r - R)); float leg = smoothstep(0.0016 + px, 0.0003, abs(abs(w.x) + w.y * 0.42)) * step(w.y, 0) * step(-0.17, w.y);
                    c = lerp(c, float3(0.004, 0.005, 0.008), saturate(spoke * 0.7 + leg)); c += bulb * tint * 0.9; c += float3(0.5, 0.21, 0.09) * exp(-dot(w + float2(0, 0.10), w + float2(0, 0.10)) * 26) * 0.085 * (0.85 + 0.15 * sin(t * 0.9));
                }
                // A little noise, or the fog around the moon shows steps.
                c *= 1 + (Hash(float3(floor(i.c.xy), floor(t * 24) % 61)) - 0.5) * 0.09; return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
