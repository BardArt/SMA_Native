using System;
using Assets.Base.BeachGirl.Mapas;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Males
{
	[RequireComponent(typeof(ICharacter))]
	public class CharacterToyAdder : BaseCharacterPenisAdder<Toy>
	{
		[Header("Toy Adding Config")]
		[SerializeField]
		private HumanBodyBones m_toyIsGrabedBy;

		[SerializeField]
		[Tooltip("solo si m_toyIsGrabedBy no existe")]
		private float m_pelvisMass = 0.3f;

		[SerializeField]
		private int m_cantidadDePuntos = -1;

		[SerializeField]
		private float m_maxBoneZAxisRotation = 25f;

		[SerializeField]
		private float m_timeTryingToOpenHoleModificador = 1f;

		[SerializeField]
		private PenisPoint.Configuracion puntosConfig = new PenisPoint.PenisConfiguracion();

		public int cantidadDePuntos => m_cantidadDePuntos;

		protected override IPenisBoneMap penisBoneMap => Singleton<MapasDeHuesos>.instance.mapas.toyBoneMap;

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
			m_PenisLinearChain.OverrideMaxBoneZAxisRotation(m_maxBoneZAxisRotation);
			m_PenisLinearChain.SetInitialConfig(FollowerInBones: true, m_cantidadDePuntos - 1, Vector3.zero);
		}

		protected override Transform GetConnstraintsRootBone()
		{
			return null;
		}

		protected override void BeforeStartPenis()
		{
			base.BeforeStartPenis();
			m_Penis.timeTryingToOpenHoleModificador = m_timeTryingToOpenHoleModificador;
			m_PenisLinearChain.correctChainScaleOnScaleChange = false;
			m_PenisLinearChain.addingFollowers += M_PenisLinearChain_addingFollowers;
		}

		public override Func<float> PelvisMassGetter()
		{
			IPuppetCharacter charCached = (m_Character as IPertenecibleDeCharacter)?.inmediateOwner as IPuppetCharacter;
			float cachedMass = m_pelvisMass;
			if (charCached == null)
			{
				return () => cachedMass;
			}
			return () => charCached.TryGetMuscleMass(m_toyIsGrabedBy, cachedMass);
		}

		private void M_PenisLinearChain_addingFollowers(TrasnformCopier follower, int index, ref Vector3 poitionOffset, ref Quaternion rotationOffset, ref bool followScale, ref bool usarScaleMod, PenisLinearChain sender)
		{
			usarScaleMod = true;
			followScale = false;
		}
	}
}
