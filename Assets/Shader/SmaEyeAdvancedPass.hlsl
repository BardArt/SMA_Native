#define _DEFERRED_CAPABLE_MATERIAL
#define _DISABLE_DECALS

#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPass.cs.hlsl"
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/FragInputs.hlsl"
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Material.hlsl"

#if SHADERPASS == SHADERPASS_FORWARD
    #ifndef SHADER_STAGE_FRAGMENT
        #define SHADOW_LOW
        #define USE_FPTL_LIGHTLIST
    #endif
    #define HAS_LIGHTLOOP
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/Lighting/Lighting.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/Lighting/LightLoop/LightLoopDef.hlsl"
#endif

#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/Lit.hlsl"

#if SHADERPASS == SHADERPASS_FORWARD
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/Lighting/LightLoop/LightLoop.hlsl"
#endif

#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/BuiltinUtilities.hlsl"
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/ShaderPass/LitSharePass.hlsl"

CBUFFER_START(UnityPerMaterial)
    float4 _scleraColor;
    float4 _irisColor;
    float4 _illumColor;
    float4 _limbalColor;
    float _pupilSize;
    float _irisSize;
    float _parallax;
    float _scleraSize;
    float _limbus;
    float _specsize;
    float _smoothness;
    float _reflectTerm;
    float _brightShift;
    float _scleraShadowAmt;
    float _irisShadowAmt;
CBUFFER_END

TEXTURE2D(_IrisColorTex);
SAMPLER(sampler_IrisColorTex);
TEXTURE2D(_IrisTex);
SAMPLER(sampler_IrisTex);
TEXTURE2D(_CorneaBump);
SAMPLER(sampler_CorneaBump);
TEXTURE2D(_EyeBump);
SAMPLER(sampler_EyeBump);
TEXTURE2D(_MainTex);
SAMPLER(sampler_MainTex);
TEXTURE2D(_ShadeScleraTex);
SAMPLER(sampler_ShadeScleraTex);
TEXTURE2D(_ShadeIrisTex);
SAMPLER(sampler_ShadeIrisTex);

