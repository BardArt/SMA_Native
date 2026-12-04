using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting
{
	public interface IToColliderSurfaceCastPositionGetter : ITCSInicializable
	{
		Vector3 ObtenerCastPosition();
	}
}
