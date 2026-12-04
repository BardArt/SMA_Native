using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_LocalToWorld : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float4x4> localToWorlds;

		public void Execute(int index, TransformAccess transform)
		{
			localToWorlds[index] = transform.localToWorldMatrix;
		}
	}
}
