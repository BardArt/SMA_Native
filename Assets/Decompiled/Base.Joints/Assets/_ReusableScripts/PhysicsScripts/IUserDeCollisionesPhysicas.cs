using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IUserDeCollisionesPhysicas<TColision> : IBasicUser<TColision, Collision> where TColision : ColisionPhysicaV2
	{
	}
}
