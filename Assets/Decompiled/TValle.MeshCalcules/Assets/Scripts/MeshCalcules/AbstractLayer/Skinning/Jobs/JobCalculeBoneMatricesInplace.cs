using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeBoneMatricesInplace : IJobParallelFor
	{
		[ReadOnly]
		public float4x4 worldToLocaMatrix;

		[ReadOnly]
		public NativeArray<float4x4>.ReadOnly deformBindPoses;

		public NativeArray<float4x4> boneMatrices;

		public void Execute(int i)
		{
			boneMatrices[i] = math.mul(math.mul(worldToLocaMatrix, boneMatrices[i]), deformBindPoses[i]);
		}
	}
}
