using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.SystemaMeshColliderBake.Abstract.Jobs
{
	public struct JobPhysicsBakeSingle : IJob
	{
		[ReadOnly]
		public EntityId meshID;

		[ReadOnly]
		public bool convex;

		public void Execute()
		{
			Physics.BakeMesh(meshID, convex);
		}
	}
}
