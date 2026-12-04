using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class PhysicsCollidersState<TColision> : CollidersStateBase<TColision, Collision> where TColision : ColisionPhysicaV2, IClearable, new()
	{
		public sealed override bool Contains(Collision collision)
		{
			if (collision.gameObject == null)
			{
				return false;
			}
			Collider collider = collision.collider;
			if (collider == null)
			{
				return false;
			}
			return m_collidersSet.Contains(collider);
		}

		public sealed override TColision GetFromData(Collision data)
		{
			return Get(data.collider);
		}

		public sealed override TColision GetCollision(Collider item)
		{
			return Get(item);
		}
	}
}
