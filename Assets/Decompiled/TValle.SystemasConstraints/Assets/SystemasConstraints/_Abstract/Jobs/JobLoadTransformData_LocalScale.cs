using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_LocalScale : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float3> localScales;

		public void Execute(int index, TransformAccess transform)
		{
			localScales[index] = transform.localScale;
		}
	}
}
