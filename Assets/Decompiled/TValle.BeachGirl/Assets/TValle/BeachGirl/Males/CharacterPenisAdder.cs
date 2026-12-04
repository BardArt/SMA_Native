using Assets.Base.BeachGirl.Mapas;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Males;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Males
{
	[RequireComponent(typeof(ICharacter))]
	public class CharacterPenisAdder : BaseCharacterPenisAdder<Penis>
	{
		[SerializeField]
		private PenisPoint.Configuracion puntosConfig = new PenisPoint.PenisConfiguracion();

		protected sealed override IPenisBoneMap penisBoneMap => Singleton<MapasDeHuesos>.instance.mapas.penisBoneMap;

		protected sealed override PenisPoint.Configuracion GetConfig()
		{
			return puntosConfig;
		}

		protected sealed override PenisPointColliderSizeGetterHandler SizeGetter()
		{
			return null;
		}

		protected sealed override Transform GetPushingBone()
		{
			return m_Character.hips;
		}

		protected sealed override Transform GetChainHolder()
		{
			return m_Character.bodyAnimator.transform.CreateChild(base.name + "_PenisPhysics");
		}

		protected override Transform GetSkeletonRoot()
		{
			if (m_Character.bodyAnimator.avatar != null)
			{
				Transform boneTransform = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Hips);
				if (boneTransform != null)
				{
					return boneTransform;
				}
			}
			return base.transform;
		}

		protected sealed override void Awaking(Transform chainHolder)
		{
			Transform transform = m_Character.animatorRootMotionTransform.FindDeepChild(penisBoneMap.penisRoot);
			if (transform == null)
			{
				transform = m_Character.animatorRootMotionTransform.FindDeepChildEndsWith(penisBoneMap.penisRoot);
			}
			if (m_Character.bodyAnimator.avatar != null)
			{
				Transform boneTransform = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Hips);
				if (boneTransform != null)
				{
					transform.parent.parent = boneTransform;
				}
			}
		}

		protected override void AfterReferencesSetted()
		{
			base.AfterReferencesSetted();
			m_PenisLinearChain.SetInitialConfig(FollowerInBones: true, 9, Vector3.zero);
		}

		protected override Transform GetConnstraintsRootBone()
		{
			return null;
		}

		protected override void BeforeStartPenis()
		{
			base.BeforeStartPenis();
			m_PenisLinearChain.addingFollowers += M_PenisLinearChain_addingFollowers;
		}

		private void M_PenisLinearChain_addingFollowers(TrasnformCopier follower, int index, ref Vector3 poitionOffset, ref Quaternion rotationOffset, ref bool followScale, ref bool usarScaleMod, PenisLinearChain sender)
		{
			usarScaleMod = true;
			followScale = false;
		}
	}
}
