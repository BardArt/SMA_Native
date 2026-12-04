using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.XRays
{
	public abstract class XRayCamera : CustomUpdatedMonobehaviourBase
	{
		public Transform target;

		private Camera m_camera;

		private float m_defaultSize;

		private float m_defaultFar;

		[SerializeField]
		private float sizeMod = 4f;

		[SerializeField]
		private float fovMod = 1f;

		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdateAfterCameraController;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_camera = GetComponentInChildren<Camera>();
			if (m_camera == null)
			{
				throw new ArgumentNullException("m_camera", "m_camera null reference.");
			}
			m_defaultSize = m_camera.orthographicSize;
			m_defaultFar = m_camera.farClipPlane;
			TurnOff();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			TurnOff();
		}

		public sealed override void OnUpdateEvent1()
		{
			if (target == null)
			{
				TurnOff();
				return;
			}
			if (!m_camera.gameObject.activeSelf)
			{
				m_camera.gameObject.SetActive(value: true);
			}
			if (!m_camera.enabled)
			{
				m_camera.enabled = true;
			}
			Vector3 targetPosition = target.position;
			Quaternion targetRotation = target.rotation;
			Vector3 targetScale = target.lossyScale;
			float targetScaleValue = targetScale.Escala();
			Following(ref targetPosition, ref targetRotation, ref targetScale, ref targetScaleValue);
			base.transform.SetPositionAndRotation(targetPosition, targetRotation);
			base.transform.localScale = targetScale;
			float num = m_defaultSize * targetScaleValue;
			float num2 = m_defaultFar * targetScaleValue;
			m_camera.orthographicSize = num;
			m_camera.farClipPlane = num2;
			m_camera.fieldOfView = 2f * Mathf.Atan(num * 0.5f * sizeMod / num2) * 57.29578f * fovMod;
			Followed(targetScaleValue);
		}

		private void TurnOff()
		{
			if (m_camera != null)
			{
				m_camera.orthographicSize = m_defaultSize;
				m_camera.farClipPlane = m_defaultFar;
				m_camera.enabled = false;
				m_camera.gameObject.SetActive(value: false);
			}
		}

		protected abstract void Following(ref Vector3 targetPosition, ref Quaternion targetRotation, ref Vector3 targetScale, ref float targetScaleValue);

		protected abstract void Followed(float targetLossyScaleValue);
	}
}
