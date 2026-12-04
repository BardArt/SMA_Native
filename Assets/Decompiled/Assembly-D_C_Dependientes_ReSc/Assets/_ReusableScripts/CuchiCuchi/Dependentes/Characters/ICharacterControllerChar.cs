using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public interface ICharacterControllerChar
	{
		Vector3 movingOnDirection { get; }

		HashSetList<Collider> characterControllerColliders { get; }

		void UpdateActorControllerColliders();
	}
}
