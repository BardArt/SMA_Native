using System;
using System.Collections;
using Assets.Base.BeachGirl.Mapas;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Penes;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Males
{
	[RequireComponent(typeof(ICharacter))]
	public abstract class BaseCharacterPenisAdder<PenisType> : BehaviourAdder where PenisType : Penetrador
	{
		[SerializeField]
		protected Transform m_overrideSkinSurfaceTransform;

		[SerializeField]
		[Range(0f, 100f)]
		protected float m_initailErection = 100f;

		[SerializeField]
		[Range(0f, 5f)]
		protected float m_initailSize = 0.75f;

		[SerializeField]
		protected float m_angleAgaintsGravity;

		protected ICharacter m_Character;

		protected PenisLinearChain m_PenisLinearChain;

		protected PenisType m_Penis;

		protected PenisMassModSetter m_PenisMassModSetter;

		public sealed override object addedResult => m_Penis;

		public PenisType penis => m_Penis;

		protected override AddType addType => AddType.custom;

		protected abstract IPenisBoneMap penisBoneMap { get; }

		protected abstract void Awaking(Transform chainHolder);

		protected abstract Transform GetChainHolder();

		protected abstract Transform GetSkeletonRoot();

		protected abstract Transform GetPushingBone();

		protected abstract Transform GetConnstraintsRootBone();

		protected abstract PenisPoint.Configuracion GetConfig();

		protected abstract PenisPointColliderSizeGetterHandler SizeGetter();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (base.enabled)
			{
				SetYieldStart();
				SetManualStart();
				m_Character = GetComponent<ICharacter>();
				if (m_Character == null)
				{
					throw new ArgumentNullException("m_Character", "m_Character null reference.");
				}
				Transform chainHolder = GetChainHolder();
				Awaking(chainHolder);
				m_PenisLinearChain = chainHolder.gameObject.AddComponent<PenisLinearChain>();
				m_PenisLinearChain.SetManualStart();
				m_PenisLinearChain.onRootConfigCreated += OnRootConfigCreated;
				m_PenisLinearChain.onSettingConfigToPoint += OnSettingConfigToPoint;
				m_Penis = chainHolder.gameObject.AddComponent<PenisType>();
				m_Penis.SetManualStart();
				if (m_overrideSkinSurfaceTransform != null)
				{
					m_Penis.SetSkinSurfaceTransform(m_overrideSkinSurfaceTransform);
				}
				if (m_Character.isStared)
				{
					ManualStart();
				}
				else
				{
					m_Character.justStared += M_Character_stared;
				}
			}
		}

		private void M_Character_stared(object sender)
		{
			YieldManualStartFromMethod();
		}

		protected sealed override IEnumerator YieldStartUnityEvent()
		{
			while (Waiting())
			{
				yield return null;
			}
			try
			{
				m_PenisLinearChain.SetRefereces(penisBoneMap, m_Character.centerOfMassUpDirection, GetSkeletonRoot(), GetPushingBone(), GetConnstraintsRootBone(), GetConfig(), SizeGetter());
				AfterReferencesSetted();
				m_PenisLinearChain.angleAgaintsGravity = m_angleAgaintsGravity;
				BeforeStartPenis();
				m_Penis.ManualStart();
				m_Penis.gameObject.AddComponent<ControlladorIPeneEsEstirable>();
				m_PenisLinearChain.gameObject.AddComponent<PenisMassModSetter>().pelvisMassGetter = PelvisMassGetter();
				AfterStaredPenis();
				PeneSizeModificable peneSizeModificable = m_PenisLinearChain.gameObject.AddComponent<PeneSizeModificable>();
				PeneRigidesModificable peneRigidesModificable = m_PenisLinearChain.gameObject.AddComponent<PeneRigidesModificable>();
				peneRigidesModificable.massMod = 1f;
				peneRigidesModificable.peneSizeModificable = peneSizeModificable;
				OnAddBehaviour();
				m_Penis.largo = (peneSizeModificable.size = m_initailSize);
				m_Penis.ancho = (peneSizeModificable.anchoMod = 1f);
				m_Penis.SetErectionTarget(m_initailErection);
				if (m_initailErection <= 0f)
				{
					m_Penis.Hide();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		protected virtual bool Waiting()
		{
			return false;
		}

		public virtual Func<float> PelvisMassGetter()
		{
			return () => 1f;
		}

		protected virtual void OnRootConfigCreated(PenisPoint.Configuracion arg1, PenisLinearChain arg2)
		{
		}

		protected virtual void OnSettingConfigToPoint(PenisPoint point, int index, ref PenisPoint.Configuracion config, LinearChainTipo2<PenisPoint, PenisPoint.Configuracion> sender)
		{
		}

		protected virtual void AfterReferencesSetted()
		{
		}

		protected virtual void BeforeStartPenis()
		{
		}

		protected virtual void AfterStaredPenis()
		{
		}

		protected override void AddBehaviour()
		{
		}
	}
}
