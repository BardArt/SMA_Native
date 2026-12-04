using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobRemoveUsers : IJob
	{
		[ReadOnly]
		public NativeArray<int> removingUsersCount;

		[ReadOnly]
		public NativeArray<int> removingUsers;

		[WriteOnly]
		public NativeParallelHashSet<int> usersSet;

		public void Execute()
		{
			int num = removingUsersCount[0];
			for (int i = 0; i < num; i++)
			{
				usersSet.Remove(removingUsers[i]);
			}
		}
	}
}
