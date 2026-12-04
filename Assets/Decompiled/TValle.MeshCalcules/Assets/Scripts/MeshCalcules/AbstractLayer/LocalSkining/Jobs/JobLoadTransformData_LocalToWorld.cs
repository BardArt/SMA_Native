using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_LocalToWorld : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float4x4> localToWorldMatrixs;

		public void Execute(int index, TransformAccess transform)
		{
			localToWorldMatrixs[index] = transform.localToWorldMatrix;
		}
	}
}
