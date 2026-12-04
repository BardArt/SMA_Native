using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Shapes
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobGetShapeWDeHashesChanged : IJob
	{
		[ReadOnly]
		public NativeHashMap<int, int> hashToLocalIndex;

		[ReadOnly]
		public NativeArray<int> requiredByUserHashCodes;

		[ReadOnly]
		public NativeArray<float> currentWeights;

		[ReadOnly]
		public NativeArray<float> lastWeights;

		[WriteOnly]
		public NativeArray<float> shapesWeightsResult;

		[WriteOnly]
		public NativeArray<int> changedIndexesResult;

		[WriteOnly]
		public NativeReference<int> changedIndexesResultCount;

		[WriteOnly]
		public NativeArray<float> changedWeightsResult;

		[WriteOnly]
		public NativeReference<int> changedWeightsResultCount;

		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < requiredByUserHashCodes.Length; i++)
			{
				int key = requiredByUserHashCodes[i];
				if (!hashToLocalIndex.TryGetValue(key, out var item))
				{
					throw new ArgumentException();
				}
				float num2 = currentWeights[item];
				float b = lastWeights[item];
				shapesWeightsResult[i] = num2;
				if (!num2.NearlyEqual(b))
				{
					changedIndexesResult[num] = i;
					changedWeightsResult[num] = num2;
					num++;
				}
			}
			changedIndexesResultCount.Value = num;
			changedWeightsResultCount.Value = num;
		}
	}
}
