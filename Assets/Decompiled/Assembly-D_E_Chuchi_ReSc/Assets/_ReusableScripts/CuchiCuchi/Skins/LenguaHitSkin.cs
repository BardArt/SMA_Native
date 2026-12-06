using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins.Colliders;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class LenguaHitSkin : NonSkinnedHitSkinBase
	{
		[Serializable]
		public class Colliders : BaseColliders
		{
			public LenguaColliders colliders;
		}

		[Serializable]
		public class Bones
		{
			public Transform @base;

			public Transform middle;

			public Transform tip;
		}

		[SerializeField]
		private LenguaBoneMap m_LenguaBoneMap;

		[SerializeField]
		private Colliders m_Colliders = new Colliders();

		public Bones bones = new Bones();

		public override BodyPartEnum parte => BodyPartEnum.lengua;

		public override Side side => Side.none;

		public override BaseColliders baseColliders
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual void Init(LenguaBoneMap lenguaBoneMap, Skin VisualSkin)
		{
			Transform boneTransform = base.owner.animator.GetBoneTransform(HumanBodyBones.Jaw);
			HitPartEnum hitPartEnum = HitPartEnum.lengua;
			m_LenguaBoneMap = lenguaBoneMap;
			Transform boneTransform2 = base.owner.animator.GetBoneTransform(HumanBodyBones.Hips);
			bones.@base = boneTransform2.FindDeepChild(m_LenguaBoneMap.lenguaBase);
			bones.middle = boneTransform2.FindDeepChild(m_LenguaBoneMap.lenguaMedio);
			bones.tip = boneTransform2.FindDeepChild(m_LenguaBoneMap.lenguaPunta);
			CrearCollidersDeLengua();
			Init(hitPartEnum, boneTransform, VisualSkin);
		}

		protected override PhysicsMaterial ObtenerClonePhysicMaterial()
		{
			return UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.senos);
		}

		protected virtual void CrearCollidersDeLengua()
		{
			m_Colliders.colliders = base.transform.CreateChild("LenguaColliders").gameObject.AddComponent<LenguaColliders>();
			m_Colliders.colliders.Init();
		}
	}
}
