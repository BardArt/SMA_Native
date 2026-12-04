using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeVertexOffSets : IJobParallelFor
	{
		[ReadOnly]
		public int shapeCount;

		[ReadOnly]
		public int vertexCount;

		[ReadOnly]
		public NativeArray<float> shapeKeysWeights;

		[ReadOnly]
		public NativeArray<float3> shapeKeyOffSetsOfVertices;

		[WriteOnly]
		public NativeArray<float3> offsetsDeVertices;

		public void Execute(int i)
		{
			float3 value = default(float3);
			for (int j = 0; j < shapeCount; j++)
			{
				value += shapeKeyOffSetsOfVertices[i + vertexCount * j] * shapeKeysWeights[j];
			}
			offsetsDeVertices[i] = value;
		}
	}
}
