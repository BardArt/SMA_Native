using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class DatosDeJaw : DatosDeHumanBoneBase
	{
		public Transform head;

		public Vector3 initialLocalPositionDesdeHead;

		public Quaternion initialLocalRotationDesdeHead;

		public Quaternion initialCurrentWorldRotationDesdeHead => head.rotation * initialLocalRotationDesdeHead * offSetToForward;

		public Vector3 initialCurrentWorldPositionDesdeHead => head.TransformPoint(initialLocalPositionDesdeHead);

		public Vector3 currentRotationAnglesDesdeHead
		{
			get
			{
				return (Quaternion.Inverse(initialCurrentWorldRotationDesdeHead) * base.currentWorldRotation).eulerAngles.PolarizarAngulos();
			}
			set
			{
				transform.rotation = head.rotation * initialLocalRotationDesdeHead * Quaternion.Euler(offSetToForward * value);
			}
		}

		protected override void OnInit(Animator anim, HumanBodyBones boneEnum, Transform bone)
		{
			base.OnInit(anim, boneEnum, bone);
			if (boneEnum != HumanBodyBones.Jaw)
			{
				throw new InvalidOperationException();
			}
			head = anim.GetBoneTransform(HumanBodyBones.Head);
			initialLocalPositionDesdeHead = head.InverseTransformPoint(bone.position);
			initialLocalRotationDesdeHead = Quaternion.Inverse(head.rotation) * bone.rotation;
		}
	}
}
