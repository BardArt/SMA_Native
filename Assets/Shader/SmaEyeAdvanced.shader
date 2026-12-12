Shader "SMA/Eye Advanced"
{
    Properties
    {
        _scleraColor("Sclera color", Color) = (0.96, 0.952, 0.952, 1)
        _irisColor("Iris color", Color) = (0.8, 0.9, 1, 1)
        [HDR] _illumColor("Iris emission", Color) = (0.0824, 0.0392, 0, 0)
        _limbalColor("Limbal ring color", Color) = (0, 0, 0, 0)
        _pupilSize("Pupil dilation", Range(0, 1)) = 0.5
        _irisSize("Iris UV scale", Float) = 2.3
        _parallax("Iris parallax", Range(0, 0.1)) = 0.05
        _scleraSize("Sclera UV scale", Float) = 0.95
        _limbus("Limbal ring", Range(0, 2)) = 0.66
        _specsize("Cornea smoothness", Range(0, 1)) = 0.9
        _smoothness("Eye smoothness", Range(0, 1)) = 0.926
        _reflectTerm("Reflectance", Range(0, 1)) = 0.0333
        _brightShift("Brightness", Float) = 1
        _scleraShadowAmt("Sclera shadow", Range(0, 1)) = 0.3333
        _irisShadowAmt("Iris shadow", Range(0, 1)) = 0.3333
        [NoScaleOffset] _IrisColorTex("Iris color map", 2D) = "white" {}
        [NoScaleOffset] _IrisTex("Iris mask and depth", 2D) = "black" {}
        [NoScaleOffset][Normal] _CorneaBump("Cornea normal map", 2D) = "bump" {}
        [NoScaleOffset][Normal] _EyeBump("Sclera normal map", 2D) = "bump" {}
        [HideInInspector][Normal] _IrisBump("Iris normal map", 2D) = "bump" {}
        [NoScaleOffset] _MainTex("Sclera color map", 2D) = "white" {}
        [NoScaleOffset] _ShadeScleraTex("Sclera shadow map", 2D) = "black" {}
        [NoScaleOffset] _ShadeIrisTex("Iris shadow map", 2D) = "white" {}
        [HideInInspector] _StencilRef("Forward stencil reference", Int) = 0
        [HideInInspector] _StencilWriteMask("Forward stencil mask", Int) = 6
        [HideInInspector] _StencilRefDepth("Depth stencil reference", Int) = 8
        [HideInInspector] _StencilWriteMaskDepth("Depth stencil mask", Int) = 9
        [HideInInspector] _StencilRefGBuffer("GBuffer stencil reference", Int) = 10
        [HideInInspector] _StencilWriteMaskGBuffer("GBuffer stencil mask", Int) = 15
        [HideInInspector] _StencilRefMV("Motion stencil reference", Int) = 40
        [HideInInspector] _StencilWriteMaskMV("Motion stencil mask", Int) = 41
    }

    HLSLINCLUDE
    #pragma target 4.5
    #pragma vertex Vert
    #pragma fragment Frag
    #pragma multi_compile_instancing
    #pragma instancing_options renderinglayer
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "HDLitShader" "Queue" = "AlphaTest" }
        Cull Back
        ZWrite On

        Pass
        {
            Name "GBuffer"
            Tags { "LightMode" = "GBuffer" }
            Stencil
            {
                Ref [_StencilRefGBuffer]
                WriteMask [_StencilWriteMaskGBuffer]
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma multi_compile_fragment _ RENDERING_LAYERS
            #pragma multi_compile_fragment _ SHADOWS_SHADOWMASK
            #pragma multi_compile_fragment PROBE_VOLUMES_OFF PROBE_VOLUMES_L1 PROBE_VOLUMES_L2
            #define SHADERPASS SHADERPASS_GBUFFER
            #include "SmaEyeAdvancedPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #define SHADERPASS SHADERPASS_SHADOWS
            #include "SmaEyeAdvancedPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            Stencil
            {
                Ref [_StencilRefDepth]
                WriteMask [_StencilWriteMaskDepth]
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma multi_compile_fragment _ WRITE_NORMAL_BUFFER
            #pragma multi_compile_fragment _ WRITE_MSAA_DEPTH
            #define SHADERPASS SHADERPASS_DEPTH_ONLY
            #include "SmaEyeAdvancedPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "MotionVectors"
            Tags { "LightMode" = "MotionVectors" }
            Stencil
            {
                Ref [_StencilRefMV]
                WriteMask [_StencilWriteMaskMV]
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma multi_compile_fragment _ WRITE_NORMAL_BUFFER
            #pragma multi_compile_fragment _ WRITE_MSAA_DEPTH
            #pragma multi_compile_fragment _ WRITE_DECAL_BUFFER
            #define SHADERPASS SHADERPASS_MOTION_VECTORS
            #include "SmaEyeAdvancedPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "Forward" }
            Stencil
            {
                Ref [_StencilRef]
                WriteMask [_StencilWriteMask]
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma multi_compile_fragment _ SHADOWS_SHADOWMASK
            #pragma multi_compile_fragment PROBE_VOLUMES_OFF PROBE_VOLUMES_L1 PROBE_VOLUMES_L2
            #pragma multi_compile_fragment SCREEN_SPACE_SHADOWS_OFF SCREEN_SPACE_SHADOWS_ON
            #pragma multi_compile_fragment PUNCTUAL_SHADOW_LOW PUNCTUAL_SHADOW_MEDIUM PUNCTUAL_SHADOW_HIGH
            #pragma multi_compile_fragment DIRECTIONAL_SHADOW_LOW DIRECTIONAL_SHADOW_MEDIUM DIRECTIONAL_SHADOW_HIGH
            #pragma multi_compile_fragment AREA_SHADOW_MEDIUM AREA_SHADOW_HIGH
            #pragma multi_compile_fragment USE_FPTL_LIGHTLIST USE_CLUSTERED_LIGHTLIST
            #define SHADERPASS SHADERPASS_FORWARD
            #include "SmaEyeAdvancedPass.hlsl"
            ENDHLSL
        }
    }
}
