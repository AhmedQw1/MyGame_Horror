// The night over the forest: a moon behind thin clouds and a few stars. Only drawn while you are outside.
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
            float Grain(float3 x) { float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(lerp(lerp(Hash(i), Hash(i + float3(1, 0, 0)), f.x), lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x), f.y), lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x), lerp(Hash(i + float3(0, 1, 1)), Hash(i + 1), f.x), f.y), f.z); }
            half4 F(B i) : SV_Target
            {
                float3 d = normalize(i.d); float up = saturate(d.y); float3 moon = normalize(float3(0.334, 0.454, 0.826));
                float3 c = lerp(float3(0.0235, 0.034, 0.05), float3(0.0065, 0.0105, 0.019), pow(up, 0.55)); if (d.y < 0) c *= saturate(1 + d.y * 4) * 0.6;
                float2 q = d.xz / max(d.y + 0.22, 0.05); float cl = 0, a = 0.5; float3 p = float3(q * 1.5, _Time.y * 0.012); [unroll] for (int k = 0; k < 4; k++) { cl += a * Grain(p); p = p * 2.1 + 3.7; a *= 0.5; } cl = smoothstep(0.42, 0.78, cl);
                float m = saturate(dot(d, moon)); float disc = smoothstep(0.99955, 0.9997, m); float glow = pow(m, 900) * 0.5 + pow(m, 60) * 0.10 + pow(m, 8) * 0.03; float craters = 0.75 + 0.35 * Grain(d * 160);
                float3 s = floor(d * 190); float star = step(0.9962, Hash(s)) * (0.3 + 0.7 * Hash(s + 9)); float3 f = frac(d * 190) - 0.5; star *= smoothstep(0.28, 0.02, length(f)) * smoothstep(0.02, 0.25, d.y);
                c += star * 0.22 * float3(0.8, 0.9, 1) * (1 - cl); c += disc * craters * float3(0.95, 0.93, 0.85) * (1 - cl * 0.72) * 1.3; c += glow * float3(0.42, 0.5, 0.62) * 0.5; c = lerp(c, c * 0.55 + float3(0.017, 0.022, 0.03) * (0.35 + glow * 9), cl * 0.75 * smoothstep(-0.02, 0.2, d.y)); return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
