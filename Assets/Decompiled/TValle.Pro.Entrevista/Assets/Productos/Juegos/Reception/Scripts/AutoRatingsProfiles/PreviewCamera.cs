using TValleCustomClases;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	[RequireComponent(typeof(Camera))]
	public class PreviewCamera : CustomMonobehaviour
	{
		private Camera m_Camera;

		private CoolDown m_coolDown = new CoolDown();

		[SerializeField]
		private bool m_flagRenderAFrame;

		public float delay = 0.1f;

		public float duration = 1f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Camera.enabled = false;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			RenderPipelineManager.endCameraRendering += RenderPipelineManager_endCameraRendering;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			RenderPipelineManager.endCameraRendering -= RenderPipelineManager_endCameraRendering;
		}

		private void RenderPipelineManager_endCameraRendering(ScriptableRenderContext arg1, Camera arg2)
		{
			try
			{
				if (m_flagRenderAFrame)
				{
					CancelInvoke("EnableCamera");
					Invoke("EnableCamera", delay);
					m_coolDown.ApplyNext(duration);
				}
				else if (!m_coolDown.isOn)
				{
					m_Camera.enabled = false;
				}
			}
			finally
			{
				m_flagRenderAFrame = false;
			}
		}

		private void EnableCamera()
		{
			m_Camera.enabled = true;
		}

		public void TakeFrame()
		{
			m_flagRenderAFrame = true;
		}
	}
}
