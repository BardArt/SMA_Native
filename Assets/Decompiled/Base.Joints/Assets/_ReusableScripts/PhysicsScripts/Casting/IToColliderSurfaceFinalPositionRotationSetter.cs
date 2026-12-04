using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting
{
	public interface IToColliderSurfaceFinalPositionRotationSetter : ITCSInicializable
	{
		void Registrar(Vector3 position, Quaternion rotation);

		void Actualizar();
	}
}
