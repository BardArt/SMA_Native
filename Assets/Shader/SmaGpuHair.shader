Shader "SMA/GPU Hair"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseColorMap("Base map", 2D) = "white" {}
        [Normal] _NormalMap("Normal map", 2D) = "bump" {}
        _NormalScale("Normal scale", Range(0, 2)) = 0.3333
        _MaskMap("Mask map", 2D) = "white" {}
        _SmoothnessRemapMin("Minimum smoothness", Range(0, 1)) = 0
        _SmoothnessRemapMax("Maximum smoothness", Range(0, 1)) = 0.82
        _Metallic("Metallic", Range(0, 1)) = 0
        _MetallicRemapMin("Minimum metallic", Range(0, 1)) = 0
        _MetallicRemapMax("Maximum metallic", Range(0, 1)) = 0
        _AORemapMin("Minimum ambient occlusion", Range(0, 1)) = 0
        _AORemapMax("Maximum ambient occlusion", Range(0, 1)) = 1
        _Anisotropy("Anisotropy", Range(-1, 1)) = -0.88
        _CoatMask("Coat mask", Range(0, 1)) = 0.04
        _SpecularAAScreenSpaceVariance("Specular AA variance", Range(0, 1)) = 0.1
        _SpecularAAThreshold("Specular AA threshold", Range(0, 1)) = 0.2

        // CMA 0.73 Strand Density, Width & Screen-Space Coverage
        _DetailMul("Strand count multiplier", Range(0.5, 16)) = 9.2
        _DensityMul("Segment count multiplier", Range(0.5, 12)) = 1.6
        _WidthScale("Strand width scale", Range(0.1, 2)) = 0.28
        _SoftStrands("Screen-space min pixel width", Range(0, 1)) = 1.0
        _SoftStrandPx("Minimum strand width (px)", Range(0.5, 2)) = 1.0
        _ShadowWidthScale("Shadow strand width scale", Range(0.1, 2)) = 0.65
        _ShadowDitherStrength("Shadow dither strength", Range(0, 1)) = 0.55
        _LodFullPx("Distance LOD full px (0 = off)", Float) = 0
        _LodMinFrac("Distance LOD min fraction", Range(0.1, 1)) = 0.35
        _SegLodMin("Distance LOD min segments", Float) = 0

        // CMA 0.73 3D Volume, Clumping, Fuzz & Organic Motion
        _Volume("Surface volume lofting", Float) = 0.0018
        _EdgeFuzz("3D edge fuzz", Float) = 0.012
        _OrganicBend("Organic 3D bend", Float) = 0.0022
        _StrandWave("Strand frizz wave amplitude", Float) = 0
        _StrandFrizzFreq("Strand frizz frequency", Float) = 2.5
        _StrandFrizzRoot("Strand frizz root ramp", Range(0.01, 1)) = 0.18
        _SplitMaxSpread("Max part split spread", Float) = 0.02
        _EvenRoots("Even root distribution", Range(0, 1)) = 1.0
        _NaturalTips("Natural tips & clump tips", Range(0, 1)) = 1.0
        _ClumpAmount("Clump amount", Range(0, 1)) = 0.45
        _ClumpCount("Clumps per guide triangle", Range(1, 8)) = 5
        _LengthJitter("Strand length variation", Range(0, 1)) = 0.12
        _StrayAmount("Stray strand fraction", Range(0, 1)) = 0.05
        _StrayPush("Stray strand displacement", Float) = 0.012
        _RimNormalsUp("Rim upward normal lift", Range(0, 1)) = 1.0
        _InnerNormalWrap("Inner normal camera wrap", Range(0, 1)) = 0.0
        _HairUseClumpLut("Use precomputed clump LUT", Range(0, 1)) = 1.0

        // CMA 0.73 Color, Ombre, Multi-Tone Strands & Dual-Scatter Shading
        _RootColor("Ombre root color", Color) = (0.3585, 0.1802, 0.0795, 1)
        _OmbreLength("Ombre root length", Range(0, 1)) = 0.313
        _StrandMixColor("Strand highlight mix color", Color) = (0.85, 0.62, 0.38, 1)
        _StrandColorVariation("Strand highlight fraction", Range(0, 1)) = 0.35
        _StrandMixOpacity("Strand highlight opacity", Range(0, 1)) = 0.70
        _FibreContrast("Fibre texture contrast", Range(0.2, 3)) = 1.18
        _RootDarkening("Root darkening", Range(0, 1)) = 0.28
        _TipLift("Tip brightness", Range(0, 1)) = 0.14
        _AOStrength("Hair AO strength", Range(0, 1)) = 0.55
        _ColorStability("Bright color stability", Range(0, 1)) = 0.55
        _AlbedoGain("Albedo gain", Float) = 1.08
        _HairSheenFix("Specular AA & sheen fix", Range(0, 1)) = 1.0
        _DualScatterWrap("Dual-scatter sheen & rim wrap", Range(0, 1)) = 1.0
        _HairColorRealism("Per-strand color realism", Range(0, 1)) = 1.0

        // Thickness & Normal Profile
        _TavoInitialThickCurveStart("Root thickness ramp", Range(0, 1)) = 0.33
        _TavoInitialThickMinCurveValue("Minimum root thickness", Range(0, 1)) = 0.48
        _TavoInitialCurvePower("Root thickness power", Float) = 4
        _TavoEndCurvePower("Tip thickness power", Float) = 6
        _TavoDefaultStandWidth("Default strand width", Float) = 0.0008
        _TavoNormalBlendEnd("Root normal blend length", Range(0, 1)) = 0.1
        _TavoWeightStaticNormal("Radial normal weight", Range(0, 1)) = 0.99
        _TavoWeightToFaceCamera("Camera-facing normal weight", Range(0, 1)) = 0.2

        [HideInInspector] _LightCenter("Hair center", Vector) = (0, 0, 0, 0)
        [HideInInspector] _TessFactor("Tessellation factors", Vector) = (0, 0, 0, 0)
        [HideInInspector] _StandWidth("Strand width", Float) = 0
        [HideInInspector] _WavinessAxis("Waviness axis", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Length("Guide lengths", Vector) = (1, 1, 0.98, 0)
        [HideInInspector] _Size("Guide count and size", Vector) = (0, 0, 0, 0)
        [HideInInspector] _HairLodFrac("Runtime LOD fraction", Float) = 1
        [HideInInspector] _DoubleSidedConstants("Double sided normals", Vector) = (1, 1, -1, 0)
        [HideInInspector] _UVMappingMask("Base UV channel", Vector) = (1, 0, 0, 0)
        [HideInInspector] _AlphaRemapMin("Minimum alpha", Float) = 0
        [HideInInspector] _AlphaRemapMax("Maximum alpha", Float) = 1
        [HideInInspector] _EmissiveColor("Emission", Color) = (0, 0, 0, 1)
        [HideInInspector] _EmissiveExposureWeight("Emission exposure weight", Float) = 1
        [HideInInspector] _StencilRef("Forward stencil reference", Int) = 0
        [HideInInspector] _StencilWriteMask("Forward stencil mask", Int) = 6
        [HideInInspector] _StencilRefDepth("Depth stencil reference", Int) = 8
        [HideInInspector] _StencilWriteMaskDepth("Depth stencil mask", Int) = 9
        [HideInInspector] _StencilRefGBuffer("GBuffer stencil reference", Int) = 10
        [HideInInspector] _StencilWriteMaskGBuffer("GBuffer stencil mask", Int) = 15
        [HideInInspector] _StencilRefMV("Motion vector stencil reference", Int) = 40
        [HideInInspector] _StencilWriteMaskMV("Motion vector stencil mask", Int) = 41
    }

    HLSLINCLUDE
    #pragma target 5.0
    #pragma only_renderers d3d11 vulkan
    #pragma vertex HairVertex
    #pragma fragment Frag

    #define _DOUBLESIDED_ON
    #define _NORMALMAP
    #define _NORMALMAP_TANGENT_SPACE
    #define _MASKMAP
    #define _MATERIAL_FEATURE_ANISOTROPY
    #define _MATERIAL_FEATURE_CLEAR_COAT
    #define _ENABLE_GEOMETRIC_SPECULAR_AA
    #define _DEFERRED_CAPABLE_MATERIAL
    #define _DISABLE_DECALS

    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPass.cs.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/FragInputs.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/LitProperties.hlsl"
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "HDLitShader" }
        Cull Off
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
            #include "SmaGpuHairPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #define SHADERPASS SHADERPASS_SHADOWS
            #include "SmaGpuHairPass.hlsl"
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
            #include "SmaGpuHairPass.hlsl"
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
            #include "SmaGpuHairPass.hlsl"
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
            #include "SmaGpuHairPass.hlsl"
            ENDHLSL
        }
    }
}
