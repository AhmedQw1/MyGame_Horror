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
            #define TAKE2(t, u) SAMPLE_TEXTURE2D_GRAD(t, sampler_TarColor, u, gx, gy)
            float Box(float2 p, float2 c, float2 h) { float2 d = abs(p - c) - h; return max(d.x, d.y); }
            /// Two black lines from somebody who braked: from, to, where they begin beside the middle and where they end.
            float Skid(float2 uv, float a, float b, float x0, float x1) { float t = (uv.y - a) / (b - a), x = uv.x - lerp(x0, x1, t * t); return smoothstep(0.14, 0.07, min(abs(x - 0.72), abs(x + 0.72))) * smoothstep(0, 0.2, t) * step(t, 1); }
            void Paint(float2 uv, float3 p, out SurfaceData s)
            {
                s = (SurfaceData)0; float side = abs(uv.x), along = uv.y, way = uv.x < 0 ? 0 : 1; float big = Cloud(p.xz * 0.07), mid = Cloud(p.xz * 0.55 + 40), fine = Grain(p.xz * 9), crumb = Cloud(p.xz * 2.3 + 60); float town = smoothstep(672, 700, along + (Cloud(p.xz * 0.12) - 0.5) * 22);
                // The road was laid in lengths. Every length shows another part of the picture, and a seam of tar hides where they meet, so no crack comes back every four meters.
                float k = floor(along / 12.5), b0 = (k + Hash(float2(k, 3)) * 0.5) * 12.5, b1 = (k + 1 + Hash(float2(k + 1, 3)) * 0.5) * 12.5, own = along < b0 ? k - 1 : k, joint = min(abs(along - b0), abs(along - b1)), flip = Hash(float2(own, 31)) > 0.5 ? -1 : 1; bool lane_ = side < 3.75;
                float2 tu = lane_ ? (uv * float2(flip, 1) + float2(Hash(float2(own, 11)), Hash(float2(own, 23))) * 4.2) / 4.2 : p.xz / 5.3, gx = lane_ ? ddx(uv) * float2(flip, 1) / 4.2 : ddx(p.xz) / 5.3, gy = lane_ ? ddy(uv) * float2(flip, 1) / 4.2 : ddy(p.xz) / 5.3; if (!lane_) flip = 1;
                half3 tar = TAKE2(_TarColor, tu).rgb; half4 tarM = TAKE2(_TarMask, tu); half3 soil = TAKE(_SoilColor, p.xz / 3.1).rgb, leaf = TAKE(_LeafColor, p.xz / 2.7).rgb, stone = TAKE(_StoneColor, p.xz / 1.9).rgb; half lumS = dot(soil, half3(0.3, 0.6, 0.1)), lumL = dot(leaf, half3(0.3, 0.6, 0.1)); stone = lerp(stone, dot(stone, half3(0.3, 0.6, 0.1)), 0.55);
                // The forest floor: black earth, needles and old leaves, moss where nobody walks, a wet ditch.
                half3 earth = soil * half3(0.155, 0.118, 0.084), ground = lerp(soil * half3(0.215, 0.163, 0.112), leaf * half3(0.30, 0.245, 0.155), smoothstep(0.40, 0.58, big + (mid - 0.5) * 0.6)); float moss = smoothstep(0.53, 0.64, Cloud(p.xz * 0.31 + 500) + (fine - 0.5) * 0.14);
                ground = lerp(ground, (lumS * 0.6 + lumL * 0.6) * half3(0.165, 0.205, 0.07), moss * 0.85 * smoothstep(4.8, 6.4, side)); ground *= 0.58 + 0.75 * mid; float ditch = (1 - town) * smoothstep(1.0, 0.3, abs(side - 6.1 + (mid - 0.5) * 0.7)); ground *= 1 - 0.42 * ditch;
                // The edge: gravel that is half mud, and ruts where cars got off the asphalt.
                half3 gravel = stone * half3(0.235, 0.222, 0.205) * (0.55 + 0.65 * mid); float skid = max(Skid(uv, 284, 319, 1.55, 4.3), max(Skid(uv, 490, 523, 1.5, -4.2), Skid(uv, 626, 655, 1.55, 1.2)));
                float rut = max(skid, (1 - town) * smoothstep(0.50, 0.62, Grain(float2(along * 0.047 + 9, way * 7 + 3))) * smoothstep(0.45, 0.14, abs(side - 3.95 - 0.3 * sin(along * 0.13 + way * 2)))); float wob = (mid - 0.5) * 1.5 + (fine - 0.5) * 0.35, loose = 1 - smoothstep(3.7, 4.8, side + wob);
                // Between the buildings: cinders, what is left of old paving, mud, and earth where it broke up. Mud below the heads, a meadow between the floats.
                float scrap = 1 - smoothstep(-2, 5, Box(p.xz, float2(-41, 30), float2(19, 30)) + (big - 0.5) * 12), meadow = 1 - smoothstep(-2, 5, Box(p.xz, float2(40, 30), float2(17, 30)) + (big - 0.5) * 12);
                float paved = smoothstep(0.485, 0.52, Cloud(p.xz * 0.13 + 900) + (crumb - 0.5) * 0.17 + (fine - 0.5) * 0.04) * (1 - 0.75 * scrap) * (1 - 0.9 * meadow), bare = max(smoothstep(0.54, 0.66, big + (fine - 0.5) * 0.2), meadow * smoothstep(0.30, 0.5, mid + 0.12)); half3 yard = lerp(gravel * 0.92, earth * (0.7 + 0.6 * mid), max(0.8 * scrap * smoothstep(0.3, 0.52, mid + 0.06), 0.55 * smoothstep(0.52, 0.62, Cloud(p.xz * 0.23 + 77)))); yard = lerp(yard, ground, bare); yard = lerp(yard, tar * half3(0.235, 0.237, 0.245) * (0.7 + 0.5 * mid), paved);
                gravel = lerp(gravel, earth * (0.65 + 0.5 * mid), saturate(rut + 0.35 * smoothstep(0.45, 0.6, mid))); ground *= 0.55; gravel *= 0.6; yard *= 0.64; half3 c = lerp(lerp(ground, gravel, loose), yard, town); float stony = lerp(loose, (1 - bare) * (1 - paved), town), firm = town * paved; half smooth_ = lerp(0.06, 0.12, stony);
                float3 up = normalize(cross(ddy(p), ddx(p))); float low = Cloud(p.xz * 0.19 + 300) + (fine - 0.5) * 0.03 + rut * 0.05 + ditch * 0.035, flat_ = smoothstep(0.985, 0.998, abs(up.y)) * max(max(loose, town), ditch), damp = smoothstep(0.52, 0.60, low) * flat_, pool = smoothstep(0.605, 0.618, low) * flat_ * smoothstep(3.42, 3.52, side + (crumb - 0.5) * 0.3); c *= 1 - 0.42 * damp; smooth_ = lerp(lerp(smooth_, 0.2, damp), 0.93, saturate(pool * 8));
                // The asphalt itself. Its edge crumbles away.
                float edge = side + (mid - 0.5) * 0.45 + (crumb - 0.5) * 0.75 + (fine - 0.5) * 0.14, road = 1 - smoothstep(3.20, 3.36, edge), lane = min(abs(side - 0.75), abs(side - 2.35)); tar *= half3(0.235, 0.242, 0.258) * (0.7 + 0.45 * big) * (0.8 + 0.4 * Hash(float2(own, 47)));
                // Repairs, one darker than the other, and holes that nobody repaired any more.
                float2 cell = float2(floor(along / 7.5), way + 40), at = float2(0.9 + 1.3 * Hash(cell + float2(0, 10)), (cell.x + 0.3 + 0.4 * Hash(cell + float2(0, 20))) * 7.5), half_ = float2(0.4 + 0.75 * Hash(cell + float2(0, 30)), 0.45 + 1.9 * Hash(cell + float2(0, 50))); float rim_ = max(abs(side - at.x) - half_.x, abs(along - at.y) - half_.y) + (mid - 0.5) * 0.10 + (fine - 0.5) * 0.05, has = step(Hash(cell), 0.4), patch_ = has * smoothstep(0.03, -0.03, rim_);
                float seam = max(has * smoothstep(0.055, 0.02, abs(rim_)), step(0.25, Hash(float2(own, 5))) * smoothstep(0.055, 0.02, joint + (fine - 0.5) * 0.05)), hole = smoothstep(0.715, 0.745, Cloud(p.xz * 0.83 + 700) + (fine - 0.5) * 0.03) * (1 - patch_);
                tar = lerp(tar, half3(0.040, 0.041, 0.045) * (0.8 + 0.4 * fine), patch_ * (0.55 + 0.35 * Hash(cell + float2(0, 60)))); tar *= 1 - 0.2 * smoothstep(0.42, 0.05, lane);
                // Needles blow onto the road and stay where no tire goes.
                float drift = smoothstep(0.5, 0.78, Cloud(p.xz * 0.8 + 90) + smoothstep(1.6, 3.2, side) * 0.24 + smoothstep(0.3, 0.8, lane) * 0.12 - town * 0.1); float wet = smoothstep(0.54, 0.7, Cloud(p.xz * 0.23 + 200) + smoothstep(0.4, 0.05, lane) * 0.07);
                float dash = step(frac(along / 9.0), 0.42) * step(side, 0.065) + step(abs(side - 2.93), 0.05); dash *= smoothstep(0.40, 0.66, Cloud(p.xz * 2.4 + 300)) * 0.72 * (1 - patch_) * (1 - 0.6 * smoothstep(0.35, 0.05, abs(side - 2.35) * (1 - town))); tar = lerp(tar, half3(0.30, 0.28, 0.23) * (0.55 + tarM.g * 0.4), dash); tar = lerp(tar, 0.016, max(seam * 0.85, skid * 0.72 * smoothstep(0.3, 0.55, crumb + 0.1)));
                tar *= 1 - 0.45 * wet; float film = max(smoothstep(0.62, 0.70, wet), smoothstep(0.78, 0.80, Cloud(p.xz * 0.83 + 700))) * (1 - smoothstep(0.35, 0.55, drift) * (1 - hole)) * (1 - smoothstep(2.62, 2.80, edge)); /* a puddle ends before the asphalt does: half asphalt, half gravel shone as a white line */ half tarS = lerp(lerp(0.20 + 0.14 * (1 - mid), 0.28, wet), 0.955, saturate(film * 8));
                tar = lerp(tar, ground * 1.15, drift * 0.8); tar = lerp(tar, earth * (0.5 + 0.4 * fine), hole); tarS = lerp(tarS, 0.08, max(drift, hole) * (1 - saturate(film * 8)));
                s.albedo = saturate(lerp(c, tar, road) * (1.55 + _EarthTest)); s.smoothness = lerp(lerp(smooth_, max(smooth_, 0.2), firm), tarS, road); s.metallic = 0;
                // Half wet ground is half smooth, and the moon and the bright sky drew a white line around every puddle there. Water starts at a thin edge now, and that edge itself does not shine. Wet asphalt is dark, only standing water is a mirror.
                float water = lerp(pool, film, road), rim = 4 * water * (1 - water); s.specular = 0.04 * max((1 - saturate(water * 8)) * lerp(1, 0.55, road * wet), 0.05 * smoothstep(0.3, 0.75, water)) * (1 - 0.6 * damp * (1 - pool) * (1 - road)) * (1 - rim); s.occlusion = lerp(1, tarM.g, max(road, firm)) * (1 - 0.7 * rim) * (1 - 0.5 * hole * road * (1 - film)); s.alpha = 1; s.emission = 0;
                half3 nTar = Bump(TAKE2(_TarNormal, tu), lerp(lerp(1.0, 0.5, max(wet, patch_)), 0.05, saturate(film * 8))), nSoil = Bump(TAKE(_SoilNormal, p.xz / 3.1), 1.3), nStone = Bump(TAKE(_StoneNormal, p.xz / 1.9), 1.1); nTar.x *= flip; half3 nEarth = lerp(lerp(nSoil, nStone, stony), nTar, firm);
                s.normalTS = normalize(lerp(lerp(nEarth, half3(0, 0, 1), max(saturate(pool * 8) * 0.97, damp * 0.25)), lerp(nTar, nStone, hole * (1 - saturate(film * 8))), road * (1 - drift * 0.7)));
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
