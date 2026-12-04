using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class HistorialDeCollisionesPhysicas<TColision, TStateColliders, TStateRigids> : HistorialDeCollisionesBase<TColision, TStateColliders, TStateRigids, IUserDeCollisionesPhysicas<TColision>, Collision> where TColision : ColisionPhysicaV2, IClearable, new() where TStateColliders : PhysicsCollidersState<TColision>, new() where TStateRigids : PhysicsRigidsState<TColision>, new()
	{
		public HistorialDeCollisionesPhysicas(IUserDeCollisionesPhysicas<TColision> user)
			: base(user, TipoDeHistorialDeCollisiones.colliders)
		{
		}

		public HistorialDeCollisionesPhysicas(IUserDeCollisionesPhysicas<TColision> user, TipoDeHistorialDeCollisiones tipoDeHistorialDeCollisiones)
			: base(user, tipoDeHistorialDeCollisiones)
		{
		}

		protected sealed override bool DataIsValid(Collision data)
		{
			if (base.DataIsValid(data) && (bool)data.collider)
			{
				return !data.AreContatctsBug();
			}
			return false;
		}
	}
	public class HistorialDeCollisionesPhysicas<TColision> : HistorialDeCollisionesPhysicas<TColision, HistorialDeCollisionesPhysicas<TColision>.CollidersStateDebug, HistorialDeCollisionesPhysicas<TColision>.RigidsStateDebug> where TColision : ColisionPhysicaV2, IClearable, new()
	{
		public class CollidersStateDebug : PhysicsCollidersState<TColision>
		{
		}

		public class RigidsStateDebug : PhysicsRigidsState<TColision>
		{
		}

		public HistorialDeCollisionesPhysicas(IUserDeCollisionesPhysicas<TColision> user)
			: base(user, TipoDeHistorialDeCollisiones.colliders)
		{
		}

		public HistorialDeCollisionesPhysicas(IUserDeCollisionesPhysicas<TColision> user, TipoDeHistorialDeCollisiones tipoDeHistorialDeCollisiones)
			: base(user, tipoDeHistorialDeCollisiones)
		{
		}
	}
}
