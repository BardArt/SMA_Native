using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Base.Globales.Runtime.Cameras
{
	[RequireComponent(typeof(Camera))]
	public sealed class GameCamera : CustomMonobehaviour
	{
		public bool awakeAsMain;

		private Camera m_Camera;

		public Camera camera => m_Camera;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
			Singleton<GameActiveCamerasController>.instance.AddCamera(m_Camera);
			if (awakeAsMain)
			{
				Singleton<GameActiveCamerasController>.instance.ActivateAsMain(camera);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<GameActiveCamerasController>.IsInScene)
			{
				Singleton<GameActiveCamerasController>.instance.RemoveCamera(m_Camera);
			}
		}

		public void ActivateAsMain()
		{
			if (base.isDestroyed)
			{
				throw new InvalidOperationException();
			}
			if (!base.isActiveAndEnabled)
			{
				base.gameObject.SetActive(value: true);
				base.enabled = true;
			}
			if (!base.isActiveAndEnabled)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
