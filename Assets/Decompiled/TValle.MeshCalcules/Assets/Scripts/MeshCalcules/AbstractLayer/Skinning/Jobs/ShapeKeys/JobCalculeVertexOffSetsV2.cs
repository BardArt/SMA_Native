using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeVertexOffSetsV2 : IJob
	{
		[ReadOnly]
		public NativeArray<float> shapeKeysWeights;

		[ReadOnly]
		public NativeArray<int> shapeKeyDeSparcedIndice;

		[ReadOnly]
		public NativeArray<float3> sparcedOffsetsDeShapes;

		[ReadOnly]
		public NativeArray<int> sparcedIndicesDeShapes;

		public NativeArray<float3> offsetsDeVertices;

		public void Execute()
		{
			for (int i = 0; i < sparcedIndicesDeShapes.Length; i++)
			{
				int index = shapeKeyDeSparcedIndice[i];
				int index2 = sparcedIndicesDeShapes[i];
				float3 @float = sparcedOffsetsDeShapes[i];
				float num = shapeKeysWeights[index];
				float3 value = offsetsDeVertices[index2];
				value += @float * num;
				offsetsDeVertices[index2] = value;
			}
		}
	}
}
