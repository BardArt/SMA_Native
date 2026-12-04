using System;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.CustomTargets;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets
{
	public class InteractionTargetTValle : CustomUpdatedMonobehaviourBase
	{
		[Tooltip("The type of the FBBIK effector.")]
		public CustomBipedEffector effectorType;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_esBendGoal;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_localPosition;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_localRotation;

		public bool esBendGoalV2;

		public bool esBendGoalAlwaysForced;

		public float bendGoalErrorCorrctionDistance = 0.25f;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_esBendGoalV2Initiated;

		[ReadOnlyUI]
		[SerializeField]
		private InteractionSkeletonRoot m_InteractionSkeletonRoot;

		[ReadOnlyUI]
		[SerializeField]
		private InteractionTarget m_shoulderOrMusleTarget;

		[ReadOnlyUI]
		[SerializeField]
		private InteractionTarget m_handOrFeetTarget;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_lastMiddlePoint;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_lastBendGoalDirection;

		public Vector3 bendGoalV2Position
		{
			get
			{
				if (!m_esBendGoalV2Initiated)
				{
					effectorType.GetBendGoal(out var shoulderOrMuscle, out var handOrFeet);
					m_InteractionSkeletonRoot = GetComponentInParent<InteractionSkeletonRoot>();
					InteractionTarget[] componentsInChildren = m_InteractionSkeletonRoot.GetComponentsInChildren<InteractionTarget>();
					m_shoulderOrMusleTarget = componentsInChildren.FirstOrDefault((InteractionTarget interactionTarget) => interactionTarget.effectorType == shoulderOrMuscle);
					m_handOrFeetTarget = componentsInChildren.FirstOrDefault((InteractionTarget interactionTarget) => interactionTarget.effectorType == handOrFeet);
					m_esBendGoalV2Initiated = true;
				}
				m_lastMiddlePoint = Math3d.ProjectPointOnLineSegment(m_handOrFeetTarget.transform.position, m_shoulderOrMusleTarget.transform.position, base.transform.position);
				m_lastBendGoalDirection = base.transform.position - m_lastMiddlePoint;
				float magnitude = m_lastBendGoalDirection.magnitude;
				float num = bendGoalErrorCorrctionDistance * m_InteractionSkeletonRoot.transform.localScale.Escala();
				if (m_lastBendGoalDirection.magnitude < num)
				{
					float t = Mathf.InverseLerp(0f, num, magnitude);
					m_lastBendGoalDirection = Vector3.Slerp(base.transform.forward * num, m_lastBendGoalDirection, t).normalized * num;
				}
				return m_lastMiddlePoint + m_lastBendGoalDirection;
			}
		}

		[Obsolete("", true)]
		public Vector3 localPositionFromBodyTarget
		{
			get
			{
				throw new NotSupportedException("esto no sirve ya q al intentar aplicar alguna pose local, el fix transforms arruina todo");
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_esBendGoal)
			{
				base.transform.position = base.transform.parent.TransformPoint(m_localPosition);
				base.transform.rotation = base.transform.parent.rotation * m_localRotation;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		public void SetGoals(Vector3 worldPosition, Quaternion rotation)
		{
			if (!Application.isEditor || Application.isPlaying)
			{
				throw new NotSupportedException();
			}
			m_esBendGoal = true;
			m_localPosition = base.transform.parent.InverseTransformPoint(worldPosition);
			m_localRotation = Quaternion.Inverse(base.transform.parent.rotation) * rotation;
		}

		private void OnDrawGizmosSelected()
		{
			if (esBendGoalV2 && m_esBendGoalV2Initiated)
			{
				Gizmos.color = Color.cyan;
				Gizmos.DrawLine(m_handOrFeetTarget.transform.position, m_shoulderOrMusleTarget.transform.position);
				Gizmos.DrawSphere(m_handOrFeetTarget.transform.position, 0.01f);
				Gizmos.DrawSphere(m_shoulderOrMusleTarget.transform.position, 0.01f);
				DebugExtension.DrawArrow(m_lastMiddlePoint, m_lastBendGoalDirection, Color.cyan);
			}
		}
	}
}
