using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobAddUsers : IJob
	{
		[ReadOnly]
		public NativeArray<int> addingUsersCount;

		[ReadOnly]
		public NativeArray<int> addingUsers;

		[WriteOnly]
		public NativeParallelHashSet<int> usersSet;

		public void Execute()
		{
			int num = addingUsersCount[0];
			for (int i = 0; i < num; i++)
			{
				usersSet.Add(addingUsers[i]);
			}
		}
	}
}
