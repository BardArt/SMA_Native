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

void GetSurfaceAndBuiltinData(FragInputs input, float3 viewWS, inout PositionInputs position,
    out SurfaceData surfaceData, out BuiltinData builtinData)
{
    GetLitSurfaceAndBuiltinData(input, viewWS, position, surfaceData, builtinData);
    surfaceData.baseColor *= input.color.rgb;
    builtinData.bakeDiffuseLighting *= input.color.rgb;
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

// Keep the layout in sync with GPUTools TessRenderParticle.
struct HairParticle
{
    float3 Position;
    float3 Velocity;
    float3 Tangent;
    float3 Color;
    float Interpolation;
    float3 PositionNoWave;
    float3 TangentNoWave;
};

struct HairGuide
{
    uint Index : TEXCOORD0;
};

struct HairPatch
{
    float Factors[2] : SV_TessFactor;
};

struct HairStrandPoint
{
    float4 PositionRWS : SV_Position;
    float3 NormalWS : NORMAL;
    float3 TangentWS : TANGENT;
    float3 OffsetWS : TEXCOORD0;
    float2 UV : TEXCOORD1;
    float3 Color : COLOR;
#if SHADERPASS == SHADERPASS_MOTION_VECTORS
    float3 VelocityWS : TEXCOORD2;
#endif
};

StructuredBuffer<float3> _Barycentrics;
StructuredBuffer<HairParticle> _Particles;
float4 _Size;
float4 _TessFactor;
float4 _Length;
float4 _LightCenter;
float _StandWidth;
float _TavoInitialThickCurveStart;
float _TavoInitialThickMinCurveValue;
float _TavoInitialCurvePower;
float _TavoEndCurvePower;
float _TavoDefaultStandWidth;
float _TavoNormalBlendEnd;
float _TavoWeightStaticNormal;
float _TavoWeightToFaceCamera;

HairGuide HairVertex(uint index : SV_VertexID)
{
    HairGuide guide;
    guide.Index = index;
    return guide;
}

HairPatch HairPatchFactors(InputPatch<HairGuide, 3> guides)
{
    HairPatch patch;
    patch.Factors[0] = _Size.x > 0 ? clamp(_TessFactor.x, 0, 64) : 0;
    patch.Factors[1] = clamp(_TessFactor.y, 0, 64);
    return patch;
}

[domain("isoline")]
[partitioning("integer")]
[outputtopology("line")]
[outputcontrolpoints(3)]
[patchconstantfunc("HairPatchFactors")]
HairGuide HairHull(InputPatch<HairGuide, 3> guides, uint index : SV_OutputControlPointID)
{
    return guides[index];
}

[domain("isoline")]
HairStrandPoint HairDomain(HairPatch patch, const OutputPatch<HairGuide, 3> guides, float2 uv : SV_DomainLocation)
{
    uint segments = (uint)patch.Factors[1];
    float3 weights = _Barycentrics[min((uint)(uv.y * 64), 63u)];
    float length = saturate(dot(_Length.xyz, weights));
    float distanceAlongGuide = uv.x * length * segments;
    uint segment = min((uint)distanceAlongGuide, segments - 1);
    HairParticle a = _Particles[guides[0].Index * segments + segment];
    HairParticle b = _Particles[guides[1].Index * segments + segment];
    HairParticle c = _Particles[guides[2].Index * segments + segment];
    float3 center = a.Position * weights.x + b.Position * weights.y + c.Position * weights.z;
    float3 tangent = a.TangentNoWave * weights.x + b.TangentNoWave * weights.y + c.TangentNoWave * weights.z;
    float3 color = a.Color * weights.x + b.Color * weights.y + c.Color * weights.z;
    float interpolation = saturate(a.Interpolation);
    center = lerp(center, a.Position, interpolation);
    tangent = SafeNormalize(lerp(tangent, a.TangentNoWave, interpolation));

    float3 positionRWS = GetCameraRelativePositionWS(center);
    float3 radial = SafeNormalize(center - _LightCenter.xyz);
    float3 view = GetWorldSpaceNormalizeViewDir(positionRWS);
    float3 facingSide = SafeNormalize(cross(tangent, view));
    float3 radialSide = SafeNormalize(cross(tangent, radial));
    float3 side = SafeNormalize(lerp(facingSide, radialSide, _TavoWeightStaticNormal));
    float3 normal = SafeNormalize(lerp(radial, cross(side, tangent), _TavoWeightToFaceCamera));
    normal = SafeNormalize(lerp(radial, normal, saturate(uv.x / max(_TavoNormalBlendEnd, 0.0001))));

    float root = saturate(uv.x / max(_TavoInitialThickCurveStart, 0.0001));
    float tip = saturate((uv.x - _TavoInitialThickCurveStart) / max(1 - _TavoInitialThickCurveStart, 0.0001));
    float rootWidth = lerp(_TavoInitialThickMinCurveValue, 1, 1 - pow(1 - root, _TavoInitialCurvePower));
    float tipWidth = 1 - pow(tip, _TavoEndCurvePower);
    float width = (_StandWidth > 0 ? _StandWidth : _TavoDefaultStandWidth) * rootWidth * tipWidth;

    HairStrandPoint strandPoint;
    strandPoint.PositionRWS = float4(positionRWS, 1);
    strandPoint.NormalWS = normal;
    strandPoint.TangentWS = tangent;
    strandPoint.OffsetWS = side * width;
    strandPoint.UV = float2(uv.y, 1 - uv.x);
    strandPoint.Color = lerp(color, a.Color, interpolation);
#if SHADERPASS == SHADERPASS_MOTION_VECTORS
    float3 velocity = a.Velocity * weights.x + b.Velocity * weights.y + c.Velocity * weights.z;
    strandPoint.VelocityWS = lerp(velocity, a.Velocity, interpolation);
#endif
    return strandPoint;
}

[maxvertexcount(4)]
void HairGeometry(line HairStrandPoint points[2], inout TriangleStream<PackedVaryingsToPS> stream)
{
    float width = _StandWidth > 0 ? _StandWidth : _TavoDefaultStandWidth;
    float2 textureOffset = float2(width / max(_TavoNormalBlendEnd, 0.0001), 0);
    [unroll]
    for (uint vertex = 0; vertex < 4; ++vertex)
    {
        HairStrandPoint strandPoint = points[vertex % 2];
        float side = vertex < 2 ? 1 : -1;
        VaryingsToPS output = (VaryingsToPS)0;
        output.vmesh.positionRWS = strandPoint.PositionRWS.xyz + side * strandPoint.OffsetWS;
        output.vmesh.positionCS = TransformWorldToHClip(output.vmesh.positionRWS);
        output.vmesh.normalWS = strandPoint.NormalWS;
        output.vmesh.tangentWS = float4(strandPoint.TangentWS, 1);
        output.vmesh.texCoord0 = strandPoint.UV + side * textureOffset;
        output.vmesh.color = float4(strandPoint.Color, 1);
    #if SHADERPASS == SHADERPASS_MOTION_VECTORS
        output.vpass.positionCS = mul(UNITY_MATRIX_UNJITTERED_VP, float4(output.vmesh.positionRWS, 1));
        output.vpass.previousPositionCS = mul(UNITY_MATRIX_PREV_VP, float4(output.vmesh.positionRWS - strandPoint.VelocityWS, 1));
    #endif
        stream.Append(PackVaryingsToPS(output));
    }
}
