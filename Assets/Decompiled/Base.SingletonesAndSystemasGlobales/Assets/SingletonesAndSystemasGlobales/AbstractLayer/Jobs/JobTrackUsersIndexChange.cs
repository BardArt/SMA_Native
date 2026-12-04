using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobTrackUsersIndexChange : IJob
	{
		[ReadOnly]
		public int lastUsersCount;

		[ReadOnly]
		public NativeArray<int> lastUsers;

		[ReadOnly]
		public NativeReference<int> currentUsersCountNative;

		[ReadOnly]
		public NativeArray<int> currentUsers;

		[ReadOnly]
		public NativeParallelHashSet<int> currentUsersChecker;

		[WriteOnly]
		public NativeList<int2> fromTo;

		public void Execute()
		{
			int value = currentUsersCountNative.Value;
			for (int i = 0; i < lastUsersCount; i++)
			{
				int num = lastUsers[i];
				if (!currentUsersChecker.Contains(num))
				{
					continue;
				}
				for (int j = 0; j < value; j++)
				{
					int num2 = currentUsers[j];
					if (num == num2)
					{
						int2 value2 = new int2
						{
							x = i,
							y = j
						};
						fromTo.Add(in value2);
						break;
					}
				}
			}
		}
	}
}
