using UnityEngine;

namespace Assets
{
	public interface IAnimatorCharacter : ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		Quaternion armatureOrientationOffSet { get; }

		Vector3 boneForward { get; }

		Vector3 boneUp { get; }

		IMapaDeHuesosDeCharacter mapaDeHuesos { get; }

		BonesTransforms bones { get; }

		Transform interactedBodyAnimatorRootMotionTransform { get; }
	}
}
