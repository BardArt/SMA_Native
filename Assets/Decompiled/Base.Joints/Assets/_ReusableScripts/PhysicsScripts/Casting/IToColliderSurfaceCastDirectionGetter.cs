using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting
{
	public interface IToColliderSurfaceCastDirectionGetter : ITCSInicializable
	{
		Vector3 ObtenerCastDirection(Vector3 castPosition);
	}
}
