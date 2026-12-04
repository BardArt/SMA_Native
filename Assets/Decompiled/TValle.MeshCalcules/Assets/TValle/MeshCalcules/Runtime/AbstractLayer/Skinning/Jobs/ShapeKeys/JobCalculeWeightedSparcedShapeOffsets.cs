using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.MeshCalcules.Runtime.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeWeightedSparcedShapeOffsets : IJob
	{
		[ReadOnly]
		public float shapeKeysWeightsGlobal;

		[ReadOnly]
		public NativeArray<int2> m_startLargoIndexesDeShapeKeys_Sparced;

		[ReadOnly]
		public NativeArray<int> changedIndexes;

		[ReadOnly]
		public NativeReference<int> changedIndexesCount;

		[ReadOnly]
		public NativeArray<float> changedWeights;

		[ReadOnly]
		public NativeReference<int> changedWeightsCount;

		[ReadOnly]
		public NativeArray<float3> sparcedOffsetsDeVertices;

		public NativeArray<float3> weightedOffsetsDeSparcedVertices;

		public void Execute()
		{
			int value = changedIndexesCount.Value;
			if (value != changedWeightsCount.Value)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < value; i++)
			{
				int index = changedIndexes[i];
				float num = changedWeights[i];
				int2 @int = m_startLargoIndexesDeShapeKeys_Sparced[index];
				int x = @int.x;
				int num2 = x + @int.y;
				for (int j = x; j < num2; j++)
				{
					float3 @float = sparcedOffsetsDeVertices[j];
					weightedOffsetsDeSparcedVertices[j] = @float * num * shapeKeysWeightsGlobal;
				}
			}
		}
	}
}
