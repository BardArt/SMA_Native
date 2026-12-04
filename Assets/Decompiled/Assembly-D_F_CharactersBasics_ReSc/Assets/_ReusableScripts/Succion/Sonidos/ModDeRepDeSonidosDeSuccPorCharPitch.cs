using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters;
using UnityEngine;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	[RequireComponent(typeof(ReproductorDeSonidosDeLiberacionDePresion))]
	public class ModDeRepDeSonidosDeSuccPorCharPitch : CustomMonobehaviour
	{
		public float weight = 1f;

		private ReproductorDeSonidosDeLiberacionDePresion m_reproductor;

		private bool m_tieneCharPitch;

		private CharacterPitchDeExpulsiones m_CharacterPitchDeExpulsiones;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_reproductor = GetComponent<ReproductorDeSonidosDeLiberacionDePresion>();
			m_CharacterPitchDeExpulsiones = this.GetComponentEnRoot<CharacterPitchDeExpulsiones>();
			m_tieneCharPitch = m_CharacterPitchDeExpulsiones != null;
			m_reproductor.actualizandoSlots += M_reproductor_actualizandoSlots;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_reproductor)
			{
				m_reproductor.actualizandoSlots -= M_reproductor_actualizandoSlots;
			}
		}

		private void M_reproductor_actualizandoSlots(ref float volumenMod, ref float pitchMod)
		{
			if (m_tieneCharPitch)
			{
				float num = m_CharacterPitchDeExpulsiones.pitchDeVocal - 1f;
				num *= weight;
				pitchMod = 1f + num;
			}
		}
	}
}
