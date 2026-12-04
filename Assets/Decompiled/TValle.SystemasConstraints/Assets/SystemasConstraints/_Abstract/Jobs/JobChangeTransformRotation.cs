using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobChangeTransformRotation : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<quaternion> rotaciones;

		public void Execute(int i, TransformAccess transform)
		{
			transform.rotation = rotaciones[i];
		}
	}
}
