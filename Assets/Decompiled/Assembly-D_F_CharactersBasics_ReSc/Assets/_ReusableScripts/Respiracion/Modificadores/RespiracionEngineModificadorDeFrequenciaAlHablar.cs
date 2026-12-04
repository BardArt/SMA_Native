using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public class RespiracionEngineModificadorDeFrequenciaAlHablar : RespiracionEngineModForzadoDeMaximaFreq
	{
		[SerializeField]
		protected ModificadorDeFloat m_demanda;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_reduccionAfreq = 0.5f;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_reduccionDeDemanda = 0.1f;

		private ICharacterHablador m_hablador;

		public override int updateEvent1Index => 6;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_demanda = m_RespiracionEngine.demandaDeOxigenoModificable.ObtenerModificadorNotNull(this);
			m_hablador = this.GetComponentEnRoot<ICharacterHablador>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_max.valor.valor = float.MaxValue;
			m_demanda.valor.valor = 1f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_demanda?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			if (m_hablador == null || !m_hablador.estaHablando)
			{
				m_max.valor.valor = float.MaxValue;
				m_demanda.valor.valor = 1f;
			}
			else
			{
				m_max.valor.valor = m_reduccionAfreq;
				m_demanda.valor.valor = m_reduccionDeDemanda;
			}
		}
	}
}
