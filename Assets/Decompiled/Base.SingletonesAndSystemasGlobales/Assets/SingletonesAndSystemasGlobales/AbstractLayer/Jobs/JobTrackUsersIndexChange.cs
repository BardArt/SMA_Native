using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobTrackUsersIndexChange : IJob
	{
		[ReadOnly]
		public int lastUsersCount;

		[ReadOnly]
		public NativeArray<EntityId> lastUsers;

		[ReadOnly]
		public NativeReference<int> currentUsersCountNative;

		[ReadOnly]
		public NativeArray<EntityId> currentUsers;

		[ReadOnly]
		public NativeParallelHashSet<EntityId> currentUsersChecker;

		[WriteOnly]
		public NativeList<int2> fromTo;

		public void Execute()
		{
			int value = currentUsersCountNative.Value;
			for (int i = 0; i < lastUsersCount; i++)
			{
				EntityId entityId = lastUsers[i];
				if (!currentUsersChecker.Contains(entityId))
				{
					continue;
				}
				for (int j = 0; j < value; j++)
				{
					if (entityId == currentUsers[j])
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
