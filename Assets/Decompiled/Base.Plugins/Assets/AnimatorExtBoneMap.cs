using System;
using UnityEngine;

namespace Assets
{
	public static class AnimatorExtBoneMap
	{
		public static Transform GetBoneTransform(this Animator anim, string name)
		{
			if (anim == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			if (name == null)
			{
				return null;
			}
			return anim.GetBoneTransform(HumanBodyBones.Hips).FindDeepChild(name);
		}

		public static Transform GetBoneTransform(this Animator anim, string name, string name2)
		{
			if (anim == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			if (name == null)
			{
				return null;
			}
			return anim.GetBoneTransform(HumanBodyBones.Hips).FindDeepChild(name, name2);
		}
	}
}
