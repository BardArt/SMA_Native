using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobMaintainRatioBetweenTwoPoints : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float> ratios;

		[ReadOnly]
		public NativeArray<float3> target1Positions;

		[ReadOnly]
		public NativeArray<float3> target2Positions;

		[WriteOnly]
		public NativeArray<float3> maintainedPositions;

		public void Execute(int i)
		{
			float3 @float = target1Positions[i];
			float3 float2 = target2Positions[i] - @float;
			maintainedPositions[i] = @float + float2 * ratios[i];
		}
	}
}
