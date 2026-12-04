using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI
{
	public sealed class OpcionesDeDonaDeCheatEsActiva : CustomMonobehaviour
	{
		private GenericOpcionDeTHSDona m_GenericOpcionDeTHSDona;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GenericOpcionDeTHSDona = GetComponent<GenericOpcionDeTHSDona>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<ConfiguracionGeneralDeCheats>.IsInScene)
			{
				Instance_changed(Singleton<ConfiguracionGeneralDeCheats>.instance);
				Singleton<ConfiguracionGeneralDeCheats>.instance.changed += Instance_changed;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<ConfiguracionGeneralDeCheats>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeCheats>.instance.changed -= Instance_changed;
			}
		}

		private void Instance_changed(ConfiguracionGeneralDeCheats obj)
		{
			if ((bool)m_GenericOpcionDeTHSDona)
			{
				m_GenericOpcionDeTHSDona.enabled = Singleton<ConfiguracionGeneralDeCheats>.instance.useCheatDialogueOptions;
			}
		}
	}
}
