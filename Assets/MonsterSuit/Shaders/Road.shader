// The ground of the forest road in one surface: wet cracked asphalt with a worn line, loose gravel at the edge, needles and leaves beyond.
// Which one you see depends on how far beside the middle a point is, with noise, so no edge is straight. Light, shadow and fog come from the engine's own Lit shader.
Shader "Monster Suit/Road"
{
    Properties
    {
        [MainTexture] _BaseMap("Unused", 2D) = "white" {} [MainColor] _BaseColor("Unused", Color) = (1,1,1,1) _Cutoff("Cutoff", Range(0,1)) = 0.5 _Smoothness("Smoothness", Range(0,1)) = 0.1 _Metallic("Metal", Range(0,1)) = 0 _BumpScale("Bump", Float) = 1 [Normal] _BumpMap("Bump", 2D) = "bump" {} _OcclusionStrength("Shade", Range(0,1)) = 1 [HideInInspector] _Surface("Surface", Float) = 0 [HideInInspector] _Cull("Cull", Float) = 2
        [NoScaleOffset] _TarColor("Asphalt", 2D) = "gray" {} [NoScaleOffset] _TarNormal("Asphalt bump", 2D) = "bump" {} [NoScaleOffset] _TarMask("Asphalt mask", 2D) = "white" {}
        [NoScaleOffset] _SoilColor("Forest floor", 2D) = "gray" {} [NoScaleOffset] _SoilNormal("Forest floor bump", 2D) = "bump" {}
        [NoScaleOffset] _StoneColor("Gravel", 2D) = "gray" {} [NoScaleOffset] _StoneNormal("Gravel bump", 2D) = "bump" {}
        [NoScaleOffset] _LeafColor("Leaves", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardLit" Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex LitPassVertex
            #pragma fragment LitPassFragment
            #define _NORMALMAP 1
            #define _SPECULAR_SETUP 1
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_REFLECTION
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _VOLUMETRIC_FOG
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            TEXTURE2D(_TarColor); TEXTURE2D(_TarNormal); TEXTURE2D(_TarMask); TEXTURE2D(_SoilColor); TEXTURE2D(_SoilNormal); TEXTURE2D(_StoneColor); TEXTURE2D(_StoneNormal); TEXTURE2D(_LeafColor); SAMPLER(sampler_TarColor);
            #define TAKE(t, u) SAMPLE_TEXTURE2D(t, sampler_TarColor, u)
            // Whole numbers only. With fractions the four corners of a square were rounded differently from those of its neighbour, and the ground showed tiles.
            float Hash(float2 p) { uint2 q = asuint(int2(p)) * uint2(1597334677u, 3812015801u); uint n = (q.x ^ q.y) * 1597334677u; n ^= n >> 15; n *= 2246822519u; return (n >> 8) * (1.0 / 16777216.0); }
            float Grain(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y); }
            float Cloud(float2 p) { return Grain(p) * 0.55 + Grain(p * 2.3 + 17) * 0.3 + Grain(p * 5.1 + 5) * 0.15; }
            float _EarthTest;
            half3 Bump(half4 n, half k) { return UnpackNormalScale(n, k); }
            void Paint(float2 uv, float3 p, out SurfaceData s)
            {
                s = (SurfaceData)0; float side = abs(uv.x), along = uv.y; float town = smoothstep(672, 700, along + (Cloud(p.xz * 0.12) - 0.5) * 22);
                half3 tar = TAKE(_TarColor, uv / 4.2).rgb; half4 tarM = TAKE(_TarMask, uv / 4.2); half3 soil = TAKE(_SoilColor, p.xz / 3.1).rgb, leaf = TAKE(_LeafColor, p.xz / 2.7).rgb, stone = TAKE(_StoneColor, p.xz / 1.9).rgb; float big = Cloud(p.xz * 0.07), mid = Cloud(p.xz * 0.55 + 40), fine = Grain(p.xz * 9);
                // The soil is darker and browner than it was photographed in the sun, with green where moss has grown.
                half lum = dot(leaf, half3(0.3, 0.6, 0.1)); half3 ground = lerp(soil * half3(0.40, 0.33, 0.25), leaf * half3(0.52, 0.5, 0.36), smoothstep(0.42, 0.6, big + (mid - 0.5) * 0.5)); ground *= 0.65 + 0.6 * mid; half3 gravel = stone * half3(0.36, 0.34, 0.33) * (0.6 + 0.6 * mid);
                float wob = (mid - 0.5) * 1.5 + (fine - 0.5) * 0.35, edge = side + wob; float road = 1 - smoothstep(3.02, 3.42, edge), loose = 1 - smoothstep(4.0, 5.4, edge); loose = max(loose, town * (1 - 0.75 * smoothstep(0.52, 0.66, big + (fine - 0.5) * 0.2)));
                half3 c = lerp(ground, gravel, loose); half smooth_ = lerp(0.06, 0.12, loose);
                float3 up = normalize(cross(ddy(p), ddx(p))); float low = Cloud(p.xz * 0.19 + 300) + (fine - 0.5) * 0.03, flat_ = smoothstep(0.985, 0.998, abs(up.y)) * loose, damp = smoothstep(0.52, 0.60, low) * flat_, pool = smoothstep(0.605, 0.618, low) * flat_ * smoothstep(3.42, 3.52, edge); c *= 1 - 0.42 * damp; smooth_ = lerp(lerp(smooth_, 0.2, damp), 0.93, saturate(pool * 8));
                // Needles blow onto the road and stay where no tire goes.
                float lane = min(abs(side - 0.75), abs(side - 2.35)), drift = smoothstep(0.5, 0.78, Cloud(p.xz * 0.8 + 90) + smoothstep(1.6, 3.2, side) * 0.22 + smoothstep(0.3, 0.8, lane) * 0.12 - town * 0.15);
                tar *= half3(0.36, 0.37, 0.39) * (0.75 + 0.5 * big); tar *= 1 - 0.22 * smoothstep(0.42, 0.05, lane); float wet = smoothstep(0.54, 0.7, Cloud(p.xz * float2(0.23, 0.23) + 200) + smoothstep(0.4, 0.05, lane) * 0.07);
                float dash = step(frac(along / 9.0), 0.42) * step(side, 0.065) + step(abs(side - 2.93), 0.05); dash *= smoothstep(0.34, 0.62, Cloud(p.xz * 2.4 + 300)) * 0.8; half3 paint = half3(0.42, 0.40, 0.33); tar = lerp(tar, paint * (0.6 + tarM.g * 0.4), dash);
                tar *= 1 - 0.45 * wet; float film = smoothstep(0.62, 0.70, wet) * (1 - smoothstep(0.35, 0.55, drift)) * (1 - smoothstep(2.86, 2.98, edge)); /* a puddle ends before the asphalt does: half asphalt, half gravel shone as a white line */ half tarS = lerp(lerp(0.26 + 0.2 * (1 - mid), 0.36, wet), 0.93, saturate(film * 8)); tar = lerp(tar, ground * 0.9, drift * 0.8); tarS = lerp(tarS, 0.08, drift * (1 - saturate(film * 8)));
                s.albedo = saturate(lerp(c, tar, road) * (1.55 + _EarthTest)); s.smoothness = lerp(smooth_, tarS, road); s.metallic = 0;
                // Half wet ground is half smooth, and the moon and the bright sky drew a white line around every puddle there. Water starts at a thin edge now, and that edge itself hardly shines.
                float water = lerp(pool, film, road), rim = 4 * water * (1 - water); s.specular = 0.04 * max(1 - saturate(water * 8), smoothstep(0.3, 0.75, water)) * (1 - 0.6 * damp * (1 - pool) * (1 - road)); /* damp gravel is dark, it does not shine against the moon */ s.occlusion = lerp(1, tarM.g, road) * (1 - 0.7 * rim); s.alpha = 1; s.emission = 0;
                half3 nTar = Bump(TAKE(_TarNormal, uv / 4.2), lerp(lerp(1.0, 0.5, wet), 0.05, saturate(film * 8))), nSoil = Bump(TAKE(_SoilNormal, p.xz / 3.1), 1.3), nStone = Bump(TAKE(_StoneNormal, p.xz / 1.9), 1.1); s.normalTS = normalize(lerp(lerp(lerp(nSoil, nStone, loose), half3(0, 0, 1), max(saturate(pool * 8) * 0.97, damp * 0.25)), nTar, road * (1 - drift * 0.7)));
            }
            #define InitializeStandardLitSurfaceData(u, s) Paint(u, input.positionWS, s)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode" = "DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode" = "DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #pragma multi_compile _ _WRITE_SMOOTHNESS
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            ENDHLSL
        }
    }
}
