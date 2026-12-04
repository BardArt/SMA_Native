using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobPopulateUniqueKeyFakeList : IJob
	{
		[ReadOnly]
		public NativeReference<int> countSorce;

		[ReadOnly]
		public NativeArray<int> keysSorce;

		[WriteOnly]
		public NativeArray<int> countTarget;

		[WriteOnly]
		public NativeArray<int> keysTarget;

		[WriteOnly]
		public NativeHashSet<int> uniqueKeysChecker;

		public void Execute()
		{
			int value = countSorce.Value;
			int num = 0;
			for (int i = 0; i < value; i++)
			{
				int num2 = keysSorce[i];
				if (uniqueKeysChecker.Add(num2))
				{
					keysTarget[num] = num2;
					num++;
				}
			}
			countTarget[0] = num;
		}
	}
}
