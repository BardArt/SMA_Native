using System;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public sealed class HandConstraintPositionOnFingerPenetration : CustomMonobehaviour
	{
		[Serializable]
		public class LimitConfig
		{
			public float coneAngleHorizontal = 75f;

			public float coneAngleVertical = 35f;

			public float rotationAngle = 5f;
		}

		public bool debugDrawCone;

		public bool debugDrawDirection;

		public bool fixPosition = true;

		public bool fixRotation = true;

		public float distance = 9999999f;

		public float inRestoreTime = 6f;

		public float offsetInVelocityInPower = 2f;

		public float offsetInVelocity = 300f;

		public LimitConfig limitConfig = new LimitConfig();

		public float offsetRestoreVelocity = 2f;

		private float m_currentInVelocity;

		private FingerPhyscisController m_FingerPhyscisController;

		private HandCameraControllerV2 m_HandCameraControllerV2;

		private Finger m_finger;

		[SerializeField]
		private Vector3 m_lastCorrectionOffset_Position;

		[SerializeField]
		private Vector3 m_currentCorrectionOffset_Position;

		[SerializeField]
		private float m_lastCorrectionOffset_Rotation;

		[SerializeField]
		private float m_currentCorrectionOffset_Rotation;

		private Quaternion m_rotationResultado;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_HandCameraControllerV2 = this.GetComponentEnRoot<HandCameraControllerV2>();
			if (m_HandCameraControllerV2 == null)
			{
				throw new ArgumentNullException("m_HandCameraControllerV2", "m_HandCameraControllerV2 null reference.");
			}
			m_finger = this.GetComponentEnRoot<Finger>();
			if (m_finger == null)
			{
				throw new ArgumentNullException("m_finger", "m_finger null reference.");
			}
			m_FingerPhyscisController = this.GetComponentEnRoot<FingerPhyscisController>();
			if (m_FingerPhyscisController == null)
			{
				throw new ArgumentNullException("m_FingerPhyscisController", "m_FingerPhyscisController null reference.");
			}
			m_HandCameraControllerV2.updatingHandPosition += M_HandCameraControllerV2_updatingHandPosition;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_HandCameraControllerV2)
			{
				m_HandCameraControllerV2.updatingHandPosition -= M_HandCameraControllerV2_updatingHandPosition;
			}
		}

		private void M_HandCameraControllerV2_updatingHandPosition(ref Vector3 targetWorldPosition, ref Quaternion targetWorldRotation, Transform handBone, Transform pose, HandCameraControllerV2 sender)
		{
			HolePointsDataCollector component;
			bool flag;
			if (base.isActiveAndEnabled && m_finger.IsPenetratingHole(out var hole) && (component = hole.GetComponent<HolePointsDataCollector>()) != null)
			{
				flag = true;
				Vector3 vector = component.worldEntradaPosition + component.worldOutHoleDirection * (m_finger.worldMaxWidth * 0.5f);
				if (fixPosition)
				{
					Vector3 vector2 = Matrix4x4.TRS(targetWorldPosition, targetWorldRotation, Vector3.one).MultiplyPoint3x4(m_FingerPhyscisController.fingerBoneInitialLocalPosition);
					Math3dTvalle.GetVerticalAndHorizontalAngleOnPlane(out var _, out var horizontal, component.worldOutHoleDirection, component.worldUpHoleDirection, vector, vector2);
					float t = Mathf.InverseLerp(0f, 90f, horizontal);
					Vector3 b = Math3dTvalle.ProjectPointInsideCone(component.worldOutHoleDirection, vector, limitConfig.coneAngleHorizontal, distance, vector2);
					Vector3 vector3 = Vector3.Slerp(Math3dTvalle.ProjectPointInsideCone(component.worldOutHoleDirection, vector, limitConfig.coneAngleVertical, distance, vector2), b, t);
					_ = debugDrawCone;
					Vector3 b2 = Math3dTvalle.ProjectPointInsideCone(component.worldOutHoleDirection, vector, limitConfig.coneAngleHorizontal, distance, targetWorldPosition);
					Vector3 vector4 = Vector3.Slerp(Math3dTvalle.ProjectPointInsideCone(component.worldOutHoleDirection, vector, limitConfig.coneAngleVertical, distance, targetWorldPosition), b2, t);
					m_lastCorrectionOffset_Position = vector3 - vector2 + (vector4 - targetWorldPosition);
					_ = debugDrawCone;
				}
				if (fixRotation)
				{
					Quaternion quaternion = targetWorldRotation * m_FingerPhyscisController.armatureRotationOffset;
					Vector3 upwards = quaternion * Vector3.up;
					Quaternion quaternion2 = Quaternion.LookRotation(-component.worldOutHoleDirection, upwards);
					Quaternion rotation = Quaternion.LookRotation(m_FingerPhyscisController.fingerPhysicsInitialLocalPosition);
					quaternion2 *= Quaternion.Inverse(rotation);
					quaternion2 *= Quaternion.Inverse(m_FingerPhyscisController.armatureRotationOffset);
					quaternion *= Quaternion.Inverse(m_FingerPhyscisController.armatureRotationOffset);
					m_rotationResultado = Quaternion.RotateTowards(quaternion2, quaternion, limitConfig.rotationAngle);
					m_lastCorrectionOffset_Rotation = 1f;
					_ = debugDrawDirection;
				}
				m_currentInVelocity = Mathf.MoveTowards(m_currentInVelocity, 1f, Time.deltaTime / inRestoreTime);
			}
			else
			{
				flag = false;
				m_lastCorrectionOffset_Position = Vector3.zero;
				m_lastCorrectionOffset_Rotation = 0f;
				m_currentInVelocity = 0f;
			}
			float num = m_currentInVelocity.InPow(offsetInVelocityInPower);
			float num2 = ((!flag) ? offsetRestoreVelocity : (num * offsetInVelocity));
			m_currentCorrectionOffset_Position = Vector3.MoveTowards(m_currentCorrectionOffset_Position, m_lastCorrectionOffset_Position, Time.deltaTime * 0.1f * num2);
			m_currentCorrectionOffset_Rotation = Mathf.MoveTowards(m_currentCorrectionOffset_Rotation, m_lastCorrectionOffset_Rotation, Time.deltaTime * num2);
			targetWorldPosition += m_currentCorrectionOffset_Position;
			targetWorldRotation = Quaternion.Lerp(targetWorldRotation, m_rotationResultado, m_currentCorrectionOffset_Rotation);
		}
	}
}
