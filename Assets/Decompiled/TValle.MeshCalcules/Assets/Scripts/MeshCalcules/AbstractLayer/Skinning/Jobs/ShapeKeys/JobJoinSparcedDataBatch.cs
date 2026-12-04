using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinSparcedDataBatch : IJobParallelForBatch
	{
		[ReadOnly]
		public NativeArray<float3> offsetsSparced;

		[ReadOnly]
		public NativeArray<int> sparcedIndicesDeVertices;

		[ReadOnly]
		public NativeArray<int> sparcedIndicesPorVertices;

		[NativeDisableParallelForRestriction]
		public NativeArray<float3> offsets;

		public void Execute(int startIndex, int count)
		{
			int num = startIndex + count;
			for (int i = startIndex; i < num; i++)
			{
				int index = sparcedIndicesPorVertices[i];
				float3 @float = offsetsSparced[index];
				int index2 = sparcedIndicesDeVertices[index];
				float3 float2 = offsets[index2];
				offsets[index2] = float2 + @float;
			}
		}
	}
}
