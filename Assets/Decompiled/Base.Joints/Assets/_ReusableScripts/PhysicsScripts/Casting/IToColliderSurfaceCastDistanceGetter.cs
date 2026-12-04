using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting
{
	public interface IToColliderSurfaceCastDistanceGetter : ITCSInicializable
	{
		float ObtenerCastDistance(Vector3 castPosition, Vector3 castDirection, out float negativeCastDirectionOffset);
	}
}
