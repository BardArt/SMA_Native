using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;

namespace Assets.TValle.SystemasConstraints.RunTime._Abstract.Jobs
{
	[BurstCompile]
	public struct JobChangeTransformWorldNoScale : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<Unity.Mathematics.float3>.ReadOnly posiciones;

		[ReadOnly]
		public NativeArray<Unity.Mathematics.quaternion>.ReadOnly rotaciones;

		public void Execute(int i, TransformAccess transform)
		{
			transform.position = posiciones[i];
			transform.rotation = rotaciones[i];
		}
	}
}
