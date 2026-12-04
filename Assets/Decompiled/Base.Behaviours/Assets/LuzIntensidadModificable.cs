using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets
{
	public class LuzIntensidadModificable : CustomMonobehaviour
	{
		public float modificador = 1f;

		public bool apagarSiIntensidadEsZero = true;

		[SerializeField]
		private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		private CoroutineCapsule m_corutine;

		[Header("NO modificar en runtime")]
		[SerializeField]
		private HDAdditionalLightData[] m_targets;

		[ReadOnlyUI]
		[SerializeField]
		private float[] m_defaults;

		public ModificableDeFloat modificable => m_modificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_corutine = new CoroutineCapsule(LuzIntensidadRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_targets != null)
			{
				m_targets = GetComponentsInChildren<HDAdditionalLightData>().Concat(m_targets).Distinct().ToArray();
			}
			else
			{
				m_targets = GetComponentsInChildren<HDAdditionalLightData>();
			}
			m_defaults = m_targets.Select((HDAdditionalLightData l) => l.intensity).ToArray();
		}

		private IEnumerator LuzIntensidadRutine()
		{
			WaitForSeconds w = new WaitForSeconds(1f.Random(0.1f));
			while (true)
			{
				float num = m_modificable.ModificarValor(modificador);
				if (m_targets.Length != m_defaults.Length)
				{
					break;
				}
				for (int i = 0; i < m_targets.Length; i++)
				{
					HDAdditionalLightData hDAdditionalLightData = m_targets[i];
					hDAdditionalLightData.intensity = m_defaults[i] * num;
					if (!apagarSiIntensidadEsZero)
					{
						continue;
					}
					if (hDAdditionalLightData.enabled)
					{
						if (hDAdditionalLightData.intensity <= 0f)
						{
							hDAdditionalLightData.enabled = false;
						}
					}
					else if (hDAdditionalLightData.intensity > 0f)
					{
						hDAdditionalLightData.enabled = true;
					}
				}
				yield return w;
			}
			throw new InvalidOperationException();
		}
	}
}
