using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobRefreshUsers : IJob
	{
		[ReadOnly]
		public NativeParallelHashSet<EntityId> usersSet;

		[ReadOnly]
		public NativeParallelHashSet<EntityId> newUsersSet;

		[WriteOnly]
		public NativeReference<int> usersCount;

		[WriteOnly]
		public NativeArray<EntityId> users;

		[WriteOnly]
		public NativeParallelHashMap<EntityId, int> userToIndex;

		[WriteOnly]
		public NativeList<int> newUserIndexes;

		public void Execute()
		{
			userToIndex.Clear();
			NativeArray<EntityId> nativeArray = usersSet.ToNativeArray(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				EntityId entityId = nativeArray[i];
				if (newUsersSet.Contains(entityId))
				{
					newUserIndexes.Add(in i);
				}
				users[i] = entityId;
				userToIndex.Add(entityId, i);
			}
			usersCount.Value = nativeArray.Length;
		}
	}
}
