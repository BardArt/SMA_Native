using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeBoneMatrices : IJobParallelFor
	{
		[ReadOnly]
		public float4x4 worldToLocaMatrix;

		[ReadOnly]
		public NativeArray<float4x4> localToWorldMatricesDeDeformBones;

		[ReadOnly]
		public NativeArray<float4x4> deformBindPoses;

		[WriteOnly]
		public NativeArray<float4x4> boneMatrices;

		public void Execute(int i)
		{
			boneMatrices[i] = math.mul(math.mul(worldToLocaMatrix, localToWorldMatricesDeDeformBones[i]), deformBindPoses[i]);
		}
	}
}
