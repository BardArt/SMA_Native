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

#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/ShaderPass/LitSharePass.hlsl"
#define GetSurfaceAndBuiltinData GetLitSurfaceAndBuiltinData
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/LitData.hlsl"
#undef GetSurfaceAndBuiltinData

float4 _RootColor;
float  _OmbreLength;
float4 _StrandMixColor;
float  _StrandColorVariation;
float  _StrandMixOpacity;
float  _FibreContrast;
float  _RootDarkening;
float  _TipLift;
float  _AOStrength;
float  _ColorStability;
float  _AlbedoGain;
float  _HairSheenFix;
float  _DualScatterWrap;
float  _HairColorRealism;

float4 _LightCenter;
float  _SoftStrands;
float  _SoftStrandPx;
float  _ShadowWidthScale;
float  _ShadowDitherStrength;
float  _HairLodFrac;
float  _InnerNormalWrap;
float  _TavoWeightStaticNormal;
float  _TavoWeightToFaceCamera;

float3 SafeNormHair(float3 v, float3 fallback)
{
    float lenSq = dot(v, v);
    return lenSq > 1e-12 ? v * rsqrt(lenSq) : fallback;
}

void GetSurfaceAndBuiltinData(FragInputs input, float3 viewWS, inout PositionInputs position,
    out SurfaceData surfaceData, out BuiltinData builtinData)
{
    // Capture custom strand attributes before LitData processes UV1.
    float strandSeed = saturate(input.texCoord1.x);
    float crossCoord = clamp(input.texCoord1.y, -1.0, 1.0);
    float along = 1.0 - saturate(input.texCoord0.y);

    GetLitSurfaceAndBuiltinData(input, viewWS, position, surfaceData, builtinData);

#if (SHADERPASS == SHADERPASS_SHADOWS)
    return;
#endif

    // Orthonormal vertex strand basis (T = along strand, B = across ribbon, N = ribbon normal).
    float3 T = SafeNormHair(input.tangentToWorld[0], float3(0.0, -1.0, 0.0));
    float3 B = SafeNormHair(input.tangentToWorld[1], float3(1.0, 0.0, 0.0));
    float3 N = SafeNormHair(input.tangentToWorld[2], float3(0.0, 1.0, 0.0));

    // Cylindrical cross-strand normal perturbation + cuticle angle shift (CMA 0.73 ps-073-0.asm:300-334).
    float nDotT = dot(surfaceData.normalWS, T);
    float nDotB = dot(surfaceData.normalWS, B);
    float nDotN = max(dot(surfaceData.normalWS, N), 0.25);

    float3 cylNormal = SafeNormHair(
        N * nDotN + B * (0.65 * nDotB + 0.26 * crossCoord) + T * (0.25 * nDotT),
        N);

    float sinCuticle, cosCuticle;
    sincos((strandSeed - 0.5) * 0.06 - 0.061, sinCuticle, cosCuticle);
    float3 hairN = SafeNormHair(cylNormal * cosCuticle - T * sinCuticle, N);
    float3 hairT = SafeNormHair(T - hairN * dot(T, hairN), T);

    surfaceData.normalWS = hairN;
    surfaceData.tangentWS = hairT;

    // Non-metallic hair PBR + anisotropy clamping + derivative Specular AA (ps-073-0.asm:335-376).
    surfaceData.metallic = 0.0;
    surfaceData.coatMask = min(surfaceData.coatMask, 0.04);
    if (_Anisotropy < -0.25)
    {
        surfaceData.anisotropy = clamp(_Anisotropy, -0.68, -0.60);
    }

    float3 h3 = frac(strandSeed * float3(31.7, 37.9, 53.3) + float3(0.13, 0.17, 0.41)) - 0.5;
    float4 h4 = frac(strandSeed * float4(67.1, 19.31, 13.7, 29.7) + float4(0.73, 0.07, 0.21, 0.53));
    float2 h2 = frac(strandSeed * float2(43.17, 71.9) + float2(0.37, 0.19));

    float sheenFix = saturate(_HairSheenFix);
    float dualScatter = saturate(_DualScatterWrap);
    float smoothMax = max(_SmoothnessRemapMax, 0.50);
    float normSmooth = saturate(surfaceData.perceptualSmoothness / smoothMax);
    float smoothGain = clamp(smoothMax * 1.219512, 0.65, 1.0);

    float sMin = 0.35 + 0.07 * sheenFix;
    float sMax = 0.46 + 0.10 * sheenFix;
    float sVal = lerp(sMin, sMax, normSmooth) * smoothGain + h3.x * 0.05;
    sVal *= (1.0 - 0.14 * along * along);

    float3 aaNormal = SafeNormHair(lerp(hairN, N, sheenFix), hairN);
    float3 dNdx = ddx_coarse(aaNormal);
    float3 dNdy = ddy_coarse(aaNormal);
    float nVar = min((dot(dNdx, dNdx) + dot(dNdy, dNdy)) * 0.44, 0.26);
    float rough = saturate(1.0 - sVal);
    float rough2 = rough * rough;
    float aaRough = pow(max(rough2 * rough2 + nVar, 1e-6), 0.25);
    surfaceData.perceptualSmoothness = saturate(1.0 - aaRough);

#if (SHADERPASS == SHADERPASS_GBUFFER) || (SHADERPASS == SHADERPASS_FORWARD)
    // CMA 0.73 hair albedo: fibre texture contrast, ombre root, multi-tone strand mix & stability (ps-073-0.asm:377-548).
    float3 prevBaseColor = surfaceData.baseColor;
    float3 baseDye = max(_BaseColor.rgb, 0.0);
    float realism = saturate(_HairColorRealism);

    // Extract normalized fibre texture luminance from _BaseColorMap (already multiplied into prevBaseColor).
    float3 texRgb = prevBaseColor / max(baseDye, 0.0001);
    float texLuma = dot(texRgb, float3(0.2126, 0.7152, 0.0722));
    if (realism > 0.0)
    {
        float3 validMask = step(0.02, baseDye) * float3(0.2126, 0.7152, 0.0722);
        float maskSum = dot(validMask, 1.0);
        if (maskSum > 0.0001)
        {
            float3 safeTex = prevBaseColor / max(baseDye, 0.02);
            float safeLuma = dot(safeTex, validMask) / maskSum;
            texLuma = lerp(texLuma, safeLuma, realism);
        }
    }

    float fContrast = _FibreContrast > 0.0001 ? _FibreContrast : 1.15;
    float fPow = pow(max(saturate(texLuma * 2.777778), 0.0001), fContrast);
    float fibreGain = (fPow * 0.74 - 0.44) * 0.72 + 1.0;

    // Ombre root-to-length blend.
    float rawOmbre = saturate(_OmbreLength);
    float ombreLen = rawOmbre * (1.0 + realism * h3.y * 0.36);
    float ombreT = rawOmbre > 0.0001 ? smoothstep(0.0, max(ombreLen, 0.0001), along) : 1.0;
    float3 dyedBase = lerp(_RootColor.rgb, baseDye, ombreT);

    // Multi-tone strand highlight streaks.
    float strandVar = saturate(_StrandColorVariation);
    float strandOp = saturate(_StrandMixOpacity);
    if (strandVar > 0.0001 && strandOp > 0.0001)
    {
        float mixStart = 1.0 - strandVar;
        float mixEnd = min(mixStart + 0.18, 1.0);
        float strandMask = smoothstep(mixStart, max(mixEnd, mixStart + 0.0001), strandSeed);
        float lenMask = smoothstep(0.03, max(ombreLen * 0.85, 0.16), along);
        float mixWeight = strandMask * lenMask * strandOp * (0.65 + 0.35 * h4.z);
        dyedBase = lerp(dyedBase, _StrandMixColor.rgb, mixWeight);
    }

    float albedoGain = _AlbedoGain > 0.0001 ? _AlbedoGain : 1.08;
    float3 hairColor = dyedBase * (albedoGain * fibreGain * (0.92 + 0.16 * h4.y));
    if (realism > 0.0)
    {
        float3 microShift = 1.0 + float3(0.09, -0.018, -0.09) * ((h4.w - 0.5) * realism);
        hairColor *= microShift;
    }

    // Root darkening & tip translucency lift.
    float rootDark = _RootDarkening > 0.0001 ? saturate(_RootDarkening) : 0.28;
    if (realism > 0.0)
    {
        rootDark *= (1.0 - 0.40 * realism * smoothstep(0.05, 0.25, rawOmbre));
    }
    float rootSpan = 0.14 * (1.0 + realism * h3.z * 0.40);
    hairColor *= lerp(1.0 - rootDark, 1.0, smoothstep(0.0, max(rootSpan, 0.0001), along));

    float tipLift = _TipLift > 0.0001 ? saturate(_TipLift) : 0.14;
    if (tipLift > 0.0001)
    {
        float tipStart = 0.72 + (h4.x - 0.5) * realism * 0.16;
        float tipMask = smoothstep(tipStart, 1.0, along);
        float3 lifted = lerp(hairColor, sqrt(max(hairColor, 0.0001)), 0.32) * (1.0 + 0.42 * tipLift);
        hairColor = lerp(hairColor, lifted, tipMask);
    }

    // Bright/blonde hair color stability protection.
    float colorStab = _ColorStability > 0.0001 ? saturate(_ColorStability) : 0.55;
    float baseLuma = dot(dyedBase, float3(0.2126, 0.7152, 0.0722));
    if (colorStab > 0.0001)
    {
        float curLuma = max(dot(hairColor, float3(0.2126, 0.7152, 0.0722)), 0.0001);
        float brightMask = smoothstep(0.15, 0.65, baseLuma) * colorStab;
        if (brightMask > 0.0001)
        {
            float targetLuma = max(curLuma, lerp(curLuma, baseLuma * (0.42 + 0.26 * brightMask), 0.65 * brightMask));
            float3 stableCol = (dyedBase / max(baseLuma, 0.0001)) * targetLuma;
            hairColor = lerp(hairColor, stableCol, 0.55 * brightMask);
        }
    }
    hairColor = max(hairColor, 0.0);

    // Hair AO & specular occlusion (ps-073-0.asm:520-546).
    float aoStrength = _AOStrength > 0.0001 ? saturate(_AOStrength) : 0.55;
    float effAoStrength = aoStrength * (1.0 - 0.35 * smoothstep(0.25, 0.80, saturate(baseLuma)));
    float aoFromMask = lerp(1.0, surfaceData.ambientOcclusion, effAoStrength);
    float rootAo = lerp(0.58 + 0.20 * realism, 1.0, smoothstep(0.0, max(0.12 * (1.0 + realism * h3.z * 0.40), 0.0001), along));
    surfaceData.ambientOcclusion = saturate(aoFromMask * rootAo);

    float perceptualRoughness = PerceptualSmoothnessToRoughness(surfaceData.perceptualSmoothness);
    float specOcc = GetSpecularOcclusionFromAmbientOcclusion(ClampNdotV(dot(hairN, viewWS)), surfaceData.ambientOcclusion, perceptualRoughness);
    surfaceData.specularOcclusion = specOcc * (0.74 + 0.16 * sheenFix);

    // Rescale HDRP's pre-multiplied bakeDiffuseLighting from raw baseColor to final hairColor.
    float3 colorRatio = hairColor / max(prevBaseColor, 0.0001);
    builtinData.bakeDiffuseLighting *= colorRatio;
    surfaceData.baseColor = hairColor;

    // CMA 0.73 Kajiya-Kay secondary sheen + backlit rim/transmission SH dual-scatter (ps-073-0.asm:549-698).
    float3 absBase = max(dyedBase, float3(0.035, 0.022, 0.016));
    float sinSec, cosSec;
    sincos((h2.x - 0.5) * 0.104 + 0.105, sinSec, cosSec);
    float3 secN = SafeNormHair(N * cosSec + T * sinSec, N);
    float3 secT = SafeNormHair(T - secN * dot(T, secN), T);

    float3 reflDir = reflect(-viewWS, secN);
    float3 sheenProbeDir = SafeNormHair(lerp(reflDir, secN, 0.35), secN);
    float3 sheenEnv = max(EvaluateAmbientProbe(sheenProbeDir), 0.0);

    float3 halfApprox = SafeNormHair(viewWS + secN * 0.35, viewWS);
    float tDotH = dot(secT, halfApprox);
    float sinTH = sqrt(max(1.0 - tDotH * tDotH, 0.0));
    float kajiyaLobe = pow(sinTH, 16.0);
    float ndv = saturate(dot(secN, viewWS));
    float sheenWeight = kajiyaLobe * pow(0.15 + 0.85 * ndv, 1.4) * (0.75 + 0.57 * h2.y);
    float alongSheenMask = smoothstep(0.0, 0.15, along) * smoothstep(1.0, 0.84, along);
    float3 secTint = pow(absBase, 1.22) * 1.10;
    float3 secondarySheen = sheenEnv * secTint * (sheenWeight * alongSheenMask * 0.26);

    // Grazing rim scatter through ambient probe.
    float3 rimDir = SafeNormHair(-viewWS + N * 0.35, -viewWS);
    float3 rimEnv = max(EvaluateAmbientProbe(rimDir), 0.0);
    float fresnelRim = pow(1.0 - min(abs(dot(N, viewWS)), 1.0), 2.5);
    float rimAlong = lerp(0.35, 1.0, smoothstep(0.0, 0.75, along));
    float3 rimTint = pow(absBase, 0.80);
    float3 rimGlow = rimEnv * rimTint * (fresnelRim * rimAlong * 0.18);

    float3 extraScatter = secondarySheen + rimGlow;

    // Dual-scatter backlit wrap (softens shadow terminator & adds plush hair volume).
    if (dualScatter > 0.0)
    {
        float3 wrapN = SafeNormHair(hairN + (N - hairN) * 0.45, hairN);
        float3 shFront = max(EvaluateAmbientProbe(wrapN), 0.0);
        float3 shBack = max(EvaluateAmbientProbe(-wrapN), 0.0);
        float3 shWrap = lerp(shBack, 0.5 * (shFront + shBack), 0.45);
        float3 transTint = pow(absBase, 1.35);
        float wrapAlong = lerp(0.55, 1.0, smoothstep(0.0, 0.25, along));
        extraScatter += shWrap * transTint * (wrapAlong * dualScatter * 0.30);
    }

    builtinData.bakeDiffuseLighting += extraScatter;
#endif
}

