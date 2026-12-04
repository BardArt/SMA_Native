using UnityEngine;

namespace Assets
{
	public abstract class DatosDeHumanBoneBase : DatosDeBoneBase
	{
		public HumanBodyBones humanBodyBone;

		public void Init(Animator anim, HumanBodyBones boneEnum)
		{
			humanBodyBone = boneEnum;
			Transform boneTransform = anim.GetBoneTransform(boneEnum);
			OnInit(anim, boneEnum, boneTransform);
		}

		protected virtual void OnInit(Animator anim, HumanBodyBones boneEnum, Transform bone)
		{
			OnInit(anim, bone);
		}
	}
}
