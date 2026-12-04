using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using Assets._ReusableScripts.Miscellaneous;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Followers
{
	[RequireComponent(typeof(InteractionObjectV2Base))]
	public abstract class InterObjIKPassMatrixFollower : IKPassMatrixFollower
	{
		public bool onlyFollowBeforeStartInteraction;

		protected InteractionObjectV2Base m_object;

		protected Interaccion m_Interaccion;

		[ReadOnlyUI]
		[SerializeField]
		protected int m_ikIdOfInteraction = -1;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_flagFirstFollowFromThisInteraction;

		private static Vector3 m_tempPosition;

		private static Quaternion m_tempRotation;

		private static Vector3 m_tempScale;

		protected override void AwakeUnityEvent()
		{
			m_object = GetComponentInParent<InteractionObjectV2Base>();
			m_Interaccion = GetComponentInParent<Interaccion>();
			if (m_object == null)
			{
				throw new ArgumentNullException("m_object", "m_object null reference.");
			}
			if (m_Interaccion == null)
			{
				throw new ArgumentNullException("m_Interaccion", "m_Interaccion null reference.");
			}
			m_internalUsePhysicsIKUpdated = false;
			m_object.stared += OnInteractionStared;
			m_object.stoped += OnInteractionStoped;
			m_Interaccion.checkingPuedeEjecutarse += M_Interaccion_checkingPuedeEjecutarse;
			m_Interaccion.checkedPuedeEjecutarse += M_Interaccion_checkedPuedeEjecutarse;
			base.AwakeUnityEvent();
		}

		public void Init()
		{
			if (m_InitType != InitType.custom)
			{
				throw new InvalidOperationException();
			}
			InitTransformTarget();
		}

		protected abstract void LoadTarget();

		protected override void InitTransformTarget()
		{
			LoadTarget();
			base.InitTransformTarget();
			if (m_object.interacting && m_ikIdOfInteraction < 0)
			{
				OnInteractionStared(m_object, m_object.lastUsedInteractionSystem);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_object != null)
			{
				m_object.stared -= OnInteractionStared;
				m_object.stoped -= OnInteractionStoped;
			}
			if (m_Interaccion != null)
			{
				m_Interaccion.checkingPuedeEjecutarse -= M_Interaccion_checkingPuedeEjecutarse;
				m_Interaccion.checkedPuedeEjecutarse -= M_Interaccion_checkedPuedeEjecutarse;
			}
		}

		private void M_Interaccion_checkingPuedeEjecutarse(Interaccion obj)
		{
			if (!onlyFollowBeforeStartInteraction)
			{
				m_tempPosition = base.transform.position;
				m_tempRotation = base.transform.rotation;
				m_tempScale = base.transform.localScale;
			}
			m_flagFirstFollowFromThisInteraction = true;
			Follow();
		}

		private void M_Interaccion_checkedPuedeEjecutarse(Interaccion obj)
		{
			if (!onlyFollowBeforeStartInteraction)
			{
				base.transform.localScale = m_tempScale;
				base.transform.SetPositionAndRotation(m_tempPosition, m_tempRotation);
			}
		}

		protected override bool CanFollow()
		{
			bool flagFirstFollowFromThisInteraction = m_flagFirstFollowFromThisInteraction;
			m_flagFirstFollowFromThisInteraction = false;
			if (!base.CanFollow())
			{
				return false;
			}
			if (onlyFollowBeforeStartInteraction && !flagFirstFollowFromThisInteraction)
			{
				return false;
			}
			return true;
		}

		private void OnInteractionStared(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			if (obj.lastUsedInteractionSystem == null)
			{
				Debug.LogWarning("InteractionObject no contiene ningun InteractionSystem", this);
				ikId = (m_ikIdOfInteraction = -1);
				m_internalUsePhysicsIKUpdated = false;
			}
			else if (obj.lastUsedInteractionSystem.ik == null)
			{
				Debug.LogWarning("InteractionSystem no contiene ningun IK", this);
				ikId = (m_ikIdOfInteraction = -1);
				m_internalUsePhysicsIKUpdated = false;
			}
			else
			{
				ikId = (m_ikIdOfInteraction = m_updater.IDDeIK(obj.lastUsedInteractionSystem.ik));
				m_internalUsePhysicsIKUpdated = true;
			}
		}

		private void OnInteractionStoped(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			ikId = (m_ikIdOfInteraction = -1);
			m_internalUsePhysicsIKUpdated = false;
		}
	}
}
