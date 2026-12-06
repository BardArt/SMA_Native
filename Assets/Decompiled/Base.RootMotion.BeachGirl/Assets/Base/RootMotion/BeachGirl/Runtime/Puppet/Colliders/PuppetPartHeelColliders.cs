using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.HighHeelScripts;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Colliders
{
	public class PuppetPartHeelColliders : CustomMonobehaviour
	{
		[SerializeField]
		private Side m_side;

		[SerializeField]
		private BoxCollider m_heelCollider;

		[SerializeField]
		private BoxCollider m_toeCollider;

		private FemaleHighHeelSystem m_FemaleHighHeelSystem;

		private Rigidbody m_partBody;

		private Vector3 m_LocalForward;

		private float m_defaultHeelColliderHeight;

		private float m_defaultHeelColliderOffset;

		private Vector3 m_defaultHeelColliderSize;

		private Vector3 m_defaultHeelColliderCenter;

		private float m_defaultToeColliderHeight;

		private float m_defaultToeColliderOffset;

		private Vector3 m_defaultToeColliderSize;

		private Vector3 m_defaultToeColliderCenter;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_heelCollider == null)
			{
				throw new ArgumentNullException("m_heelCollider", "m_heelCollider null reference.");
			}
			if (m_toeCollider == null)
			{
				throw new ArgumentNullException("m_toeCollider", "m_toeCollider null reference.");
			}
			m_FemaleHighHeelSystem = this.GetComponentEnRoot<FemaleHighHeelSystem>();
			if (m_FemaleHighHeelSystem == null)
			{
				throw new ArgumentNullException("m_FemaleHighHeelSystem", "m_FemaleHighHeelSystem null reference.");
			}
			m_partBody = GetComponentInParent<Rigidbody>();
			if (m_partBody == null)
			{
				throw new ArgumentNullException("m_partBody", "m_partBody null reference.");
			}
			Animator bodyAnimator = (this.GetComponentEnRoot<ICharacter>() ?? throw new ArgumentNullException("m_character", "m_character null reference.")).bodyAnimator;
			m_LocalForward = base.transform.InverseTransformDirection(bodyAnimator.transform.forward);
			m_defaultHeelColliderHeight = m_heelCollider.center.y + m_heelCollider.size.y * 0.5f;
			m_defaultHeelColliderOffset = m_heelCollider.center.y - m_heelCollider.size.y * 0.5f;
			m_defaultHeelColliderSize = m_heelCollider.size;
			m_defaultHeelColliderCenter = m_heelCollider.center;
			m_defaultToeColliderHeight = m_toeCollider.center.y + m_toeCollider.size.y * 0.5f;
			m_defaultToeColliderOffset = m_toeCollider.center.y - m_toeCollider.size.y * 0.5f;
			m_defaultToeColliderSize = m_toeCollider.size;
			m_defaultToeColliderCenter = m_toeCollider.center;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_FemaleHighHeelSystem.isStared)
			{
				M_FemaleHighHeelSystem_highHeelHeightUpdated(m_FemaleHighHeelSystem);
			}
			m_FemaleHighHeelSystem.highHeelHeightUpdated += M_FemaleHighHeelSystem_highHeelHeightUpdated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_FemaleHighHeelSystem)
			{
				m_FemaleHighHeelSystem.highHeelHeightUpdated -= M_FemaleHighHeelSystem_highHeelHeightUpdated;
			}
		}

		private void M_FemaleHighHeelSystem_highHeelHeightUpdated(FemaleHighHeelSystem obj)
		{
			Vector3 vector;
			Vector3 vector2;
			switch (m_side)
			{
			case Side.L:
				vector = m_FemaleHighHeelSystem.heelLBone.InverseTransformDirection(m_FemaleHighHeelSystem.GetVirtualDownDirectionFromHeelL());
				vector2 = m_FemaleHighHeelSystem.heelLBone.InverseTransformDirection(m_FemaleHighHeelSystem.GetDownDirectionFromToesL());
				break;
			case Side.R:
				vector = m_FemaleHighHeelSystem.heelRBone.InverseTransformDirection(m_FemaleHighHeelSystem.GetVirtualDownDirectionFromHeelR());
				vector2 = m_FemaleHighHeelSystem.heelRBone.InverseTransformDirection(m_FemaleHighHeelSystem.GetDownDirectionFromToesR());
				break;
			default:
				throw new ArgumentOutOfRangeException(m_side.ToString());
			}
			Vector3 heelEnd = vector * m_FemaleHighHeelSystem.currentHeelLocalTotalHeight;
			Vector3 heelDirection = heelEnd - m_heelCollider.transform.localPosition;
			if (heelDirection != Vector3.zero)
			{
				m_heelCollider.transform.localRotation = Quaternion.LookRotation(heelDirection, m_LocalForward) * Quaternion.AngleAxis(-90f, Vector3.right);
			}
			Vector3 toeDirection = vector2 * m_FemaleHighHeelSystem.currentToeLocalTotalHeight;
			if (toeDirection != Vector3.zero)
			{
				m_toeCollider.transform.localRotation = Quaternion.LookRotation(toeDirection, m_LocalForward) * Quaternion.AngleAxis(-90f, Vector3.right);
			}
			Vector3 a = Vector3.up * m_defaultHeelColliderHeight;
			Vector3 b = m_heelCollider.transform.InverseTransformPoint(base.transform.TransformPoint(heelEnd)) + Vector3.up * m_defaultHeelColliderOffset;
			Vector3 defaultHeelColliderSize = m_defaultHeelColliderSize;
			defaultHeelColliderSize.y = Vector3.Distance(a, b);
			Vector3 defaultHeelColliderCenter = m_defaultHeelColliderCenter;
			defaultHeelColliderCenter.y = 0f - defaultHeelColliderSize.y * 0.5f + m_defaultHeelColliderHeight;
			m_heelCollider.center = defaultHeelColliderCenter;
			m_heelCollider.size = defaultHeelColliderSize;
			Vector3 defaultToeColliderSize = m_defaultToeColliderSize;
			defaultToeColliderSize.y += m_FemaleHighHeelSystem.currentRealToeLocalHeight;
			Vector3 defaultToeColliderCenter = m_defaultToeColliderCenter;
			defaultToeColliderCenter.y = 0f - defaultToeColliderSize.y * 0.5f + m_defaultToeColliderHeight;
			m_toeCollider.center = defaultToeColliderCenter;
			m_toeCollider.size = defaultToeColliderSize;
		}
	}
}
