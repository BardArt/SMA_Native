using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobPopulateInverseSparcedIndicesDeVertices : IJob
	{
		[ReadOnly]
		public int vertexCount;

		[ReadOnly]
		public NativeParallelMultiHashMap<int, int> sparcedIndicesDeVertex;

		[WriteOnly]
		public NativeArray<int> sparcedIndicesPorVertices;

		[WriteOnly]
		public NativeArray<int> verticesDeSparcedIndicesPorVertices;

		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < vertexCount; i++)
			{
				if (sparcedIndicesDeVertex.TryGetFirstValue(i, out var item, out var it))
				{
					do
					{
						sparcedIndicesPorVertices[num] = item;
						verticesDeSparcedIndicesPorVertices[num] = i;
						num++;
					}
					while (sparcedIndicesDeVertex.TryGetNextValue(out item, ref it));
				}
			}
		}
	}
}
