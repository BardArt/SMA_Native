using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class DatosDeLengua : DatosDeNoHumanBoneBase
	{
		public Transform jaw;

		public Vector3 initialLocalPositionDesdeJaw;

		public Quaternion initialLocalRotationDesdeJaw;

		public Quaternion initialCurrentWorldRotationDesdeJaw => jaw.rotation * initialLocalRotationDesdeJaw * offSetToForward;

		public Vector3 initialCurrentWorldPositionDesdeJaw => jaw.TransformPoint(initialLocalPositionDesdeJaw);

		public Vector3 currentRotationAnglesDesdeJaw
		{
			get
			{
				return (Quaternion.Inverse(initialCurrentWorldRotationDesdeJaw) * base.currentWorldRotation).eulerAngles.PolarizarAngulos();
			}
			set
			{
				transform.rotation = jaw.rotation * initialLocalRotationDesdeJaw * Quaternion.Euler(offSetToForward * value);
			}
		}

		protected override void OnInit(Animator anim, Transform bone)
		{
			base.OnInit(anim, bone);
			jaw = anim.GetBoneTransform(HumanBodyBones.Jaw);
			initialLocalPositionDesdeJaw = jaw.InverseTransformPoint(bone.position);
			initialLocalRotationDesdeJaw = Quaternion.Inverse(jaw.rotation) * bone.rotation;
		}
	}
}
