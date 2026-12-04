using System.Collections;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Cameras
{
	[RequireComponent(typeof(Camera))]
	public class CameraControlRenderingRate : CustomMonobehaviour
	{
		public float updatesPerSecond = 20f;

		private CoroutineCapsule m_renderingCourutine;

		private Camera m_Camera;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
			m_renderingCourutine = new CoroutineCapsule(this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = false
			});
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_renderingCourutine.Start(CustomRateRenderCamera());
		}

		private IEnumerator CustomRateRenderCamera()
		{
			WaitForSeconds w = new WaitForSeconds(1f / updatesPerSecond);
			while (true)
			{
				yield return w;
				m_Camera.enabled = false;
				m_Camera.Render();
			}
		}
	}
}
