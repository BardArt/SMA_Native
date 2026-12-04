using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers.Hand;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.UserControllers;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	public sealed class ControlManoPelvisSwitcher : CustomUpdatedMonobehaviourBase, IActivable, IHandActivador
	{
		[Serializable]
		public class Config
		{
			public class OnShow
			{
				public float armSpring = 6.125f;

				public float forearmSpring = 6.125f;

				public float handSpring = 1.225f;

				public float armDamper = 15f;

				public float forearmDamper = 15f;

				public float handDamper = 0.5f;
			}

			[NonSerialized]
			[Obsolete("", true)]
			public float armsMuscleWeightMod = 0.035f;

			[NonSerialized]
			[Obsolete("", true)]
			public float armsMuscleDamperMod = 0.1f;

			[Obsolete("", true)]
			public OnShow onShow = new OnShow();

			public float maxarmsMappingWeight = 0.9f;

			public float massMod = 0.1f;
		}

		public bool moviendoMano;

		public Side side;

		[NonSerialized]
		[Obsolete("", true)]
		public Config config = new Config();

		public ManualCollisionBody.Configuracion handManualCollisionBodyConfig = new ManualCollisionBody.Configuracion();

		[SerializeField]
		[ReadOnlyUI]
		private HandTipoDePose m_lastHandTipoDePose;

		private Animator m_Animator;

		[NonSerialized]
		[Obsolete("", true)]
		private HandUserController m_HandUserController;

		private HandControllerV2 m_HandController;

		private PelvisMovementMouseWheelUserController m_PelvisMovementMouseWheelUserController;

		private PuppetMaster m_PuppetMaster;

		private PuppetExtraColliders m_extracolliders;

		private PuppetExtraColliders.ManoParte m_manoCollidersToConvex;

		private BehaviourPuppet m_BehaviourPuppet;

		private PelvisMovementController m_PelvisMovementController;

		private Collider m_puppetHandCollider;

		private ManualCollisionBody m_handManualCollisionBody;

		private bool? lastEnableState;

		private bool m_puppetInitiated;

		private MuscleHandController m_MuscleHandController;

		private PelvisMovementMouseUserController m_PelvisMovementMouseUserController;

		private IHitSkinnedCharacter m_hitSkinnedCharacter;

		public override int updateEvent1Index => 2;

		bool IActivable.activado
		{
			get
			{
				if (moviendoMano)
				{
					return !m_PelvisMovementMouseUserController.activo;
				}
				return false;
			}
			set
			{
				moviendoMano = value;
			}
		}

		bool IHandActivador.activated
		{
			get
			{
				return moviendoMano;
			}
			set
			{
				moviendoMano = value;
			}
		}

		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			handManualCollisionBodyConfig.otherMassAfectacionOnVel = 1f;
			handManualCollisionBodyConfig.accMod = 5f;
			handManualCollisionBodyConfig.velMod = 5f;
			handManualCollisionBodyConfig.registrarVelocidadesPorEncimaDe = 1.2f;
		}

		protected override void AwakeUnityEvent()
		{
			moviendoMano = false;
			base.AwakeUnityEvent();
			if (base.enabled)
			{
				m_HandController = GetComponentInChildren<HandControllerV2>();
				m_PelvisMovementMouseWheelUserController = GetComponentInChildren<PelvisMovementMouseWheelUserController>();
				m_PelvisMovementMouseUserController = GetComponentInChildren<PelvisMovementMouseUserController>();
				m_PelvisMovementController = GetComponentInChildren<PelvisMovementController>();
				Character componentInParent = GetComponentInParent<Character>();
				m_Animator = componentInParent.GetComponentInChildren<Animator>();
				m_PuppetMaster = componentInParent.GetComponentInChildren<PuppetMaster>();
				m_extracolliders = componentInParent.GetComponentInChildren<PuppetExtraColliders>();
				PuppetMaster puppetMaster = m_PuppetMaster;
				puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiatePuppet));
				m_HandController.side = side;
				m_HandController.SetManualStart();
				m_PelvisMovementMouseWheelUserController.SetManualStart();
				m_BehaviourPuppet = componentInParent.GetComponentInChildren<BehaviourPuppet>();
				m_BehaviourPuppet.onLoseBalance.unityEvent.AddListener(OnLoseBalance);
				m_MuscleHandController = GetComponent<MuscleHandController>();
				m_hitSkinnedCharacter = this.GetComponentEnRoot<IHitSkinnedCharacter>();
				if (m_hitSkinnedCharacter == null)
				{
					throw new ArgumentNullException("m_hitSkinnedCharacter", "m_hitSkinnedCharacter null reference.");
				}
			}
			SetYieldStart();
		}

		private void OnLoseBalance()
		{
			moviendoMano = false;
		}

		private void OnPostInitiatePuppet()
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiatePuppet));
			HumanBodyBones bone;
			switch (side)
			{
			case Side.L:
				m_manoCollidersToConvex = m_extracolliders.partes.handL;
				bone = HumanBodyBones.LeftHand;
				break;
			case Side.R:
				m_manoCollidersToConvex = m_extracolliders.partes.handR;
				bone = HumanBodyBones.RightHand;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new NotSupportedException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			Muscle muscle = m_PuppetMaster.GetMuscle(m_Animator, bone);
			m_handManualCollisionBody = muscle.rigidbody.GetComponentNotNull<ManualCollisionBody>();
			m_handManualCollisionBody.configuracion = handManualCollisionBodyConfig;
			m_handManualCollisionBody.configuracion.aplicarDepenetrationVelocity = false;
			m_puppetHandCollider = muscle.rigidbody.GetComponent<Collider>();
			m_puppetInitiated = true;
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				yield return m_HandController.YieldManualStartFromCourutine();
			}
			while (!m_puppetInitiated || !m_HandController.isStared);
			m_PelvisMovementMouseWheelUserController.ManualStart();
			Enable(enable: false, force: true, formStart: true);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			moviendoMano = false;
			Enable(enable: false, force: true);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_BehaviourPuppet)
			{
				m_BehaviourPuppet.onLoseBalance.unityEvent.RemoveListener(OnLoseBalance);
			}
		}

		public override void OnUpdateEvent1()
		{
			Enable(moviendoMano, force: false);
		}

		public void Switch(bool enable)
		{
			moviendoMano = enable;
			Enable(moviendoMano, force: false);
			m_MuscleHandController.ClearLastState();
		}

		private void Enable(bool enable, bool force, bool formStart = false)
		{
			if (enable || m_HandController.handEstaSiendoUsada)
			{
				m_MuscleHandController.usandoManoFlag = true;
			}
			else
			{
				m_MuscleHandController.usandoManoFlag = false;
			}
			bool flag = lastEnableState.HasValue && lastEnableState == enable;
			bool flag2 = enable && m_lastHandTipoDePose != m_HandController.tipoDePose;
			bool flag3 = m_HandController.isStared;
			if (force || ((!flag || flag2) && flag3))
			{
				m_lastHandTipoDePose = m_HandController.tipoDePose;
				if (m_HandController.isStared && m_HandController.enabled != enable)
				{
					m_HandController.enabled = enable;
				}
				if (enable)
				{
					PresConfig(enable);
					m_handManualCollisionBody.enabled = true;
					lastEnableState = enable;
					PostConfig(enable);
				}
				else if (!m_HandController.handEstaSiendoUsada || force)
				{
					PresConfig(enable);
					m_handManualCollisionBody.enabled = false;
					lastEnableState = enable;
					PostConfig(enable);
				}
			}
		}

		public void SwitchHandColliders(bool fingerCollidersEnabled)
		{
			m_manoCollidersToConvex.Enable(fingerCollidersEnabled);
			m_puppetHandCollider.enabled = !fingerCollidersEnabled;
			if (fingerCollidersEnabled)
			{
				m_hitSkinnedCharacter.ReIgnoreSkinSelfCollisions();
			}
		}

		private void PresConfig(bool enable)
		{
			switch (m_lastHandTipoDePose)
			{
			case HandTipoDePose.massage:
			case HandTipoDePose.phoneCam:
			case HandTipoDePose.camera:
			case HandTipoDePose.grab:
				SwitchHandColliders(enable);
				m_manoCollidersToConvex.SetRadiusModToFingers(1f, 1f);
				if (m_HandController.fingerPhyscisController != null)
				{
					m_HandController.fingerPhyscisController.enabled = false;
				}
				break;
			case HandTipoDePose.finger:
				SwitchHandColliders(enable);
				m_manoCollidersToConvex.EnableIndice(collidersEnabled: false, boneColliderEnabled: false);
				m_manoCollidersToConvex.SetRadiusModToFingers(0.5f, 0.75f);
				if (m_HandController.fingerPhyscisController != null)
				{
					m_HandController.fingerPhyscisController.enabled = enable;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_lastHandTipoDePose.ToString());
			}
			m_PelvisMovementMouseWheelUserController.controlProfundidadActivado = !enable;
			if (enable)
			{
				switch (m_lastHandTipoDePose)
				{
				case HandTipoDePose.massage:
				case HandTipoDePose.finger:
				case HandTipoDePose.phoneCam:
				case HandTipoDePose.camera:
					m_manoCollidersToConvex.SetMaterial(Singleton<ColecionDePhysicsMaterials>.instance.touchingHand);
					break;
				case HandTipoDePose.grab:
					m_manoCollidersToConvex.SetMaterial(Singleton<ColecionDePhysicsMaterials>.instance.grabingHand);
					break;
				default:
					throw new ArgumentOutOfRangeException(m_lastHandTipoDePose.ToString());
				}
			}
			else
			{
				m_manoCollidersToConvex.SetDefaultMaterial();
			}
		}

		private void PostConfig(bool enable)
		{
			m_PelvisMovementController.ApplyRanges();
		}
	}
}
