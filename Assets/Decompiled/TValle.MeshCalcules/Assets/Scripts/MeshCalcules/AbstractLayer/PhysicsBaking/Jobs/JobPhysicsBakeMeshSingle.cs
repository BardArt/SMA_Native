using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.PhysicsBaking.Jobs
{
	public struct JobPhysicsBakeMeshSingle : IJob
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
