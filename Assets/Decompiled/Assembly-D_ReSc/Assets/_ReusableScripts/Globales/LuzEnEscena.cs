using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets._ReusableScripts.Globales
{
	[RequireComponent(typeof(Light))]
	public class LuzEnEscena : MonoBehaviour
	{
		public float influenciaMod = 1f;

		private HDAdditionalLightData m_HDAdditionalLightData;

		private Light m_light;

		public Light light => m_light;

		public HDAdditionalLightData lightData => m_HDAdditionalLightData;

		private void Awake()
		{
			m_light = GetComponent<Light>();
			m_HDAdditionalLightData = GetComponent<HDAdditionalLightData>();
		}

		private void OnDestroy()
		{
			influenciaMod = 0f;
		}
	}
}
