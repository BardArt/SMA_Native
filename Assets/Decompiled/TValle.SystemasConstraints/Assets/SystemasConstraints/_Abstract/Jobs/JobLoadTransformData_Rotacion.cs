using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_Rotacion : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<quaternion> rotaciones;

		public void Execute(int index, TransformAccess transform)
		{
			rotaciones[index] = transform.rotation;
		}
	}
}
