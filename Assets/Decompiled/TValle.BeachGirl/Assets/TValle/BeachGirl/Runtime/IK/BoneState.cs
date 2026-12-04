using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.IK
{
	[Serializable]
	public class BoneState
	{
		[NonSerialized]
		public Transform bone;

		[NonSerialized]
		public BoneState initial;

		public Vector3 up;

		public Vector3 forward;

		public Vector3 forwardPoint;

		public Vector3 right;

		public Vector3 position;

		public Quaternion rotation;

		public Quaternion localRotation;

		public Vector3 localPosition;

		public Quaternion offSetToForward;

		public void Init(Transform bone, BoneState initial, Animator anim)
		{
			this.bone = bone;
			this.initial = initial;
			up = bone.InverseTransformDirection(anim.transform.up);
			forward = bone.InverseTransformDirection(anim.transform.forward);
			right = bone.InverseTransformDirection(anim.transform.right);
			position = bone.position;
			rotation = bone.rotation;
			localRotation = bone.localRotation;
			localPosition = bone.localPosition;
			offSetToForward = Quaternion.Inverse(anim.transform.rotation) * bone.rotation;
			forwardPoint = position + forward;
		}

		public void Save()
		{
			if (initial != null)
			{
				up = bone.TransformDirection(initial.up);
				forward = bone.TransformDirection(initial.forward);
				right = bone.TransformDirection(initial.right);
				position = bone.position;
				rotation = bone.rotation;
				localRotation = bone.localRotation;
				localPosition = bone.localPosition;
				forwardPoint = position + forward;
			}
		}

		[Obsolete]
		public void Save(Transform bone, BoneState initialAxis)
		{
			up = bone.TransformDirection(initialAxis.up);
			forward = bone.TransformDirection(initialAxis.forward);
			right = bone.TransformDirection(initialAxis.right);
			position = bone.position;
			rotation = bone.rotation;
			localRotation = bone.localRotation;
			localPosition = bone.localPosition;
		}
	}
}
