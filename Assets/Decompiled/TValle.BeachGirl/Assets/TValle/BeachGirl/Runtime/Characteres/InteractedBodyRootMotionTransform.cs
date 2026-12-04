using System;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Characteres
{
	public class InteractedBodyRootMotionTransform : CustomMonobehaviour
	{
		private IIKUpdater m_IIKUpdater;

		[SerializeField]
		private int m_targetLayer;

		[SerializeField]
		private int m_cameraPitchOffsetAngle = 15;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_RootMotionTransform;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_CameraMotionTransform;

		private AnimatorCharacter m_character;

		public Transform rootMotionTransform => m_RootMotionTransform;

		protected override void AwakeUnityEvent()
		{
			m_character = this.GetComponentEnRoot<AnimatorCharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_IIKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_IIKUpdater != null)
			{
				m_RootMotionTransform = m_character.animatorRootMotionTransform.CreateChild(m_character.animatorRootMotionTransform.name + "_Interacted");
				m_RootMotionTransform.localRotation = Quaternion.identity;
				m_RootMotionTransform.localPosition = Vector3.zero;
				m_RootMotionTransform.localScale = Vector3.one;
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onSingleIKUpdatedPass1 += M_IIKUpdater_passed;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onSingleIKUpdatedPass1 -= M_IIKUpdater_passed;
			}
		}

		private void M_IIKUpdater_passed(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (IKEventData.layer == m_targetLayer && IKEventData.esUltimoDeLayer && PassEventData.esUltimo)
			{
				m_RootMotionTransform.SetPositionAndRotation(m_character.animatorRootMotionTransform.position, m_character.bones.chest.transform.rotation * m_character.bones.chest.offSetToForward);
			}
		}
	}
}
