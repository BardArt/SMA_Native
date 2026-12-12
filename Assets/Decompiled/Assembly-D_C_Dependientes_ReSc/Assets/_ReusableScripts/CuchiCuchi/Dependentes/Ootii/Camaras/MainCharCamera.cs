using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Cameras;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.Camaras
{
	[RequireComponent(typeof(CameraController))]
	public class MainCharCamera : AplicableBehaviour, CurrentMainChar.ICamera
	{
		private class UpdateData
		{
			public float rDeltaTime;

			public int rUpdateIndex;

			public void Clear()
			{
				rDeltaTime = 0f;
				rUpdateIndex = 0;
			}
		}

		[Serializable]
		public class LookAtTargetConfig
		{
			public float lookAtSpeed = 1000f;
		}

		[Serializable]
		public class SmoothConfig
		{
			public float smoothAtStanding = 0.12f;

			public float smoothAtWalkingSpeed_MirandoAdelante = 0.225f;

			public float smoothAtWalkingSpeed_MirandoAbajo = 0.75f;

			public float smoothAtRunningSpeed = 0.8f;

			public float walkingSpeed = 0.8f;

			public float runningSpeed = 3.3f;

			public float incrementandoVelocityChange = float.MaxValue;

			public float disminuyendoVelocityChange = 1f;
		}

		[SerializeField]
		private CurrentMainChar.AnchorMode m_anchorMode;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_smoothWeight = 0.5f;

		[SerializeField]
		private float m_smoothPower = 105f;

		private Vector3 LastLocalViewPoint;

		private bool HasLocalViewPoint;

		private CameraController m_CameraController;

		private Camera m_camera;

		private bool forceReUpdateAnchor;

		private UpdateData m_UpdateData = new UpdateData();

		public SmoothConfig smoothConfig = new SmoothConfig();

		public LookAtTargetConfig lookAtTargetConfig = new LookAtTargetConfig();

		private bool m_flagUpdateAnchorOffset;

		private Transform m_currentAnchor;

		private ICharacterController m_mainController;

		public CurrentMainChar.AnchorMode anchorMode
		{
			get
			{
				return m_anchorMode;
			}
			set
			{
				m_anchorMode = value;
			}
		}

		public Camera camara => m_camera;

		public override int updateEvent2Index => 38;

		public Transform cameraTransform => base.transform;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CameraController = GetComponent<CameraController>();
			if (m_CameraController == null)
			{
				throw new ArgumentNullException("m_CameraController", "m_CameraController null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			forceReUpdateAnchor = true;
			m_camera = GetComponentInChildren<Camera>();
			ForceUpdateMainCharCamera();
			if (Singleton<CurrentMainChar>.IsInScene)
			{
				Singleton<CurrentMainChar>.instance.changed += Instance_changed;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<CurrentMainChar>.IsInScene)
			{
				Singleton<CurrentMainChar>.instance.changed -= Instance_changed;
			}
		}

		private void Instance_changed(MainChar nuevo, MainChar viejo, CurrentMainChar sender)
		{
			if (viejo?.character != null)
			{
				ForceClearMainCharCamera(viejo.character);
			}
			if (nuevo != null)
			{
				ForceUpdateMainCharCamera();
			}
		}

		private void SetCameraOffset()
		{
			if (m_CameraController == null)
			{
				return;
			}
			Character current = MainChar.current;
			if (current == null)
			{
				UpdateAnchor();
				return;
			}
			Transform transform = anchorMode switch
			{
				CurrentMainChar.AnchorMode.animatorRootMotion => ((AnimatorCharacter)current).animatorRootMotionTransform, 
				CurrentMainChar.AnchorMode.interactedRootMotion => ((AnimatorCharacter)current).interactedBodyAnimatorRootMotionTransform, 
				_ => throw new ArgumentOutOfRangeException(anchorMode.ToString()), 
			};
			if (transform != m_CameraController.Anchor)
			{
				m_CameraController.Anchor = transform;
			}
			UpdateAnchor();
			if (transform != null && m_mainController != null && m_flagUpdateAnchorOffset)
			{
				float magnitude = m_mainController.State.Velocity.magnitude;
				float middle;
				if (magnitude > 0f)
				{
					Vector3 centerOfMassUpDirection = MainChar.current.centerOfMassUpDirection;
					float value = Vector3.Dot(cameraTransform.forward, centerOfMassUpDirection);
					value = Mathf.InverseLerp(-0.5f, -1f, value).OutPow(2f);
					middle = Mathf.Lerp(smoothConfig.smoothAtWalkingSpeed_MirandoAdelante, smoothConfig.smoothAtWalkingSpeed_MirandoAbajo, value);
				}
				else
				{
					middle = smoothConfig.smoothAtWalkingSpeed_MirandoAdelante;
				}
				float t = MathfExtension.InverseLerpConMedio(0f, smoothConfig.walkingSpeed * current.escala, smoothConfig.runningSpeed * current.escala, magnitude);
				t = MathfExtension.LerpConMedio(smoothConfig.smoothAtStanding, middle, smoothConfig.smoothAtRunningSpeed, t);
				m_smoothWeight = Mathf.MoveTowards(maxDelta: ((!(t >= m_smoothWeight)) ? smoothConfig.disminuyendoVelocityChange : smoothConfig.incrementandoVelocityChange) * Time.deltaTime, current: m_smoothWeight, target: t);
				var localViewPoint = transform.InverseTransformPoint(current.worldFirstPersonViewPoint);
				float blend = 1f - Mathf.Exp(-m_smoothPower * m_smoothWeight * Time.deltaTime);
				LastLocalViewPoint = HasLocalViewPoint ? Vector3.Lerp(LastLocalViewPoint, localViewPoint, blend) : localViewPoint;
				HasLocalViewPoint = true;
				m_CameraController.AnchorOffset = Vector3.Scale(LastLocalViewPoint, transform.lossyScale);
			}
		}

		public void Ver(Vector3 point)
		{
			Vector3 rForward = point - m_CameraController.Camera.transform.position;
			m_CameraController.SetTargetForward(rForward, lookAtTargetConfig.lookAtSpeed);
		}

		public void ForzarVista(Vector3 point)
		{
			Vector3 rForward = point - m_CameraController.Camera.transform.position;
			m_CameraController.SetTargetForward(rForward, lookAtTargetConfig.lookAtSpeed, rAutoClearTarget: false);
		}

		public void DejarDeForzarVista()
		{
			m_CameraController.ClearTargetForward();
		}

		private void UpdateAnchor()
		{
			if (!forceReUpdateAnchor && !(m_CameraController.Anchor != m_currentAnchor))
			{
				return;
			}
			forceReUpdateAnchor = false;
			HasLocalViewPoint = false;
			m_UpdateData.Clear();
			UnSubscribe();
			m_mainController = null;
			if (m_CameraController.Anchor != null)
			{
				m_mainController = m_CameraController.Anchor.GetComponentEnCharacter<ICharacterController>();
			}
			for (int i = 0; i < m_CameraController.Motors.Count; i++)
			{
				if (m_CameraController.Motors[i] is ViewMotor viewMotor)
				{
					viewMotor.mCharacterController = m_mainController;
				}
			}
			m_currentAnchor = m_CameraController.Anchor;
			if (m_mainController != null)
			{
				ICharacterController mainController = m_mainController;
				mainController.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(mainController.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				Character componentInParent = ((MonoBehaviour)m_mainController).GetComponentInParent<Character>();
				if ((bool)componentInParent)
				{
					componentInParent.SetCamera(base.transform);
					if (CurrentMainCharacter<CurrentMainChar, MainChar>.current.character == componentInParent)
					{
						Singleton<CurrentMainChar>.instance.SetCamera(this);
					}
				}
			}
			m_CameraController.SetManualUpdate();
		}

		private void UnSubscribe()
		{
			if (m_mainController != null)
			{
				ICharacterController mainController = m_mainController;
				mainController.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(mainController.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				Character componentInParent = ((MonoBehaviour)m_mainController).GetComponentInParent<Character>();
				if ((bool)componentInParent)
				{
					componentInParent.ClearCamera();
				}
			}
		}

		public void ForceClearMainCharCamera(Character from)
		{
			Transform animatorRootMotionTransform = ((AnimatorCharacter)from).animatorRootMotionTransform;
			Transform interactedBodyAnimatorRootMotionTransform = ((AnimatorCharacter)from).interactedBodyAnimatorRootMotionTransform;
			if (m_CameraController.Anchor == animatorRootMotionTransform || m_CameraController.Anchor == interactedBodyAnimatorRootMotionTransform)
			{
				Singleton<CurrentMainChar>.instance.ClearCamera();
				UnSubscribe();
				m_mainController = null;
				m_CameraController.Anchor = null;
				m_CameraController.OnPostLateUpdate = null;
				m_currentAnchor = null;
			}
		}

		public void ForceUpdateMainCharCamera()
		{
			if (m_CameraController?.Anchor != null)
			{
				m_mainController = m_CameraController.Anchor.GetComponentEnCharacter<ICharacterController>();
			}
			if (m_mainController == null)
			{
				return;
			}
			Character componentInParent = ((MonoBehaviour)m_mainController).GetComponentInParent<Character>();
			if ((bool)componentInParent)
			{
				componentInParent.SetCamera(base.transform);
				if (CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character == componentInParent)
				{
					Singleton<CurrentMainChar>.instance.SetCamera(this);
				}
			}
		}

		private void OnControllerLateUpdate(ICharacterController rController, float rDeltaTime, int rUpdateIndex)
		{
			m_UpdateData.rDeltaTime = rDeltaTime;
			m_UpdateData.rUpdateIndex = rUpdateIndex;
		}

		public sealed override void OnUpdateEvent2()
		{
			try
			{
				m_flagUpdateAnchorOffset = true;
				UpdateCamera();
			}
			finally
			{
				m_flagUpdateAnchorOffset = false;
			}
		}

		public void UpdateCamera()
		{
			SetCameraOffset();
			if (m_mainController != null)
			{
				float deltaTime = m_UpdateData.rDeltaTime > 0f ? m_UpdateData.rDeltaTime : Time.deltaTime;
				m_CameraController.ManualUpdate(m_mainController, deltaTime, m_UpdateData.rUpdateIndex);
			}
		}
	}
}
