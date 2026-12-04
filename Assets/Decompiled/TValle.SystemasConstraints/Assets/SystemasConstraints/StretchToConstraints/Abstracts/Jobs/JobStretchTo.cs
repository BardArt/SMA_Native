using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobStretchTo : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> forwardAxis;

		[ReadOnly]
		public NativeArray<float3> upwardsAxis;

		[ReadOnly]
		public NativeArray<float2> volumenVariations;

		[ReadOnly]
		public NativeArray<float2> maxScales;

		[ReadOnly]
		public NativeArray<float3> userScales;

		[ReadOnly]
		public NativeArray<float2> minZScales;

		[ReadOnly]
		public NativeArray<float3> initialsScalesFromParents;

		[ReadOnly]
		public NativeArray<float> restLengths;

		[ReadOnly]
		public NativeArray<float3> targetPositions;

		[ReadOnly]
		public NativeArray<float3> constriantPositions;

		[ReadOnly]
		public NativeArray<float4x4> constraintsParentsWorldToLocal;

		[WriteOnly]
		public NativeArray<float3> stretched;

		[WriteOnly]
		public NativeArray<float3> stretchedVariated;

		public void Execute(int i)
		{
			float2 minZScale = minZScales[i];
			float2 @float = maxScales[i];
			float3 userScale = userScales[i];
			float2 volumenVariation = volumenVariations[i];
			float3 initialScaleFromParent = initialsScalesFromParents[i];
			float num = restLengths[i];
			float4x4 a = constraintsParentsWorldToLocal[i];
			float3 b = targetPositions[i];
			float3 b2 = constriantPositions[i];
			float3 boneForward = forwardAxis[i];
			float3 boneUp = upwardsAxis[i];
			float3 constraintLocalPosition = math.transform(a, b2);
			float3 targetLocalPosition = math.transform(a, b);
			float zScale = GetCurrentLength(ref targetLocalPosition, ref constraintLocalPosition) * initialScaleFromParent.z / num;
			GetVariation(ref @float, minZScale, ref volumenVariation, ref initialScaleFromParent, ref userScale, zScale, out var scaleNorVariate, out var scaleVariate);
			scaleVariate = SetScale(ref scaleVariate, boneForward, boneUp);
			stretched[i] = scaleNorVariate;
			stretchedVariated[i] = scaleVariate;
		}

		private static float GetCurrentLength(ref float3 targetLocalPosition, ref float3 constraintLocalPosition)
		{
			return math.length(targetLocalPosition - constraintLocalPosition);
		}

		private static float3 SetScale(ref float3 scaleVariate, float3 boneForward, float3 boneUp)
		{
			return Abs(math.rotate(math.inverse(quaternion.LookRotation(boneForward, boneUp)), scaleVariate));
		}

		public static float3 Abs(float3 vec)
		{
			return new float3(math.abs(vec.x), math.abs(vec.y), math.abs(vec.z));
		}

		private static void GetVariation(ref float2 maxScales, float2 minZScale, ref float2 volumenVariation, ref float3 initialScaleFromParent, ref float3 userScale, float zScale, out float3 scaleNorVariate, out float3 scaleVariate)
		{
			float x = zScale / initialScaleFromParent.z;
			float num = math.max(0f, math.sqrt(x));
			scaleNorVariate = new float3(0f, 0f, zScale);
			scaleNorVariate = LimitarMaximos(ref initialScaleFromParent, ref maxScales, num, scaleNorVariate);
			float s = ((num <= 1f) ? math.abs(volumenVariation.x) : math.abs(volumenVariation.y));
			float num2 = math.max(0.0001f, math.lerp(initialScaleFromParent.x, scaleNorVariate.x, s));
			float num3 = math.max(0.0001f, math.lerp(initialScaleFromParent.y, scaleNorVariate.y, s));
			float num4 = math.clamp(zScale, minZScale.x, minZScale.y);
			scaleVariate = new float3(num2 * userScale.x, num3 * userScale.y, num4 * userScale.z);
		}

		private static float3 LimitarMaximos(ref float3 initialScaleFromParent, ref float2 maxScales, float divisor, float3 scale)
		{
			scale.x = ((divisor == 0f) ? maxScales.x : (initialScaleFromParent.x / divisor));
			scale.y = ((divisor == 0f) ? maxScales.y : (initialScaleFromParent.y / divisor));
			return LimitarMaximos(ref maxScales, scale);
		}

		private static float3 LimitarMaximos(ref float2 maxScales, float3 scale)
		{
			return new float3(math.min(scale.x, maxScales.x), math.min(scale.y, maxScales.y), scale.z);
		}
	}
}
