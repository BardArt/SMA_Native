using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_WorldToLocal : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float4x4> worldToLocals;

		public void Execute(int index, TransformAccess transform)
		{
			worldToLocals[index] = transform.worldToLocalMatrix;
		}
	}
}
