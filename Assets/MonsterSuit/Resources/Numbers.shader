// For the tests: writes the number of a piece, how far it is and which side you see into a picture of plain numbers.
Shader "Hidden/Monster Suit/Numbers"
{
    Properties { _First_ ("Drawn first", Float) = 1 _Then_ ("Drawn then", Float) = 2 }
    SubShader
    {
        Cull Off ZWrite On ZTest LEqual
        HLSLINCLUDE
        #pragma target 4.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        float _Id, _Both, _Peel; Texture2D<float4> _First;
        struct V { float4 clip : SV_POSITION; float3 at : TEXCOORD0; };
        V Vert(float4 p : POSITION) { V o; o.at = TransformObjectToWorld(p.xyz); o.clip = mul(UNITY_MATRIX_VP, float4(o.at, 1)); return o; }
        float Far(V i) { return length(mul(UNITY_MATRIX_V, float4(i.at, 1)).xyz); }
        ENDHLSL
        // Everything, with the side you see. The backs first and a hair further away: where a cloth has a face on both sides, the front counts.
        Pass { Cull [_First_] Offset 1, 1 HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4 Frag(V i, bool front : SV_IsFrontFace) : SV_Target { return float4(_Id, Far(i), _Both > 0.5 ? 2 : front ? 1 : 0, 1); }
            ENDHLSL }
        // Then the fronts.
        Pass { Cull [_Then_]  HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4 Frag(V i, bool front : SV_IsFrontFace) : SV_Target { return float4(_Id, Far(i), _Both > 0.5 ? 2 : front ? 1 : 0, 1); }
            ENDHLSL }
        // Only another piece in exactly the same place as the first one, seen from the same side.
        Pass { HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4 Frag(V i, bool front : SV_IsFrontFace) : SV_Target { float4 one = _First.Load(int3(i.clip.xy, 0)); float far = Far(i), side = _Both > 0.5 ? 2 : front ? 1 : 0; if (abs(one.x - _Id) < 0.5 || abs(far - one.y) > _Peel || one.x < 0.5 || abs(side - one.z) > 0.5) discard; return float4(_Id, far, side, one.x); }
            ENDHLSL }
    }
}
