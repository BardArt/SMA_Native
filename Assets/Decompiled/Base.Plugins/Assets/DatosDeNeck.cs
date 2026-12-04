using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class DatosDeNeck : DatosDeHumanBoneBase
	{
		public Transform chest;

		public Vector3 initialLocalPositionDesdeChest;

		public Quaternion initialLocalRotationDesdeChest;

		public Quaternion initialCurrentWorldRotationDesdeChest => chest.rotation * initialLocalRotationDesdeChest * offSetToForward;

		public Vector3 initialCurrentWorldPositionDesdeChest => chest.TransformPoint(initialLocalPositionDesdeChest);

		protected override void OnInit(Animator anim, HumanBodyBones boneEnum, Transform bone)
		{
			base.OnInit(anim, boneEnum, bone);
			if (boneEnum != HumanBodyBones.Neck)
			{
				throw new InvalidOperationException();
			}
			chest = anim.GetBoneTransform(HumanBodyBones.Chest);
			initialLocalPositionDesdeChest = chest.InverseTransformPoint(bone.position);
			initialLocalRotationDesdeChest = Quaternion.Inverse(chest.rotation) * bone.rotation;
		}
	}
}
