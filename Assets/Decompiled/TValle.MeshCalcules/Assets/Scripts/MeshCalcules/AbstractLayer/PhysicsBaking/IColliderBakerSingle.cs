using System;
using Unity.Jobs;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.PhysicsBaking
{
	[Obsolete]
	public interface IColliderBakerSingle
	{
		Mesh meshCollider { get; }

		bool initiated { get; }

		bool convex { get; set; }

		int vertexCount { get; }

		JobHandle BakeMesh(JobHandle dependsOn = default(JobHandle));

		JobHandle BakeMeshNewMeshInstance(JobHandle dependsOn = default(JobHandle));

		void BakeMeshSync();
	}
}
