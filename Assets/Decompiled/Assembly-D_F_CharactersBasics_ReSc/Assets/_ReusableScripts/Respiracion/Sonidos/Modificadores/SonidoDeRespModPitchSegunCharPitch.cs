using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters;

namespace Assets._ReusableScripts.Respiracion.Sonidos.Modificadores
{
	public sealed class SonidoDeRespModPitchSegunCharPitch : SonidoDeRespiracionModificadorDePitch
	{
		private CharacterPitchDeExpulsiones m_CharacterPitchDeExpulsiones;

		public override int updateEvent1Index => 6;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CharacterPitchDeExpulsiones = this.GetComponentEnRoot<CharacterPitchDeExpulsiones>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_modNasal.valor.valor = 1f;
			m_modVocal.valor.valor = 1f;
		}

		public override void OnUpdateEvent1()
		{
			m_modNasal.valor.valor = m_CharacterPitchDeExpulsiones.pitchDeNazal;
			m_modVocal.valor.valor = m_CharacterPitchDeExpulsiones.pitchDeVocal;
		}
	}
}
