using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobLimitAxisRotation : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float> degrees;

		[ReadOnly]
		public NativeArray<quaternion> currentRotations;

		[ReadOnly]
		public NativeArray<quaternion> dampedRotations;

		[WriteOnly]
		public NativeArray<quaternion> limited;

		public void Execute(int i)
		{
			limited[i] = RotateTowards(dampedRotations[i], currentRotations[i], degrees[i]);
		}

		private static quaternion RotateTowards(quaternion from, quaternion to, float maxDegreesDelta)
		{
			float num = Angle(from, to);
			if (num == 0f)
			{
				return to;
			}
			return math.slerp(from, to, math.min(1f, maxDegreesDelta / num));
		}

		private static float Angle(quaternion a, quaternion b)
		{
			float num = math.dot(a, b);
			if (IsEqualUsingDot(num))
			{
				return 0f;
			}
			return math.acos(math.min(math.abs(num), 1f)) * 2f * 57.29578f;
		}

		private static bool IsEqualUsingDot(float dot)
		{
			return dot > 0.999999f;
		}
	}
}
