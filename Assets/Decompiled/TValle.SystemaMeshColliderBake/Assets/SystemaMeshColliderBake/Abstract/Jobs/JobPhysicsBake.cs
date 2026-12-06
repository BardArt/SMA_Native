using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.SystemaMeshColliderBake.Abstract.Jobs
{
	[BurstCompile]
	public struct JobPhysicsBake : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<bool> doBakes;

		[ReadOnly]
		public NativeArray<EntityId> meshIDs;

		[ReadOnly]
		public NativeArray<bool> convexs;

		public void Execute(int i)
		{
			if (doBakes[i])
			{
				Physics.BakeMesh(meshIDs[i], convexs[i]);
			}
		}
	}
}
