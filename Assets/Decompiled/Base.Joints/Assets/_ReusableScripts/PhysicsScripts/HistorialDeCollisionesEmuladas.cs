using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class HistorialDeCollisionesEmuladas<TColision> : HistorialDeCollisionesBase<TColision, HistorialDeCollisionesEmuladas<TColision>.CollidersState, HistorialDeCollisionesEmuladas<TColision>.RigidsState, IUserDeCollisionesEmuladas<TColision>, IColisionEmuladaData> where TColision : ColisionEmuladaV2, IClearable, new()
	{
		[Serializable]
		public class CollidersState : CollidersStateBase<TColision, IColisionEmuladaData>
		{
			public sealed override bool Contains(IColisionEmuladaData data)
			{
				if (m_collidersSet.Count == 0)
				{
					return false;
				}
				Collider otherCollider = data.otherCollider;
				if (otherCollider == null)
				{
					return false;
				}
				return m_collidersSet.Contains(otherCollider);
			}

			public sealed override TColision GetFromData(IColisionEmuladaData data)
			{
				return Get(data.otherCollider);
			}

			public sealed override TColision GetCollision(Collider item)
			{
				return Get(item);
			}
		}

		[Serializable]
		public class RigidsState : RigidBodiesStateBase<TColision, IColisionEmuladaData>
		{
			public sealed override bool Contains(IColisionEmuladaData data)
			{
				if (m_rigidbodySet.Count == 0)
				{
					return false;
				}
				Rigidbody attachedRigidbody = data.otherCollider.attachedRigidbody;
				if (attachedRigidbody == null)
				{
					return false;
				}
				return m_rigidbodySet.Contains(attachedRigidbody);
			}

			public sealed override TColision GetFromData(IColisionEmuladaData data)
			{
				return Get(data.otherCollider.attachedRigidbody);
			}

			public sealed override TColision GetCollision(Rigidbody item)
			{
				return Get(item);
			}
		}

		public HistorialDeCollisionesEmuladas(IUserDeCollisionesEmuladas<TColision> user)
			: base(user, TipoDeHistorialDeCollisiones.colliders)
		{
		}

		public HistorialDeCollisionesEmuladas(IUserDeCollisionesEmuladas<TColision> user, TipoDeHistorialDeCollisiones tipoDeHistorialDeCollisiones)
			: base(user, tipoDeHistorialDeCollisiones)
		{
		}

		protected override bool DataIsValid(IColisionEmuladaData data)
		{
			if (base.DataIsValid(data) && (bool)data.otherCollider)
			{
				return data.ownCollider;
			}
			return false;
		}
	}
}
