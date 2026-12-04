using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinMatricesSetDefaultMatrices : IJobParallelFor
	{
		[ReadOnly]
		public float4x4 parentBindPosesInversed;

		[WriteOnly]
		public NativeArray<float4x4> vertexGroupJoinMatricesResult;

		public void Execute(int i)
		{
			vertexGroupJoinMatricesResult[i] = parentBindPosesInversed;
		}
	}
}
