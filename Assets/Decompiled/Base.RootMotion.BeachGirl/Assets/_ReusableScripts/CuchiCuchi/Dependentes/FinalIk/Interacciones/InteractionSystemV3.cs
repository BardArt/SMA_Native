using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Poses;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Poses.HandPoses;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public sealed class InteractionSystemV3 : InteractionSystem
	{
		public enum TipoDePass
		{
			None = 0,
			primero = 1,
			segundo = 2,
			tercero = 3,
			cuarto = 4,
			quinto = 5,
			ultimo = 32
		}

		public TipoDePass paraPass = TipoDePass.primero;

		public bool forASinglePass;

		[SerializeField]
		private bool m_doCheckInteractionObjects = true;

		[ReadOnlyUI]
		[SerializeField]
		private int m_IKID = -1;

		[ReadOnlyUI]
		[SerializeField]
		private int m_IK_layer = -1;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentLookAtPriority = float.MinValue;

		private InteractionSystemV2Updater m_Updater;

		private IIKUpdater m_ikUpdater;

		[SerializeField]
		private InteractionLookAtV2 m_lookAtV2;

		private Dictionary<Transform, PoserDeInterSys> m_poserDeBone = new Dictionary<Transform, PoserDeInterSys>();

		public int IK_layer => m_IK_layer;

		public bool doCheckInteractionObjects => m_doCheckInteractionObjects;

		public bool estaInteractuando
		{
			get
			{
				if (!IsValid(log: true))
				{
					return false;
				}
				for (int i = 0; i < interactionEffectors.Length; i++)
				{
					if (interactionEffectors[i].inInteraction)
					{
						return true;
					}
				}
				return false;
			}
		}

		public event Action<InteractionSystemV3> effectorsUpdated;

		public event Action<InteractionSystemV3> interacted;

		public PoserDeInterSys GetPoserDeBone(Transform bone)
		{
			if (!m_poserDeBone.TryGetValue(bone, out var value))
			{
				return null;
			}
			return value;
		}

		private void Awake()
		{
			if (fullBody == null)
			{
				fullBody = GetComponent<FullBodyBipedIK>();
			}
			interactionEffectors = new InteractionEffector[9]
			{
				new InteractionEffectorV2(FullBodyBipedEffector.Body),
				new InteractionEffectorV2(FullBodyBipedEffector.LeftFoot),
				new InteractionEffectorV2(FullBodyBipedEffector.LeftHand),
				new InteractionEffectorV2(FullBodyBipedEffector.LeftShoulder),
				new InteractionEffectorV2(FullBodyBipedEffector.LeftThigh),
				new InteractionEffectorV2(FullBodyBipedEffector.RightFoot),
				new InteractionEffectorV2(FullBodyBipedEffector.RightHand),
				new InteractionEffectorV2(FullBodyBipedEffector.RightShoulder),
				new InteractionEffectorV2(FullBodyBipedEffector.RightThigh)
			};
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("@char", "@char null reference.");
			}
			m_ikUpdater = componentEnRoot.GetComponentInChildren<IIKUpdater>();
			if (m_ikUpdater == null)
			{
				throw new ArgumentNullException("m_ikUpdater", "InteractionSystemV3 requiere un component IIKUpdater q actualize los iks.");
			}
			m_Updater = this.GetComponentNotNull<InteractionSystemV2Updater>();
			m_Updater.update += M_Updater_update;
			m_Updater.lateUpdate += M_Updater_lateUpdate;
			Animator bodyAnimator = componentEnRoot.bodyAnimator;
			Transform boneTransform = bodyAnimator.GetBoneTransform(HumanBodyBones.LeftHand);
			Transform boneTransform2 = bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);
			HandPoserDeInterSys handPoserDeInterSys = boneTransform.gameObject.AddComponent<HandPoserDeInterSys>();
			handPoserDeInterSys.system = this;
			handPoserDeInterSys.SetAnimator(bodyAnimator);
			handPoserDeInterSys.InitiateComponent();
			handPoserDeInterSys.UpdateSystem();
			HandPoserDeInterSys handPoserDeInterSys2 = boneTransform2.gameObject.AddComponent<HandPoserDeInterSys>();
			handPoserDeInterSys2.system = this;
			handPoserDeInterSys2.SetAnimator(bodyAnimator);
			handPoserDeInterSys2.InitiateComponent();
			handPoserDeInterSys2.UpdateSystem();
			m_poserDeBone.Add(boneTransform, handPoserDeInterSys);
			m_poserDeBone.Add(boneTransform2, handPoserDeInterSys2);
		}

		protected sealed override void Start()
		{
			base.Start();
			if (base.ik.solver.effectors.Length == 0)
			{
				throw new InvalidOperationException();
			}
			if (base.ik.solver.chain.Length == 0)
			{
				throw new InvalidOperationException();
			}
			m_IKID = m_ikUpdater.IDDeIK(fullBody);
			if (m_IKID < 0)
			{
				throw new InvalidOperationException();
			}
			m_IK_layer = m_ikUpdater.LayerDeIK(fullBody);
			if (m_IK_layer < 0)
			{
				throw new InvalidOperationException();
			}
			int num = m_ikUpdater.InvertLayerDeIK(fullBody);
			if (num < 0 || num >= m_ikUpdater.cantidadDeIKs)
			{
				throw new InvalidOperationException();
			}
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			ILookAtIK componentInChildren = componentInParent.GetComponentInChildren<ILookAtIK>();
			OjosLookAtManager componentInChildren2 = componentInParent.GetComponentInChildren<OjosLookAtManager>();
			if (componentInChildren != null && componentInChildren2 != null)
			{
				lookAt = new InteractionLookAtV2(lookAt, componentInChildren, componentInChildren2, num);
				m_lookAtV2 = (InteractionLookAtV2)lookAt;
			}
		}

		private void M_Updater_update()
		{
			if (base.isActiveAndEnabled)
			{
				base.Update();
			}
		}

		private void M_Updater_lateUpdate(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			bool flag = false;
			if ((PassEventData.esUltimo && paraPass == TipoDePass.ultimo) || PassEventData.index + 1 == (int)paraPass)
			{
				base.LateUpdate();
				flag = true;
			}
			else if (forASinglePass)
			{
				for (int i = 0; i < interactionEffectors.Length; i++)
				{
					((InteractionEffectorV2)interactionEffectors[i]).TemporalResetToDefaults();
				}
			}
			if (flag)
			{
				this.effectorsUpdated?.Invoke(this);
			}
		}

		public InteractionEffectorV2 GetInteractionEffector(FullBodyBipedEffector effector)
		{
			return (InteractionEffectorV2)interactionEffectors.FirstOrDefault((InteractionEffector e) => e.effectorType == effector);
		}

		private void OnEnable()
		{
			m_ikUpdater.onSingleIKUpdatedPass1 += M_ikUpdater_passed;
		}

		private void OnDisable()
		{
			m_currentLookAtPriority = float.MinValue;
			m_ikUpdater.onSingleIKUpdatedPass1 -= M_ikUpdater_passed;
		}

		private void M_ikUpdater_passed(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (!base.isActiveAndEnabled || fullBody == null || IKEventData.id != m_IKID)
			{
				return;
			}
			bool flag = false;
			if ((PassEventData.esUltimo && paraPass == TipoDePass.ultimo) || PassEventData.index + 1 == (int)paraPass)
			{
				for (int i = 0; i < interactionEffectors.Length; i++)
				{
					interactionEffectors[i].OnPostFBBIK();
				}
				flag = true;
			}
			if (flag)
			{
				this.interacted?.Invoke(this);
			}
		}

		public void StopInmediatamente()
		{
			if (!(fullBody == null))
			{
				for (int i = 0; i < interactionEffectors.Length; i++)
				{
					interactionEffectors[i].Stop();
				}
				for (int j = 0; j < interactionEffectors.Length; j++)
				{
					interactionEffectors[j].ResetToDefaults(2.1474836E+09f);
				}
			}
		}

		public void StopInmediatamente(FullBodyBipedEffector effector)
		{
			if (!(fullBody == null))
			{
				InteractionEffector interactionEffector = interactionEffectors.FirstOrDefault((InteractionEffector e) => e.effectorType == effector);
				interactionEffector?.Stop();
				interactionEffector?.ResetToDefaults(2.1474836E+09f);
			}
		}

		protected sealed override void OnInteractionPause_LookAt(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			if (!(interactionObject.lookAtTarget == null))
			{
				InteractionObjectV2Base interactionObjectV2Base = interactionObject as InteractionObjectV2Base;
				if (!interactionObjectV2Base || SameLookAtUser(interactionObjectV2Base))
				{
					base.OnInteractionPause_LookAt(effector, interactionObject);
				}
			}
		}

		protected sealed override void OnInteractionResume_LookAt(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			if (!(interactionObject.lookAtTarget == null))
			{
				InteractionObjectV2Base interactionObjectV2Base = interactionObject as InteractionObjectV2Base;
				if (!interactionObjectV2Base || SameLookAtUser(interactionObjectV2Base))
				{
					base.OnInteractionResume_LookAt(effector, interactionObject);
				}
			}
		}

		protected sealed override void OnInteractionStop_LookAt(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			if (!(interactionObject.lookAtTarget == null))
			{
				InteractionObjectV2Base interactionObjectV2Base = interactionObject as InteractionObjectV2Base;
				if (!interactionObjectV2Base || SameLookAtUser(interactionObjectV2Base))
				{
					base.OnInteractionStop_LookAt(effector, interactionObject);
				}
			}
		}

		protected sealed override void OnLookAtInteraction_LookAt(FullBodyBipedEffector effector, InteractionObject interactionObject)
		{
			if (interactionObject.otherLookAtTarget == null)
			{
				return;
			}
			InteractionObjectV2Base interactionObjectV2Base = interactionObject as InteractionObjectV2Base;
			if ((bool)interactionObjectV2Base)
			{
				if (!PrioridadMayorOIgualQueCurrent(interactionObjectV2Base))
				{
					return;
				}
				lookAt.lerpSpeed = interactionObjectV2Base.lookAtVelocityMod;
			}
			base.OnLookAtInteraction_LookAt(effector, interactionObject);
		}

		private bool SameLookAtUser(InteractionObjectV2Base interactionObject)
		{
			if (interactionObject.otherLookAtTarget == null)
			{
				return false;
			}
			return interactionObject.otherLookAtTarget == m_lookAtV2.ObtenerElLookAtTargetActual();
		}

		private bool PrioridadMayorOIgualQueCurrent(InteractionObjectV2Base interactionObject)
		{
			if (interactionObject.otherLookAtTarget == null)
			{
				return false;
			}
			if (interactionObject.lookAtPriority >= m_currentLookAtPriority || m_lookAtV2.ObtenerElLookAtTargetActual() == null)
			{
				m_currentLookAtPriority = interactionObject.lookAtPriority;
				return true;
			}
			return false;
		}

		public bool EstaInteractuando(FullBodyBipedEffector effectorType)
		{
			InteractionEffectorV2 effector;
			return EstaInteractuandoConV2(effectorType, out effector);
		}

		public bool EstaInteractuandoConV2(FullBodyBipedEffector effectorType, out InteractionEffectorV2 effector)
		{
			effector = null;
			if (!IsValid(log: true))
			{
				return false;
			}
			for (int i = 0; i < interactionEffectors.Length; i++)
			{
				if (interactionEffectors[i].effectorType == effectorType)
				{
					effector = interactionEffectors[i] as InteractionEffectorV2;
					if (effector.inInteraction)
					{
						return effector != null;
					}
					return false;
				}
			}
			return false;
		}

		protected sealed override void OnPreFBBIK()
		{
		}

		protected sealed override void OnPostFBBIK()
		{
		}

		protected sealed override void Update()
		{
		}

		protected sealed override void LateUpdate()
		{
		}
	}
}
