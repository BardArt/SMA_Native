using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Matrices
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobUpdateLocalToWorldMatrices_Changes : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float4x4> updatedLocalToWorldMatrices;

		public void Execute(int i, TransformAccess transform)
		{
			updatedLocalToWorldMatrices[i] = transform.localToWorldMatrix;
		}
	}
}
