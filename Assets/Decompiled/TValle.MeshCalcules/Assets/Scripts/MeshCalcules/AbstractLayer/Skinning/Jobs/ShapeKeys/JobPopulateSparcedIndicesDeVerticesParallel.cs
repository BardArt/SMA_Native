using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobPopulateSparcedIndicesDeVerticesParallel : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int> sparcedIndicesDeVertices;

		[WriteOnly]
		public NativeParallelMultiHashMap<int, int>.ParallelWriter sparcedIndicesDeVertex;

		public void Execute(int i)
		{
			sparcedIndicesDeVertex.Add(sparcedIndicesDeVertices[i], i);
		}
	}
}
