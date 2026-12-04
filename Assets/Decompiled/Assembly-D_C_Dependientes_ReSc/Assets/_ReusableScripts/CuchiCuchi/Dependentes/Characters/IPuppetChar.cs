using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public interface IPuppetChar : IPuppetCharacter, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		Character character { get; }

		HashSetList<Collider> puppetColliders { get; }

		CharacterMuscles musculos { get; }

		new AnimatorCharacter self { get; }

		BehaviourPuppet puppetBehaviour { get; }
	}
}
