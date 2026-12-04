using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobBlendVertices : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3>.ReadOnly vertices;

		[ReadOnly]
		public NativeArray<float3> shapedOffSets;

		[ReadOnly]
		public NativeArray<float4x4> blendMatrices;

		[WriteOnly]
		public NativeArray<float3> blendedVertices;

		public void Execute(int i)
		{
			blendedVertices[i] = math.transform(blendMatrices[i], vertices[i] + shapedOffSets[i]);
		}
	}
}
