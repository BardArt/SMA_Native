using System;
using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.Runtime;
using Battlehub.RTCommon;
using Battlehub.RTHandles;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime.IK
{
	[RequireComponent(typeof(LimbIK))]
	public sealed class LimbIKDeCustomPose : CustomMonobehaviour
	{
		public bool pinHandOrFeet = true;

		[SerializeField]
		private GizmoDeBone[] m_pinOnBonesMove;

		[SerializeField]
		private GizmoDeBone m_armsOrLegs;

		[SerializeField]
		private GizmoDeBone m_forearmsOrCalf;

		[SerializeField]
		private GizmoDeBone m_handOrFeet;

		[SerializeField]
		private GizmoDeBone m_ElbowOrKnee;

		private PrepararCustomPoseOnEditMode m_PrepararCustomPoseOnEditMode;

		private IRTE m_editor;

		private LimbIK m_LimbIK;

		public Transform bendGoal => m_LimbIK.solver.bendGoal;

		public Transform target => m_LimbIK.solver.target;

		public GizmoDeBone armsOrLegs => m_armsOrLegs;

		public GizmoDeBone handOrFeet => m_handOrFeet;

		public GizmoDeBone elbowOrKnee => m_ElbowOrKnee;

		public IReadOnlyList<GizmoDeBone> pinOnBonesMove => m_pinOnBonesMove;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_editor = IOC.Resolve<IRTE>();
			m_LimbIK = GetComponent<LimbIK>();
			if (!m_LimbIK.esSolverIniciado)
			{
				m_LimbIK.InitiateComponent();
			}
			m_LimbIK.enabled = false;
			m_LimbIK.fixTransforms = false;
			if (m_handOrFeet == null)
			{
				throw new ArgumentNullException("m_handsOrFeet", "m_handsOrFeet null reference.");
			}
			if (m_ElbowOrKnee == null)
			{
				throw new ArgumentNullException("m_ElbowOrKnee", "m_ElbowOrKnee null reference.");
			}
			m_PrepararCustomPoseOnEditMode = GetComponentInParent<PrepararCustomPoseOnEditMode>();
			if (m_PrepararCustomPoseOnEditMode == null)
			{
				throw new ArgumentNullException("m_PrepararCustomPoseOnEditMode", "m_PrepararCustomPoseOnEditMode null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_editor.Undo.UndoCompleted += Undo_UndoCompleted;
			m_editor.Undo.RedoCompleted += Undo_RedoCompleted;
			m_PrepararCustomPoseOnEditMode.onPoseLoaded += M_PrepararCustomPoseOnEditMode_onPoseLoaded;
			m_armsOrLegs.rotating += Limbs_rotating;
			m_forearmsOrCalf.rotating += Limbs_rotating;
			m_handOrFeet.rotating += Limbs_rotating;
			m_handOrFeet.draggingPosition += M_handsOrFeet_draggingPosition;
			m_handOrFeet.recordedTransformBegin += M_handsOrFeet_recordedTransformBegin;
			m_handOrFeet.recordingTransformEnd += M_handsOrFeet_recordingTransformEnd;
			m_ElbowOrKnee.draggingPosition += M_ElbowOrKnee_draggingPosition;
			m_ElbowOrKnee.recordedTransformBegin += M_ElbowOrKnee_recordedTransformBegin;
			m_ElbowOrKnee.recordingTransformEnd += M_ElbowOrKnee_recordingTransformEnd;
			for (int i = 0; i < m_pinOnBonesMove.Length; i++)
			{
				GizmoDeBone obj = m_pinOnBonesMove[i];
				obj.draggingPosition += PinBone_draggingPosition;
				obj.rotating += PinBone_draggingPosition;
				obj.recordingTransformBegin += PinBone_recordingTransformBegin;
				obj.recordedTransformEnd += PinBone_recordedTransformEnd;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_editor?.Undo != null)
			{
				m_editor.Undo.UndoCompleted -= Undo_UndoCompleted;
				m_editor.Undo.RedoCompleted -= Undo_RedoCompleted;
			}
			if (m_PrepararCustomPoseOnEditMode != null)
			{
				m_PrepararCustomPoseOnEditMode.onPoseLoaded -= M_PrepararCustomPoseOnEditMode_onPoseLoaded;
			}
			if (m_armsOrLegs != null)
			{
				m_armsOrLegs.rotating -= Limbs_rotating;
			}
			if (m_forearmsOrCalf != null)
			{
				m_forearmsOrCalf.rotating -= Limbs_rotating;
			}
			if (m_handOrFeet != null)
			{
				m_handOrFeet.rotating -= Limbs_rotating;
				m_handOrFeet.draggingPosition -= M_handsOrFeet_draggingPosition;
				m_handOrFeet.recordedTransformBegin -= M_handsOrFeet_recordedTransformBegin;
				m_handOrFeet.recordingTransformEnd -= M_handsOrFeet_recordingTransformEnd;
			}
			if (m_ElbowOrKnee != null)
			{
				m_ElbowOrKnee.draggingPosition -= M_ElbowOrKnee_draggingPosition;
				m_ElbowOrKnee.recordedTransformBegin -= M_ElbowOrKnee_recordedTransformBegin;
				m_ElbowOrKnee.recordingTransformEnd -= M_ElbowOrKnee_recordingTransformEnd;
			}
			for (int i = 0; i < m_pinOnBonesMove.Length; i++)
			{
				GizmoDeBone gizmoDeBone = m_pinOnBonesMove[i];
				if (gizmoDeBone != null)
				{
					gizmoDeBone.draggingPosition -= PinBone_draggingPosition;
					gizmoDeBone.rotating -= PinBone_draggingPosition;
					gizmoDeBone.recordingTransformBegin -= PinBone_recordingTransformBegin;
					gizmoDeBone.recordedTransformEnd -= PinBone_recordedTransformEnd;
				}
			}
		}

		private void Undo_RedoCompleted()
		{
			FollowBones();
		}

		private void Undo_UndoCompleted()
		{
			FollowBones();
		}

		private void Limbs_rotating(BaseHandle.BaseHandleTraslatingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			FollowBones();
		}

		private void M_PrepararCustomPoseOnEditMode_onPoseLoaded(PrepararCustomPoseOnEditMode obj)
		{
			FollowBones();
		}

		private void PinBone_draggingPosition(BaseHandle.BaseHandleTraslatingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			OnDraggingToPinBones(pinElbowOrKnee: true);
		}

		public void OnDraggingToPinBones(bool pinElbowOrKnee)
		{
			if (m_LimbIK.enabled)
			{
				m_LimbIK.enabled = false;
			}
			if (m_LimbIK.fixTransforms)
			{
				m_LimbIK.fixTransforms = false;
			}
			if (pinHandOrFeet)
			{
				if (!pinElbowOrKnee)
				{
					m_LimbIK.solver.bendGoal.SetPositionAndRotation(m_ElbowOrKnee.transform.position, m_ElbowOrKnee.transform.rotation);
				}
				UpdateLimbIK();
			}
			else
			{
				FollowBones();
			}
		}

		private void M_handsOrFeet_draggingPosition(BaseHandle.BaseHandleTraslatingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			if (m_LimbIK.enabled)
			{
				m_LimbIK.enabled = false;
			}
			if (m_LimbIK.fixTransforms)
			{
				m_LimbIK.fixTransforms = false;
			}
			FollowBones();
			arg1.Abort();
			m_LimbIK.solver.target.position += arg1.offset;
			UpdateLimbIK();
		}

		private void M_ElbowOrKnee_draggingPosition(BaseHandle.BaseHandleTraslatingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			if (m_LimbIK.enabled)
			{
				m_LimbIK.enabled = false;
			}
			if (m_LimbIK.fixTransforms)
			{
				m_LimbIK.fixTransforms = false;
			}
			FollowBones();
			arg1.Abort();
			m_LimbIK.solver.bendGoal.position += arg1.offset;
			UpdateLimbIK();
		}

		public void FollowBones()
		{
			m_LimbIK.solver.target.SetPositionAndRotation(m_handOrFeet.transform.position, m_handOrFeet.transform.rotation);
			m_LimbIK.solver.bendGoal.SetPositionAndRotation(m_ElbowOrKnee.transform.position, m_ElbowOrKnee.transform.rotation);
		}

		public void OnForceDragging()
		{
			if (m_LimbIK.enabled)
			{
				m_LimbIK.enabled = false;
			}
			if (m_LimbIK.fixTransforms)
			{
				m_LimbIK.fixTransforms = false;
			}
			UpdateLimbIK();
		}

		private void M_handsOrFeet_recordedTransformBegin(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			arg1.Add(m_LimbIK.solver.bone2.transform);
			arg1.Add(m_LimbIK.solver.bone1.transform);
		}

		private void M_handsOrFeet_recordingTransformEnd(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			arg1.Add(m_LimbIK.solver.bone1.transform);
			arg1.Add(m_LimbIK.solver.bone2.transform);
		}

		private void M_ElbowOrKnee_recordedTransformBegin(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			arg1.Add(m_LimbIK.solver.bone3.transform);
			arg1.Add(m_LimbIK.solver.bone2.transform);
			arg1.Add(m_LimbIK.solver.bone1.transform);
		}

		private void M_ElbowOrKnee_recordingTransformEnd(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			arg1.Add(m_LimbIK.solver.bone1.transform);
			arg1.Add(m_LimbIK.solver.bone2.transform);
			arg1.Add(m_LimbIK.solver.bone3.transform);
		}

		private void PinBone_recordedTransformEnd(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			arg1.Add(m_LimbIK.solver.bone1.transform);
			arg1.Add(m_LimbIK.solver.bone2.transform);
			arg1.Add(m_LimbIK.solver.bone3.transform);
		}

		private void PinBone_recordingTransformBegin(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2, GizmoDeBone arg3)
		{
			arg1.Add(m_LimbIK.solver.bone3.transform);
			arg1.Add(m_LimbIK.solver.bone2.transform);
			arg1.Add(m_LimbIK.solver.bone1.transform);
		}

		public void UpdateLimbIK()
		{
			m_LimbIK.FixTransformsTValle();
			m_LimbIK.UpdateSolverTValle();
		}
	}
}
