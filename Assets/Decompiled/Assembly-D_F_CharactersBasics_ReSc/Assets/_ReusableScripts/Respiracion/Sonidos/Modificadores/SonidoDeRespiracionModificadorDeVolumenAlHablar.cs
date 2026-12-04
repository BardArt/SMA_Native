using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Sonidos.Modificadores
{
	public class SonidoDeRespiracionModificadorDeVolumenAlHablar : SonidoDeRespiracionModificadorDeVolumen
	{
		[SerializeField]
		[Range(0f, 1f)]
		private float m_reduccionDeVolumen = 0.1f;

		private ICharacterHablador m_hablador;

		public override int updateEvent1Index => 6;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hablador = this.GetComponentEnRoot<ICharacterHablador>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_modNasal.valor.valor = 1f;
			m_modVocal.valor.valor = 1f;
		}

		public override void OnUpdateEvent1()
		{
			float target = ((m_hablador != null && m_hablador.estaHablando) ? m_reduccionDeVolumen : 1f);
			m_modNasal.valor.valor = Mathf.MoveTowards(m_modNasal.valor.valor, target, Time.deltaTime * (1f - m_reduccionDeVolumen));
			m_modVocal.valor.valor = Mathf.MoveTowards(m_modVocal.valor.valor, target, Time.deltaTime * (1f - m_reduccionDeVolumen));
		}
	}
}
