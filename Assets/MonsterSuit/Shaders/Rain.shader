// A drizzle around the viewer: streaks on two drums of air. The inner one is wider than the car, so it never rains on the seats.
Shader "Monster Suit/Rain"
{
    Properties { _Much("How much", Range(0, 1)) = 1 }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" } Cull Off ZWrite Off Blend One One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) float _Much; CBUFFER_END
            float4 _RoofAt[2], _RoofSize[2]; // the tunnel and the canopy of the station: middle and which way it runs, then half its length, half its width, its height
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float2 k : TEXCOORD1; }; struct B { float4 c : SV_POSITION; float2 uv : TEXCOORD0; float2 k : TEXCOORD1; float3 w : TEXCOORD2; };
            B V(A i) { B o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.uv = i.uv; o.k = i.k; return o; }
            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            half4 F(B i) : SV_Target
            {
                // No drop falls under a roof, also not when you stand in front of it and look in.
                for (int n = 0; n < 2; n++) { float2 d = i.w.xz - _RoofAt[n].xy, way = _RoofAt[n].zw; if (abs(dot(d, way)) < _RoofSize[n].x && abs(dot(d, float2(way.y, -way.x))) < _RoofSize[n].y && i.w.y < _RoofSize[n].z) discard; }
                // uv.x counts columns around, uv.y is the height in metres, k.x is the layer.
                float col = floor(i.uv.x), x = frac(i.uv.x) - 0.5, r = Hash(float2(col, i.k.x * 17 + 3)), fall = i.uv.y + _Time.y * (6.2 + r * 2.4) + r * 40, cell = floor(fall / 2.6), y = frac(fall / 2.6), on = step(Hash(float2(col + i.k.x * 31, cell)), 0.34 * _Much), len = 0.10 + 0.07 * r;
                float wide = max(0.07, fwidth(i.uv.x) * 0.6), a = on * smoothstep(wide, 0, abs(x + (r - 0.5) * 0.6)) * smoothstep(0, len * 0.3, y) * smoothstep(len, len * 0.6, y) * saturate(0.07 / wide) * smoothstep(0, 1.2, i.k.y) * smoothstep(0, 1.2, 1 - i.k.y + 0.6);
                return half4(float3(0.055, 0.075, 0.10) * a, 0);
            }
            ENDHLSL
        }
    }
}
