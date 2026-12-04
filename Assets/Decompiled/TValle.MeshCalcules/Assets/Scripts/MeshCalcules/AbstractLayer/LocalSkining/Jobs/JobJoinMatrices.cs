using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinMatrices : IJob
	{
		[ReadOnly]
		public NativeArray<int> toUseBonesDeVertexGroup;

		[ReadOnly]
		public NativeArray<int> currentUsingMatricesLocalIndexes;

		[ReadOnly]
		public NativeArray<float4x4> currentUsingMatrices;

		[WriteOnly]
		public NativeArray<float4x4> vertexGroupJoinMatricesResult;

		public void Execute()
		{
			for (int i = 0; i < toUseBonesDeVertexGroup.Length; i++)
			{
				vertexGroupJoinMatricesResult[currentUsingMatricesLocalIndexes[i]] = currentUsingMatrices[i];
			}
		}
	}
}
