using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Shapes
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobGetShapeWDeHashes : IJobParallelFor
	{
		[ReadOnly]
		public NativeHashMap<int, int> hashToLocalIndex;

		[ReadOnly]
		public NativeArray<float> weights;

		[ReadOnly]
		public NativeArray<int> hashCodes;

		[WriteOnly]
		public NativeArray<float> shapesWeightsResult;

		public void Execute(int i)
		{
			int key = hashCodes[i];
			if (!hashToLocalIndex.TryGetValue(key, out var item))
			{
				throw new ArgumentException();
			}
			shapesWeightsResult[i] = weights[item];
		}
	}
}
