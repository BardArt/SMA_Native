using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Sonidos.Modificadores
{
	public abstract class SonidoDeRespiracionModificadorDePitch : SonidoDeRespiracionModificador
	{
		[SerializeField]
		protected ModificadorDeFloat m_modNasal;

		[SerializeField]
		protected ModificadorDeFloat m_modVocal;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_modNasal = m_SonidoDeRespiracion.pitchModificableNasal.ObtenerModificadorNotNull(this);
			m_modVocal = m_SonidoDeRespiracion.pitchModificableBocal.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modNasal?.TryRemoverDeOwner();
			m_modVocal?.TryRemoverDeOwner();
		}
	}
}
