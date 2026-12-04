using UnityEngine;

namespace Assets
{
	public interface ICharacterTeleportable
	{
		ICharacter self { get; }

		void SetPositionAndRotation(Transform targetTransform);

		void SetPositionAndRotation(Vector3 position, Quaternion rotation);
	}
}
