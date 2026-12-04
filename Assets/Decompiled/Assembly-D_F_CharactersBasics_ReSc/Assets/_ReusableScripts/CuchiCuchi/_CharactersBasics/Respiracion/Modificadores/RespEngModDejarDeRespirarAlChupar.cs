using Assets._ReusableScripts.Respiracion.Modificadores;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Respiracion.Modificadores
{
	public class RespEngModDejarDeRespirarAlChupar : RespEngModPuedeRespirar
	{
		private ICharacterChupador m_char;

		public override int updateEvent1Index => 6;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_char = this.GetComponentEnRoot<ICharacterChupador>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_puede.valor.valor = true;
		}

		public override void OnUpdateEvent1()
		{
			if (m_char == null || !m_char.presionEstaAislada)
			{
				m_puede.valor.valor = true;
			}
			else
			{
				m_puede.valor.valor = false;
			}
		}
	}
}
