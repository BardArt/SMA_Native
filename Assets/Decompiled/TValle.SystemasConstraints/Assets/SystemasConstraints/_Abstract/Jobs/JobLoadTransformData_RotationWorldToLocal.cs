using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_RotationWorldToLocal : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<quaternion> rotations;

		[WriteOnly]
		public NativeArray<float4x4> worldToLocals;

		public void Execute(int index, TransformAccess transform)
		{
			rotations[index] = transform.rotation;
			worldToLocals[index] = transform.worldToLocalMatrix;
		}
	}
}
