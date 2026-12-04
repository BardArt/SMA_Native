using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile]
	public struct JobUsesMatrices : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<bool> usarB;

		[ReadOnly]
		public NativeArray<float4x4> a;

		[ReadOnly]
		public NativeArray<float4x4> b;

		[WriteOnly]
		public NativeArray<float4x4> result;

		public void Execute(int i)
		{
			result[i] = (usarB[i] ? b[i] : a[i]);
		}
	}
}
