using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Base.BeachGirl.HDRP
{
	[RequireComponent(typeof(Camera))]
	[RequireComponent(typeof(HDAdditionalCameraData))]
	public class UpdateCameraWithConfigs : CustomMonobehaviour
	{
		private Camera m_Camera;

		private HDAdditionalCameraData m_HDAdditionalCameraData;

		[SerializeField]
		private bool m_cameraUsesFastAntialiasingMode;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
			m_HDAdditionalCameraData = GetComponent<HDAdditionalCameraData>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<ConfiguracionGeneralDeGraficos>.instance.onSettedByUser += Instance_onSettedByUser;
			UpdateCameraConfig();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<ConfiguracionGeneralDeGraficos>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGraficos>.instance.onSettedByUser -= Instance_onSettedByUser;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			UpdateCameraConfig();
		}

		private void Instance_onSettedByUser(ConfiguracionGeneralDeGraficos obj)
		{
			UpdateCameraConfig();
		}

		public void UpdateCameraConfig()
		{
			ConfiguracionGeneralDeGraficos.UserData current = Singleton<ConfiguracionGeneralDeGraficos>.instance.current;
			m_HDAdditionalCameraData.antialiasing = (current.antiAliasing ? (m_cameraUsesFastAntialiasingMode ? HDAdditionalCameraData.AntialiasingMode.FastApproximateAntialiasing : HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing) : HDAdditionalCameraData.AntialiasingMode.None);
		}
	}
}
