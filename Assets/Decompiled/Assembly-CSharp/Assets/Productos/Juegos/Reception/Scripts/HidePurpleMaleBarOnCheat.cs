using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts
{
	public class HidePurpleMaleBarOnCheat : CustomMonobehaviour
	{
		[SerializeField]
		private Behaviour[] m_Components = new Behaviour[0];

		[SerializeField]
		[ReadOnlyUI]
		private int m_lastState;

		private CoroutineCapsule m_checker;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_checker = new CoroutineCapsule(CheckRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastState = 0;
		}

		private void ChangeAll(bool enabled)
		{
			for (int i = 0; i < m_Components.Length; i++)
			{
				m_Components[i].enabled = enabled;
			}
		}

		private IEnumerator CheckRutine()
		{
			yield return new WaitForSeconds(Random.value * 3f);
			WaitForSeconds w = new WaitForSeconds(10f);
			while (true)
			{
				if (!Singleton<ConfiguracionGeneralDeCheats>.IsInScene)
				{
					if (m_lastState != 1)
					{
						ChangeAll(enabled: true);
						m_lastState = 1;
					}
				}
				else if (!Singleton<ConfiguracionGeneralDeCheats>.instance.heroResisteEyaculaciones)
				{
					if (m_lastState != 1)
					{
						ChangeAll(enabled: true);
						m_lastState = 1;
					}
				}
				else if (m_lastState != -1)
				{
					ChangeAll(enabled: false);
					m_lastState = -1;
				}
				yield return w;
			}
		}
	}
}
