using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.Respiracion.Sonidos.Modificadores
{
	public class SonidoDeRespModDeVolSegunConfig : SonidoDeRespiracionModificadorDeVolumen
	{
		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SonidoDeRespiracion = GetComponent<SonidoDeRespiracion>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SonidoDeRespiracion.updating += M_SonidoDeRespiracion_updating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_SonidoDeRespiracion)
			{
				m_SonidoDeRespiracion.updating -= M_SonidoDeRespiracion_updating;
			}
			m_modNasal.valor.valor = 1f;
			m_modVocal.valor.valor = 1f;
		}

		private void M_SonidoDeRespiracion_updating(SonidoDeRespiracion obj)
		{
			m_modVocal.valor.valor = (m_modNasal.valor.valor = Singleton<ConfiguracionGeneralDeAudio>.instance.breathing);
		}
	}
}
