using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.MeshCalcules.Runtime.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeWeightedSparcedShapeOffsetsAndJoin : IJob
	{
		public JobCalculeWeightedSparcedShapeOffsets sparcedOffsetsCalcule;

		[ReadOnly]
		public NativeArray<float3> cleanOffSets;

		[ReadOnly]
		public NativeArray<int> sparcedIndicesDeVertices;

		public NativeArray<float3> offsets;

		public void Execute()
		{
			sparcedOffsetsCalcule.Execute();
			offsets.CopyFrom(cleanOffSets);
			for (int i = 0; i < sparcedOffsetsCalcule.weightedOffsetsDeSparcedVertices.Length; i++)
			{
				float3 @float = sparcedOffsetsCalcule.weightedOffsetsDeSparcedVertices[i];
				int index = sparcedIndicesDeVertices[i];
				float3 float2 = offsets[index];
				offsets[index] = float2 + @float;
			}
		}
	}
}
