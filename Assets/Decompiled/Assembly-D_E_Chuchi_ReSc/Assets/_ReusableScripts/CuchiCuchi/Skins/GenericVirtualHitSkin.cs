using System;
using Assets._ReusableScripts.CuchiCuchi.Skins.Colliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class GenericVirtualHitSkin : NonSkinnedHitSkin<GenericVirtualHitSkin.Colliders>
	{
		[Serializable]
		public class Colliders : BaseColliders
		{
			public GenericBoneCollider generic;
		}

		public Side bodyPartSide;

		public BodyPartEnum bodyPartEnum;

		public sealed override BodyPartEnum parte => bodyPartEnum;

		public sealed override Side side => bodyPartSide;

		public virtual void Init(HitPartEnum hitParte, BodyPartEnum parte, Transform boneTarget, Skin VisualSkin, Side side)
		{
			bodyPartSide = side;
			bodyPartEnum = parte;
			Init(hitParte, boneTarget, VisualSkin);
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			base.colliders.generic = GenericBoneCollider.Crear<GenericBoneCollider>(this, base.boneTarget, base.transform, 1f);
		}
	}
}
