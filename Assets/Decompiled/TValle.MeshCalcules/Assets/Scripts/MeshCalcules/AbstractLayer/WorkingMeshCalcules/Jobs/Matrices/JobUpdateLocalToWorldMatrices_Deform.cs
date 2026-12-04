using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Matrices
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobUpdateLocalToWorldMatrices_Deform : IJob
	{
		[ReadOnly]
		public NativeHashMap<int, int> rendererIndexToDeformIndex;

		[ReadOnly]
		public NativeArray<float4x4> updatedLocalToWorldMatrices;

		[WriteOnly]
		public NativeArray<float4x4> updatedDeformLocalToWorldMatrices;

		public void Execute()
		{
			for (int i = 0; i < updatedLocalToWorldMatrices.Length; i++)
			{
				if (rendererIndexToDeformIndex.TryGetValue(i, out var item))
				{
					updatedDeformLocalToWorldMatrices[item] = updatedLocalToWorldMatrices[i];
				}
			}
		}
	}
}
