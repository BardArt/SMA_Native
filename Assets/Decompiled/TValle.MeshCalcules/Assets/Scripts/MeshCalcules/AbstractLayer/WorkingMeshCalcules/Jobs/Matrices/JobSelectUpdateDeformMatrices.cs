using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Matrices
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobSelectUpdateDeformMatrices : IJobParallelFor
	{
		[ReadOnly]
		public NativeReference<float4x4>.ReadOnly meshLocalToWorld;

		[ReadOnly]
		public NativeArray<int>.ReadOnly selected;

		[ReadOnly]
		public NativeArray<float4x4> updatedDeformMatrices;

		[WriteOnly]
		public NativeArray<float4x4> selectedDeformMatrices;

		public void Execute(int selectedIndex)
		{
			selectedDeformMatrices[selectedIndex] = math.mul(math.inverse(meshLocalToWorld.Value), updatedDeformMatrices[selected[selectedIndex]]);
		}
	}
}
