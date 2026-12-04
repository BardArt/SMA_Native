using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobChangeTransformLocalScale : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<float3> localScales;

		public void Execute(int i, TransformAccess transform)
		{
			transform.localScale = localScales[i];
		}
	}
}
