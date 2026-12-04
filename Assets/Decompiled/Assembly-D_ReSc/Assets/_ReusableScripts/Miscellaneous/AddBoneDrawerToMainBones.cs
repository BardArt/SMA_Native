using System;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public class AddBoneDrawerToMainBones : AplicableBehaviour
	{
		public Animator reference;

		public Transform rootBone;

		public float angle = 10f;

		public Vector3 boneForwad = Vector3.forward;

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Add Drawers",
				playTimeVisible = false
			};
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Remove Drawers",
				playTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			if (reference == null)
			{
				Debug.LogError("Se necesita un Animator de referencia para saber cuales son los main bones.", this);
				return;
			}
			if (rootBone == null)
			{
				Debug.LogError("Se necesita un rootBone para saber hasta donde añadir bones drawers.", this);
				return;
			}
			bool flag = reference.enabled;
			bool activeInHierarchy = reference.gameObject.activeInHierarchy;
			reference.enabled = true;
			reference.gameObject.SetActive(value: true);
			try
			{
				AddLeaf(HumanBodyBones.LeftIndexDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.LeftLittleDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.LeftMiddleDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.LeftRingDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.LeftThumbDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.RightIndexDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.RightLittleDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.RightMiddleDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.RightRingDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.RightThumbDistal, reference, rootBone, angle, addToParent: true, 0.02f, boneForwad);
				AddLeaf(HumanBodyBones.LeftToes, reference, rootBone, angle, addToParent: true, 0.04f, boneForwad);
				AddLeaf(HumanBodyBones.RightToes, reference, rootBone, angle, addToParent: true, 0.04f, boneForwad);
				AddLeaf(HumanBodyBones.Head, reference, rootBone, angle, addToParent: true, 0.1f, boneForwad);
			}
			finally
			{
				reference.enabled = flag;
				reference.gameObject.SetActive(activeInHierarchy);
			}
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			if (rootBone == null)
			{
				Debug.LogError("Se necesita un rootBone para saber hasta donde Remover bones drawers.", this);
			}
			else
			{
				RemoveToChildren(rootBone, removeToParent: true);
			}
		}

		private static void AddLeaf(HumanBodyBones bone, Animator anim, Transform rootBone, float angle, bool addToParent, float leafDistance, Vector3 boneForwad)
		{
			if (anim == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			if (rootBone == null)
			{
				throw new ArgumentNullException("rootBone", "rootBone null reference.");
			}
			Transform boneTransform = anim.GetBoneTransform(bone);
			if (!(boneTransform == null))
			{
				boneTransform = rootBone.FindDeepChild(boneTransform.name);
				if (!(boneTransform == null))
				{
					GizmoBoneV2 componentNotNull = boneTransform.GetComponentNotNull<GizmoBoneV2>();
					componentNotNull.Add(rootBone, angle, addToParent);
					componentNotNull.SetAsLeaf(leafDistance, boneForwad);
				}
			}
		}

		private static void RemoveToChildren(Transform trans, bool removeToParent)
		{
			GizmoBoneV2 component = trans.GetComponent<GizmoBoneV2>();
			if (component != null)
			{
				component.Remove(removeToParent);
			}
			foreach (Transform tran in trans)
			{
				RemoveToChildren(tran, removeToParent);
			}
		}
	}
}
