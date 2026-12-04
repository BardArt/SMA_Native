using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Miscellaneous.Activables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins
{
	[RequireComponent(typeof(EnabableDe))]
	public class HidePubesSegunConfiguracion : CustomMonobehaviour
	{
		private EnabableDe m_EnabableDe;

		[SerializeField]
		[ReadOnlyUI]
		private ModificadorDeBool m_visible;

		private CoroutineCapsule m_CoroutineCapsule;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_EnabableDe = GetComponent<EnabableDe>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_CoroutineCapsule = new CoroutineCapsule(RutineHidePubes(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_visible = m_EnabableDe.ObtenerActivableModNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_visible?.TryRemoverDeOwner();
			m_visible = null;
		}

		private IEnumerator RutineHidePubes()
		{
			WaitForSeconds w = new WaitForSeconds(2f.Random(0.2f));
			while (true)
			{
				if (m_visible != null)
				{
					m_visible.valor.valor = !Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.hidePubics;
				}
				yield return w;
			}
		}
	}
}
