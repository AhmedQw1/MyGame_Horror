// Trees, bushes, ferns and grass. Leaves need no gloss, no reflections and no stains, so this is much cheaper than the engine's own Lit shader, and it knows the wind.
Shader "Monster Suit/Leaves"
{
    Properties
    {
        [MainTexture] _BaseMap("Picture", 2D) = "white" {} [MainColor] _BaseColor("Color", Color) = (1,1,1,1) _Cutoff("Cutoff", Range(0,1)) = 0.4 _BumpScale("Bump", Float) = 1 [Normal] _BumpMap("Bump", 2D) = "bump" {} [HideInInspector] _Cull("Cull", Float) = 0
        [HideInInspector] _SpecColor("Stone, not a leaf", Color) = (0,0,0,0) [HideInInspector] _EmissionColor("Unused", Color) = (0,0,0,0) [HideInInspector] _EmissionMap("Unused", 2D) = "black" {} [HideInInspector] _SpecGlossMap("Unused", 2D) = "black" {} [HideInInspector] _Blend("Unused", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "SimpleLit" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardLit" Tags { "LightMode" = "UniversalForward" } Cull [_Cull]
            HLSLPROGRAM
            #pragma target 4.5
            #pragma editor_sync_compilation
            #pragma vertex V
            #pragma fragment F
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _VOLUMETRIC_FOG
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #pragma skip_variants INSTANCING_ON
            #pragma instancing_options procedural:Planted renderinglayer
            #define BUMP_SCALE_NOT_SUPPORTED 1
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitForwardPass.hlsl"
            #include "Leaves.hlsl"
            Varyings V(Attributes i PLANTED, out nointerpolation half own : TEXCOORD13) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); float2 at = Foot().xz; own = frac(sin(dot(at, float2(12.9898, 78.233))) * 43758.5453); return LitPassVertexSimple(i); }
            void F(Varyings i, nointerpolation half own : TEXCOORD13, out half4 color : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint layers : SV_Target1
            #endif
            )
            {
                UNITY_SETUP_INSTANCE_ID(i); half4 pic = SampleBaseMap(i.uv);
                #ifdef _ALPHATEST_ON
                clip(pic.a - _Cutoff);
                #endif
                SurfaceData s = (SurfaceData)0; s.albedo = lerp(lerp(dot(pic.rgb, half3(0.3, 0.6, 0.1)).xxx, pic.rgb, 0.66) * half3(0.90, 0.94, 1.0), pic.rgb, _SpecColor.r) * _BaseColor.rgb; /* a photo by day is greener than a forest at night */ s.alpha = 1; s.occlusion = 1; s.normalTS = half3(0, 0, 1);
                #ifdef _NORMALMAP
                s.normalTS = SampleNormal(i.uv, true);
                #endif
                #if defined(UNITY_PROCEDURAL_INSTANCING_ENABLED)
                // No two are the same green.
                s.albedo *= lerp(lerp(half3(0.55, 0.55, 0.50), half3(0.82, 0.82, 0.80), _SpecColor.r), half3(1.00, 0.97, 0.88), own);
                #else // on a wall or a wagon
                s.albedo *= half3(0.72, 0.70, 0.64);
                #endif
                InputData d; InitializeInputData(i, s.normalTS, d); half y = d.normalWS.y;
                d.bakedGI = y > 0 ? lerp(_AirBeside.rgb, _AirAbove.rgb, y) : lerp(_AirBeside.rgb, _AirBelow.rgb, -y); d.shadowMask = half4(1, 1, 1, 1);
                URP_LIGHT_ACCUM4 c = UniversalFragmentBlinnPhong(d, s, false, false, true, false); c.rgb = ClampExposed(d.preExposureMultiplier * BlendDistanceFog(c.rgb, i.positionCS)); color = half4(c.rgb, 1);
                #ifdef _WRITE_RENDERING_LAYERS
                layers = EncodeMeshRenderingLayer();
                #endif
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode" = "ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma target 4.5
            #pragma editor_sync_compilation
            #pragma vertex V
            #pragma fragment ShadowPassFragment
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile_instancing
            #pragma instancing_options procedural:Planted
            #pragma skip_variants INSTANCING_ON
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            #define PLANTED_SHADOW 1
            #include "Leaves.hlsl"
            Varyings V(Attributes i PLANTED) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); return ShadowPassVertex(i); }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode" = "DepthOnly" } ZWrite On ColorMask R Cull [_Cull]
            HLSLPROGRAM
            #pragma target 4.5
            #pragma editor_sync_compilation
            #pragma vertex V
            #pragma fragment DepthOnlyFragment
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile_instancing
            #pragma instancing_options procedural:Planted
            #pragma skip_variants INSTANCING_ON
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            #include "Leaves.hlsl"
            Varyings V(Attributes i PLANTED) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.position = Windy(i.position); return DepthOnlyVertex(i); }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode" = "DepthNormals" } ZWrite On Cull [_Cull]
            HLSLPROGRAM
            #pragma target 4.5
            #pragma editor_sync_compilation
            #pragma vertex V
            #pragma fragment DepthNormalsFragment
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma multi_compile_instancing
            #pragma skip_variants INSTANCING_ON
            #pragma instancing_options procedural:Planted renderinglayer
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitDepthNormalsPass.hlsl"
            #include "Leaves.hlsl"
            Varyings V(Attributes i PLANTED) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); return DepthNormalsVertex(i); }
            ENDHLSL
        }
    }
}
