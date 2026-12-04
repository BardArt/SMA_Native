using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_WorldToLocal : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float4x4> worldToLocalMatrixs;

		public void Execute(int index, TransformAccess transform)
		{
			worldToLocalMatrixs[index] = transform.worldToLocalMatrix;
		}
	}
}
