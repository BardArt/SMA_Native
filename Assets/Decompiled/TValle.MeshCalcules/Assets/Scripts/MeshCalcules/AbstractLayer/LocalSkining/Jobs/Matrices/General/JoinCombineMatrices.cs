using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs.Matrices.General
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JoinCombineMatrices : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4x4> from;

		[ReadOnly]
		public NativeArray<float4x4> to;

		[WriteOnly]
		public NativeArray<float4x4> resultados;

		public void Execute(int i)
		{
			resultados[i] = math.mul(to[i], from[i]);
		}
	}
}
