using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Matrices
{
	[BurstCompile]
	public struct JobSelectUpdateMatrices : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int>.ReadOnly selected;

		[ReadOnly]
		public NativeArray<float4x4> updatedDeformMatrices;

		[WriteOnly]
		public NativeArray<float4x4> selectedDeformMatrices;

		public void Execute(int selectedIndex)
		{
			selectedDeformMatrices[selectedIndex] = updatedDeformMatrices[selected[selectedIndex]];
		}
	}
}
