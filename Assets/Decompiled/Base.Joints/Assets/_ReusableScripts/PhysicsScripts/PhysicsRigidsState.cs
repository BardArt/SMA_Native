using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class PhysicsRigidsState<TColision> : RigidBodiesStateBase<TColision, Collision> where TColision : ColisionPhysicaV2, IClearable, new()
	{
		public sealed override bool Contains(Collision collision)
		{
			if (m_rigidbodySet.Count == 0)
			{
				return false;
			}
			Rigidbody rigidbody = collision.rigidbody;
			if (rigidbody == null)
			{
				return false;
			}
			return m_rigidbodySet.Contains(rigidbody);
		}

		public sealed override TColision GetFromData(Collision data)
		{
			return Get(data.rigidbody);
		}

		public sealed override TColision GetCollision(Rigidbody item)
		{
			return Get(item);
		}
	}
}
