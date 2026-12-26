// The light of a searchlight in the haze: soft at the edges, thinner with every metre.
Shader "Monster Suit/Beam"
{
    Properties { _Tint("Color", Color) = (1, 0.8, 0.45, 1) _Power("Power", Range(0, 2)) = 0.12 }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" } Cull Off ZWrite Off Blend One One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial) float4 _Tint; float _Power; CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; }; struct B { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float far_ : TEXCOORD2; };
            B V(A i) { B o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.far_ = i.uv.y; return o; }
            float Hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float Grain(float3 x) { float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(lerp(lerp(Hash(i), Hash(i + float3(1, 0, 0)), f.x), lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x), f.y), lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x), lerp(Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)), f.x), f.y), f.z); }
            half4 F(B i) : SV_Target
            {
                // Bright along the middle and gone before the rim, like light in thin mist. A beam with one brightness across looks like a plank.
                float3 to = _WorldSpaceCameraPos - i.w; float d = length(to), n = saturate(abs(dot(normalize(i.n), to / d))), edge = exp(-4.6 * (1 - n * n)) * smoothstep(0, 0.3, n), along = pow(saturate(1 - i.far_), 2.0) * smoothstep(0, 0.012, i.far_);
                // It sinks softly into trees and walls instead of being cut off by them.
                float behind = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.c)), _ZBufferParams) - i.c.w; edge *= saturate(behind / 7);
                float3 q = i.w * 0.22 - float3(0.16, 0.03, 0.09) * _Time.y; float haze = 0.15 + 1.3 * (Grain(q) * 0.62 + Grain(q * 2.7 + 9) * 0.38);
                return half4(_Tint.rgb * (_Power * edge * along * haze * saturate((d - 2) / 14) * exp(-d * 0.0035)), 0);
            }
            ENDHLSL
        }
    }
}
