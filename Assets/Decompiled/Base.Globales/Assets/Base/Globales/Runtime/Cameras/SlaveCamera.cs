using System;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Base.Globales.Runtime.Cameras
{
	public sealed class SlaveCamera : CustomUpdatedMonobehaviourBase
	{
		private Camera m_masterCamera;

		private Camera m_selfCamera;

		[SerializeField]
		private bool m_ignorarCullingMask;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_selfCamera = GetComponent<Camera>();
			m_masterCamera = (from c in GetComponentsInParent<Camera>()
				where c != m_selfCamera
				select c).FirstOrDefault();
			if (m_masterCamera == null)
			{
				throw new ArgumentNullException("m_masterCamera", "m_masterCamera null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_selfCamera.enabled != m_masterCamera.enabled)
			{
				m_selfCamera.enabled = m_masterCamera.enabled;
			}
			if (m_selfCamera.enabled)
			{
				if (!m_ignorarCullingMask && m_selfCamera.cullingMask != m_masterCamera.cullingMask)
				{
					m_selfCamera.cullingMask = m_masterCamera.cullingMask;
				}
				if (m_selfCamera.nearClipPlane != m_masterCamera.nearClipPlane)
				{
					m_selfCamera.nearClipPlane = m_masterCamera.nearClipPlane;
				}
				if (m_selfCamera.farClipPlane != m_masterCamera.farClipPlane)
				{
					m_selfCamera.farClipPlane = m_masterCamera.farClipPlane;
				}
				if (m_selfCamera.fieldOfView != m_masterCamera.fieldOfView)
				{
					m_selfCamera.fieldOfView = m_masterCamera.fieldOfView;
				}
			}
		}
	}
}
