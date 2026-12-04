using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_Position : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float3> posiciones;

		public void Execute(int index, TransformAccess transform)
		{
			posiciones[index] = transform.position;
		}
	}
}
