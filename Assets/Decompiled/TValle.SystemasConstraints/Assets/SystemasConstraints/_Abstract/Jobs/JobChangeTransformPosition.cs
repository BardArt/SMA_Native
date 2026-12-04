using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobChangeTransformPosition : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<float3> posiciones;

		public void Execute(int i, TransformAccess transform)
		{
			transform.position = posiciones[i];
		}
	}
}
