using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobBlendVector : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3>.ReadOnly vectores;

		[ReadOnly]
		public NativeArray<float4x4> blendMatrices;

		[WriteOnly]
		public NativeArray<float3> blendedVectores;

		public void Execute(int i)
		{
			blendedVectores[i] = math.mul(blendMatrices[i], new float4(vectores[i], 0f)).xyz;
		}
	}
}
