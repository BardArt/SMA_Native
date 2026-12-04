using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Matrices
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobUpdateBoneDeformMatrices : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<float4x4> allBindPoses;

		[WriteOnly]
		public NativeArray<float4x4> updatedLocalToWorldMatrices;

		[WriteOnly]
		public NativeArray<float4x4> updatedDeformMatrices;

		public void Execute(int i, TransformAccess transform)
		{
			Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			updatedLocalToWorldMatrices[i] = localToWorldMatrix;
			updatedDeformMatrices[i] = math.mul(localToWorldMatrix, allBindPoses[i]);
		}
	}
}