#if SHADERPASS == SHADERPASS_FORWARD
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassForward.hlsl"
#elif SHADERPASS == SHADERPASS_GBUFFER
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassGBuffer.hlsl"
#elif SHADERPASS == SHADERPASS_MOTION_VECTORS
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassMotionVectors.hlsl"
#else
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/ShaderPass/ShaderPassDepthOnly.hlsl"
#endif

// Keep in sync with HairSpineBake.compute and HairRender.cs.
struct HairSpineCore
{
    float3 PositionWS;
    float  HalfWidth;
    float3 TangentWS;
    float  Along;
};

struct HairSpineShade
{
    float3 NormalWS;
    float  StrandSeed;
    float  StrandUv;
    float  StrandLodWeight;
    float  Interp;
    float  IsStray;
};

StructuredBuffer<HairSpineCore>  _HairSpineCore;
StructuredBuffer<HairSpineShade> _HairSpineShade;
StructuredBuffer<float3>         _HairSpineVel;

PackedVaryingsToPS HairVertex(uint vertexID : SV_VertexID)
{
    uint spineIdx = vertexID >> 1u;
    float side = (vertexID & 1u) == 0u ? 1.0 : -1.0;

    HairSpineCore core = _HairSpineCore[spineIdx];
    HairSpineShade shade = _HairSpineShade[spineIdx];

    float3 posWS = core.PositionWS;
    float3 posRWS = GetCameraRelativePositionWS(posWS);
    float3 tangentWS = SafeNormHair(core.TangentWS, float3(0.0, -1.0, 0.0));
    float3 radialWS = SafeNormHair(posWS - _LightCenter.xyz, float3(0.0, 1.0, 0.0));

    float3 viewWS = GetWorldSpaceNormalizeViewDir(posRWS);
    float distToCam = length(posRWS);

    // Camera-facing & radial side vector blend (ds-073-0.asm:836-1005, 980-983, 1074-1081).
    float3 facingSide = SafeNormHair(cross(tangentWS, viewWS), SafeNormHair(cross(tangentWS, float3(0.0, 0.0, 1.0)), float3(1.0, 0.0, 0.0)));
    float3 radialSide = SafeNormHair(cross(tangentWS, radialWS), facingSide);
    radialSide *= dot(radialSide, facingSide) < 0.0 ? -1.0 : 1.0;
    float faceCamT = saturate(core.Along / max(_TavoWeightToFaceCamera, 0.0001));
    float faceCamWeight = faceCamT * faceCamT;
    float3 sideDir = SafeNormHair(lerp(radialSide, facingSide, faceCamWeight), facingSide);

    // Baked radial outward normal (ds-073-0.asm:888-995) + optional inner-normal camera wrap.
    float3 normalWS = SafeNormHair(shade.NormalWS, radialWS);
    float innerWrap = saturate(_InnerNormalWrap);
    if (innerWrap > 0.0)
    {
        float3 camPerp = SafeNormHair(viewWS - tangentWS * dot(viewWS, tangentWS), normalWS);
        float ndvWrap = smoothstep(0.32, -0.25, dot(normalWS, viewWS));
        normalWS = SafeNormHair(lerp(normalWS, camPerp, innerWrap * ndvWrap * 0.75), normalWS);
    }

    // Screen-space minimum pixel width clamping (ds-073-0.asm:1040-1073) — prevents sub-pixel see-through gaps!
    float halfWidth = core.HalfWidth;
#if SHADERPASS == SHADERPASS_SHADOWS
    halfWidth *= max(_ShadowWidthScale, 0.1);
#else
    float lodFrac = max(_HairLodFrac, 0.0001);
    float physHalfWidth = halfWidth / lodFrac;
    if (_SoftStrands > 0.5 && unity_OrthoParams.w < 0.5)
    {
        float projScale = max(abs(UNITY_MATRIX_P[1][1]) * _ScreenSize.y, 1.0);
        float pixelWorldSize = (2.0 * distToCam) / projScale;
        float minHalfWidth = 0.5 * clamp(_SoftStrandPx, 0.6, 2.0) * pixelWorldSize;
        halfWidth = max(physHalfWidth, minHalfWidth);
    }
    else
    {
        halfWidth = physHalfWidth;
    }
#endif

    // Per-strand randomized texture U slice matching CMA 0.73 gs-073-0.asm:69-85, 129-141.
    float uFrac = frac(shade.StrandSeed * 13.37 + shade.StrandUv);
    float uBase = uFrac * 0.88;
    float uCoord = uBase + (side > 0.0 ? 0.09 : 0.0);
    float vCoord = 1.0 - saturate(core.Along);

    float bitangentSign = dot(cross(normalWS, tangentWS), sideDir) >= 0.0 ? 1.0 : -1.0;

    VaryingsToPS output = (VaryingsToPS)0;
    output.vmesh.positionRWS = posRWS + side * sideDir * halfWidth;
    output.vmesh.positionCS = TransformWorldToHClip(output.vmesh.positionRWS);
    output.vmesh.normalWS = normalWS;
    output.vmesh.tangentWS = float4(tangentWS, bitangentSign);
    output.vmesh.texCoord0 = float2(uCoord, vCoord);
    output.vmesh.texCoord1 = float2(shade.StrandSeed, side);
    output.vmesh.color = float4(1.0, 1.0, 1.0, shade.StrandLodWeight);
#if SHADERPASS == SHADERPASS_MOTION_VECTORS
    float3 velWS = _HairSpineVel[spineIdx];
    output.vpass.positionCS = mul(UNITY_MATRIX_UNJITTERED_VP, float4(output.vmesh.positionRWS, 1.0));
    output.vpass.previousPositionCS = mul(UNITY_MATRIX_PREV_VP, float4(output.vmesh.positionRWS - velWS, 1.0));
#endif
    return PackVaryingsToPS(output);
}
