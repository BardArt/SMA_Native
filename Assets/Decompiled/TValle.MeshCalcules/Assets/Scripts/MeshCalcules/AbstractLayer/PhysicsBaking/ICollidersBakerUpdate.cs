using System;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.PhysicsBaking
{
	[Obsolete]
	public interface ICollidersBakerUpdate
	{
		JobHandle Schedule(JobHandle dependsOn = default(JobHandle));

		void Complete();
	}
}
