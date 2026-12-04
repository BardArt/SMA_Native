using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs
{
	[BurstCompile]
	public struct LoadTrianglesDeVerticeJob : IJob
	{
		[ReadOnly]
		public NativeArray<int>.ReadOnly meshIndices;

		public NativeParallelMultiHashMap<int, int> trianglesIndexesDeVertexIndex;

		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < meshIndices.Length; i += 3)
			{
				int key = meshIndices[i];
				int key2 = meshIndices[i + 1];
				int key3 = meshIndices[i + 2];
				trianglesIndexesDeVertexIndex.Add(key, num);
				trianglesIndexesDeVertexIndex.Add(key2, num);
				trianglesIndexesDeVertexIndex.Add(key3, num);
				num++;
			}
		}
	}
}
