using System;
using UnityEngine;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	[RequireComponent(typeof(ReproductorDeSonidosDeLiberacionDePresion))]
	public class ModDeRepDeSonidosDeSuccPorSelloWeight : CustomMonobehaviour
	{
		private ICharacterChupador m_chupador;

		private ReproductorDeSonidosDeLiberacionDePresion m_reproductor;

		public float minMod = 0.333f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentMod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_chupador = this.GetComponentEnRoot<ICharacterChupador>();
			if (m_chupador == null)
			{
				throw new ArgumentNullException("m_chupador", "m_chupador null reference.");
			}
			m_reproductor = GetComponent<ReproductorDeSonidosDeLiberacionDePresion>();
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
			m_currentMod = Mathf.Lerp(minMod, 1f, m_chupador.aislamientoWeight);
			volumenMod *= m_currentMod;
		}
	}
}
