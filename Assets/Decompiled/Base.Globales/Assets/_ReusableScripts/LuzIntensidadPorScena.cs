using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets._ReusableScripts
{
	[RequireComponent(typeof(Light))]
	public class LuzIntensidadPorScena : CustomMonobehaviour
	{
		private Light m_Light;

		[SerializeField]
		[ReadOnlyUI]
		private HDAdditionalLightData m_flashData;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultIntesidad;

		private CoroutineCapsule m_Coroutine;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Light = GetComponent<Light>();
			m_flashData = m_Light.GetComponent<HDAdditionalLightData>();
			m_defaultIntesidad = m_flashData.intensity;
			m_Coroutine = new CoroutineCapsule(UpdateRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private IEnumerator UpdateRutine()
		{
			WaitForSeconds w = new WaitForSeconds(60f.Random(0.33f));
			while (true)
			{
				m_flashData.intensity = Singleton<Luces>.instance.modificableDeEmisionDeCamaraScreens.ModificarValor(m_defaultIntesidad);
				yield return w;
			}
		}
	}
}
