// The light of the game, "Last matinee": the dark leans to stage blue, the light to lamp gold. Drawn over the picture before glow and grain.
Shader "Hidden/Monster Suit/Style"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Blend Off Cull Off
        Pass
        {
            Name "Style"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _Dark, _Bright; // tints, w = amount
            float4 _Tone;          // contrast, color strength, night blue left in the dark

            float Lum(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 c = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, i.texcoord, 0).rgb; float l = Lum(c), t = saturate(l / (l + 0.06));
                float3 tint = lerp(_Dark.rgb, _Bright.rgb, smoothstep(0.1, 0.8, t)); c = lerp(c, l * tint / max(Lum(tint), 1e-3), lerp(_Dark.w, _Bright.w, t));
                c = max(0, lerp(Lum(c).xxx, c, _Tone.y));
                c *= pow(max(Lum(c), 0.02) / 0.02, _Tone.x - 1); // only from the half dark up, so the night is never crushed to black
                float k = saturate(1 - Lum(c) / 0.03); c += _Dark.rgb * (_Tone.z * k * k); // the guide: the dark is night blue, never plain black
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
