using System;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.PhysicsBaking
{
	[Obsolete]
	public interface ICollidersBakerUser
	{
		int meshID { get; }

		bool convex { get; }
	}
}
