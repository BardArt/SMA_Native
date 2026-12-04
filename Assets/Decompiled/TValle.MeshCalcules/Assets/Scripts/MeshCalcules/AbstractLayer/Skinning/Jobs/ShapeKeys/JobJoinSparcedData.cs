using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinSparcedData : IJob
	{
		[ReadOnly]
		public NativeArray<float3> offsetsSparced;

		[ReadOnly]
		public NativeArray<int> sparcedIndicesDeVertices;

		public NativeArray<float3> offsets;

		public void Execute()
		{
			for (int i = 0; i < offsetsSparced.Length; i++)
			{
				float3 @float = offsetsSparced[i];
				int index = sparcedIndicesDeVertices[i];
				float3 float2 = offsets[index];
				offsets[index] = float2 + @float;
			}
		}
	}
}
