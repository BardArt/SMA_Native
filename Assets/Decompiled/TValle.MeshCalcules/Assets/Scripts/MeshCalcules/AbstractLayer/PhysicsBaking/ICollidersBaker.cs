using System;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.PhysicsBaking
{
	[Obsolete]
	public interface ICollidersBaker
	{
		bool initiated { get; }

		void AddToBake(int meshID, bool convex);
	}
}
