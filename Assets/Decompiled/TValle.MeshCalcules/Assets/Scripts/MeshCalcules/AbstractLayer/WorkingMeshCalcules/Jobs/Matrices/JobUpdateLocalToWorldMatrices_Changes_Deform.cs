using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Matrices
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobUpdateLocalToWorldMatrices_Changes_Deform : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeHashMap<int, int> rendererIndexToDeformIndex;

		[WriteOnly]
		public NativeArray<float4x4> updatedLocalToWorldMatrices;

		[WriteOnly]
		[NativeDisableParallelForRestriction]
		public NativeArray<float4x4> updatedDeformLocalToWorldMatrices;

		public void Execute(int i, TransformAccess transform)
		{
			Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			updatedLocalToWorldMatrices[i] = localToWorldMatrix;
			if (rendererIndexToDeformIndex.TryGetValue(i, out var item))
			{
				updatedDeformLocalToWorldMatrices[item] = localToWorldMatrix;
			}
		}
	}
}
