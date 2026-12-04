using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface ICollisionable
	{
		bool ContieneCollider(Collider collider);
	}
}
