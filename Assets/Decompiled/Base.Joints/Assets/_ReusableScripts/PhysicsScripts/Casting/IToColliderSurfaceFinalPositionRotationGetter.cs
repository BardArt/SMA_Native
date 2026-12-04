using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting
{
	public interface IToColliderSurfaceFinalPositionRotationGetter : ITCSInicializable
	{
		void Obtener(out Vector3 position, out Quaternion rotation, RaycastHit hit, Vector3 castPosition, Vector3 castDirection, float castDistance);

		void ObtenerOnFail(out Vector3 position, out Quaternion rotation, Vector3 castPosition, Vector3 castDirection, float castDistance);
	}
}
