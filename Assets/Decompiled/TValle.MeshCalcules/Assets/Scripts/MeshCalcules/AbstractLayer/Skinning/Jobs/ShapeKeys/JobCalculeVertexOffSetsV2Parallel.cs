using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeVertexOffSetsV2Parallel : IJobParallelFor
	{
		[ReadOnly]
		public float shapeKeysWeightsGlobal;

		[ReadOnly]
		public NativeArray<float> shapeKeysWeights;

		[ReadOnly]
		public NativeArray<int> shapeKeyDeSparcedIndice;

		[ReadOnly]
		public NativeArray<float3> sparcedOffsetsDeVertices;

		[WriteOnly]
		public NativeArray<float3> weightedOffsetsDeSparcedVertices;

		public void Execute(int i)
		{
			int index = shapeKeyDeSparcedIndice[i];
			float3 @float = sparcedOffsetsDeVertices[i];
			float num = shapeKeysWeights[index];
			weightedOffsetsDeSparcedVertices[i] = @float * num * shapeKeysWeightsGlobal;
		}
	}
}
