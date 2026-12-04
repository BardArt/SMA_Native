using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IColisionEmuladaData
	{
		IStepVelocitySaverEmulated ownSaver { get; }

		Collider ownCollider { get; }

		Collider otherCollider { get; }
	}
}
