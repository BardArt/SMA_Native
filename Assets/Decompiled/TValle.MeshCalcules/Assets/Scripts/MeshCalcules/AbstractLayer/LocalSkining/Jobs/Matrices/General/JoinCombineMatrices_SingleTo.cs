using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs.Matrices.General
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JoinCombineMatrices_SingleTo : IJobParallelFor, IJob
	{
		[ReadOnly]
		public NativeArray<float4x4> from;

		[ReadOnly]
		public NativeArray<float4x4> to;

		[WriteOnly]
		public NativeArray<float4x4> resultados;

		public void Execute()
		{
			for (int i = 0; i < resultados.Length; i++)
			{
				Execute(i);
			}
		}

		public void Execute(int i)
		{
			resultados[i] = math.mul(to[0], from[i]);
		}
	}
}
