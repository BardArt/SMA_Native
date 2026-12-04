using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public interface IPuppetCharacter : ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		float TryGetMuscleMass(HumanBodyBones humanBone, float defaultValue);

		void GetCollidersHead(List<Collider> result);

		void GetCollidersBrazoL(List<Collider> result);

		void GetCollidersBrazoR(List<Collider> result);

		void GetCollidersAnteBrazoL(List<Collider> result);

		void GetCollidersAnteBrazoR(List<Collider> result);

		void GetCollidersHandL(List<Collider> result);

		void GetCollidersHandR(List<Collider> result);

		void GetCollidersPiernaL(List<Collider> result);

		void GetCollidersPiernaR(List<Collider> result);

		void GetCollidersCanillaL(List<Collider> result);

		void GetCollidersCanillaR(List<Collider> result);

		void GetCollidersPieL(List<Collider> result);

		void GetCollidersPieR(List<Collider> result);

		void GetCollidersHips(List<Collider> result);

		void GetCollidersSpine(List<Collider> result);

		void GetCollidersChest(List<Collider> result);
	}
}