void GetSurfaceAndBuiltinData(FragInputs input, float3 viewWS, inout PositionInputs position,
    out SurfaceData surfaceData, out BuiltinData builtinData)
{
    ZERO_INITIALIZE(SurfaceData, surfaceData);
    surfaceData.geomNormalWS = SafeNormalize(input.tangentToWorld[2]);
    surfaceData.normalWS = surfaceData.geomNormalWS;

#if SHADERPASS == SHADERPASS_GBUFFER || SHADERPASS == SHADERPASS_FORWARD
    float2 uv = input.texCoord0.xy;
    float2 uvCentered = uv - 0.5;
    float2 irisUV = uvCentered * (0.6 * _irisSize) + 0.5;
    float dilation = lerp(0.5 - 0.036 * _irisSize, 1.2 - 0.054 * _irisSize, _pupilSize);
    float2 pupilUV = lerp(uvCentered * 0.75 + 0.5, uvCentered * dilation + 0.5, uv);
    float4 irisMask = SAMPLE_TEXTURE2D(_IrisTex, sampler_IrisTex, irisUV);
    float irisDepth = SAMPLE_TEXTURE2D(_IrisTex, sampler_IrisTex, pupilUV).b;
    float dilationMask = 1 - SAMPLE_TEXTURE2D(_IrisTex, sampler_IrisTex, uv).b;

    // The original iris texture uses the repeat seam around its center.
    float2 irisColorUV = (irisUV - 0.5) * (dilation * dilationMask) - irisUV;
    float3 viewTS = -SafeNormalize(TransformWorldToTangent(viewWS, input.tangentToWorld));
    viewTS.xz = clamp(viewTS.xz, -0.75, 0.75);
    viewTS = SafeNormalize(viewTS);
    float depth = viewTS.z + 0.42;
    depth = depth < 0 ? min(depth, -0.0001) : max(depth, 0.0001);
    float2 refraction = viewTS.xy * ((irisDepth - 0.5) * 2 * _parallax * irisMask.g * irisMask.g / depth);
    float2 refractedUV = (irisColorUV - clamp(refraction, -0.1, 0.1)) * float2(1, -1);

    float2 scleraUV = uvCentered * _scleraSize + 0.5;
    float4 sclera = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, scleraUV);
    float irisCoverage = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uvCentered * _irisSize + 0.5).a;
    float scleraShadow = SAMPLE_TEXTURE2D(_ShadeScleraTex, sampler_ShadeScleraTex, uv).r;
    float irisShadow = SAMPLE_TEXTURE2D(_ShadeIrisTex, sampler_ShadeIrisTex, refractedUV).r;
    float irisAmbientShadow = SAMPLE_TEXTURE2D(_ShadeIrisTex, sampler_ShadeIrisTex, uv).r;
    float3 iris = SAMPLE_TEXTURE2D(_IrisColorTex, sampler_IrisColorTex, refractedUV).rgb * _irisColor.rgb;
    iris *= lerp(1, irisShadow, _irisShadowAmt) * lerp(1, irisAmbientShadow, _irisShadowAmt * 0.25);
    float3 scleraColor = sclera.rgb * _scleraColor.rgb * (1 - _scleraShadowAmt * scleraShadow);

    float3 scleraNormal = UnpackNormal(SAMPLE_TEXTURE2D(_EyeBump, sampler_EyeBump, scleraUV));
    float3 corneaNormal = UnpackNormal(SAMPLE_TEXTURE2D(_CorneaBump, sampler_CorneaBump, irisUV));
    float limbalMask = SAMPLE_TEXTURE2D(_IrisColorTex, sampler_IrisColorTex, irisColorUV).a;
    float limbalFacing = saturate(dot(scleraNormal, TransformWorldToObjectDir(viewWS)));
    float limbalBlend = saturate(limbalMask * limbalFacing * irisMask.a * (2 - irisMask.a));
    float3 limbalTint = lerp(1, abs(1 - _limbalColor.rgb), _limbalColor.a);
    float3 irisAttenuation = max(1 - limbalBlend * (1 + 10 * _limbus * limbalTint), 0);

    surfaceData.materialFeatures = MATERIALFEATUREFLAGS_LIT_STANDARD | MATERIALFEATUREFLAGS_LIT_SPECULAR_COLOR;
    surfaceData.baseColor = saturate(lerp(scleraColor, iris * irisAttenuation, irisCoverage) * _brightShift);
    surfaceData.normalWS = TransformTangentToWorld(lerp(scleraNormal, corneaNormal, irisMask.g), input.tangentToWorld, true);
    surfaceData.tangentWS = SafeNormalize(input.tangentToWorld[0]);
    surfaceData.perceptualSmoothness = saturate(lerp(_smoothness * (0.9333 + 0.1867 * irisMask.a), _specsize, irisMask.a));
    surfaceData.specularColor = _reflectTerm * (0.4 + 1.2 * irisMask.a);
    surfaceData.specularOcclusion = 1;
    surfaceData.ambientOcclusion = 1;

    InitBuiltinData(position, 1, surfaceData.normalWS, -surfaceData.geomNormalWS, input.texCoord1, input.texCoord2, builtinData);
    float shadowFill = max(0, 0.03 * GetInverseCurrentExposureMultiplier() - Luminance(builtinData.bakeDiffuseLighting));
    builtinData.emissiveColor = lerp(scleraColor, iris, irisCoverage) * irisCoverage * _illumColor.rgb + surfaceData.baseColor * shadowFill;
    PostInitBuiltinData(viewWS, position, surfaceData, builtinData);
#else
    ZERO_BUILTIN_INITIALIZE(builtinData);
    builtinData.opacity = 1;
    surfaceData.perceptualSmoothness = _smoothness;
#endif
}

#if SHADERPASS == SHADERPASS_GBUFFER
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassGBuffer.hlsl"
#elif SHADERPASS == SHADERPASS_FORWARD
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassForward.hlsl"
#elif SHADERPASS == SHADERPASS_MOTION_VECTORS
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassMotionVectors.hlsl"
#else
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassDepthOnly.hlsl"
#endif
