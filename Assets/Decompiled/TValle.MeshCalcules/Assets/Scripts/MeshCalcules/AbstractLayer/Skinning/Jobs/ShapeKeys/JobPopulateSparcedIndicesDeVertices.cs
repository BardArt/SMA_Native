using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobPopulateSparcedIndicesDeVertices : IJob
	{
		[ReadOnly]
		public NativeArray<int> sparcedIndicesDeVertices;

		[WriteOnly]
		public NativeParallelMultiHashMap<int, int> sparcedIndicesDeVertex;

		public void Execute()
		{
			for (int i = 0; i < sparcedIndicesDeVertices.Length; i++)
			{
				sparcedIndicesDeVertex.Add(sparcedIndicesDeVertices[i], i);
			}
		}
	}
}
