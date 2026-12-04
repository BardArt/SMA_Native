using System;

namespace Assets._ReusableScripts.Respiracion.Sonidos.Modificadores
{
	public abstract class SonidoDeRespiracionModificador : CustomUpdatedMonobehaviourBase
	{
		protected SonidoDeRespiracion m_SonidoDeRespiracion;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_SonidoDeRespiracion = GetComponentInParent<SonidoDeRespiracion>();
			if (m_SonidoDeRespiracion == null)
			{
				throw new ArgumentNullException("m_SonidoDeRespiracion", "m_SonidoDeRespiracion null reference.");
			}
		}
	}
}
