using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobRefreshUsers : IJob
	{
		[ReadOnly]
		public NativeParallelHashSet<int> usersSet;

		[ReadOnly]
		public NativeParallelHashSet<int> newUsersSet;

		[WriteOnly]
		public NativeReference<int> usersCount;

		[WriteOnly]
		public NativeArray<int> users;

		[WriteOnly]
		public NativeParallelHashMap<int, int> userToIndex;

		[WriteOnly]
		public NativeList<int> newUserIndexes;

		public void Execute()
		{
			userToIndex.Clear();
			NativeArray<int> nativeArray = usersSet.ToNativeArray(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				int num = nativeArray[i];
				if (newUsersSet.Contains(num))
				{
					newUserIndexes.Add(in i);
				}
				users[i] = num;
				userToIndex.Add(num, i);
			}
			usersCount.Value = nativeArray.Length;
		}
	}
}
