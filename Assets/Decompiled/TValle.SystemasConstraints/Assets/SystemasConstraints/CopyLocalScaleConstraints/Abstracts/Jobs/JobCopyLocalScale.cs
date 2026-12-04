using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCopyLocalScale : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<bool3> uses;

		[ReadOnly]
		public NativeArray<float3> targetLocalScales;

		[ReadOnly]
		public NativeArray<float3> constraintLocalScales;

		[WriteOnly]
		public NativeArray<float3> copiedLocalScales;

		public void Execute(int i)
		{
			float3 @float = targetLocalScales[i];
			float3 float2 = constraintLocalScales[i];
			bool3 @bool = uses[i];
			float3 value = new float3
			{
				x = (@bool.x ? @float.x : float2.x),
				y = (@bool.y ? @float.y : float2.y),
				z = (@bool.z ? @float.z : float2.z)
			};
			copiedLocalScales[i] = value;
		}
	}
}
