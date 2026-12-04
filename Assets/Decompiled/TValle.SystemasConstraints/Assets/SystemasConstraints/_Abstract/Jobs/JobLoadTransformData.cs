using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float3> posiciones;

		[WriteOnly]
		public NativeArray<quaternion> rotations;

		[WriteOnly]
		public NativeArray<float3> localScales;

		public void Execute(int index, TransformAccess transform)
		{
			posiciones[index] = transform.position;
			rotations[index] = transform.rotation;
			localScales[index] = transform.localScale;
		}
	}
}
