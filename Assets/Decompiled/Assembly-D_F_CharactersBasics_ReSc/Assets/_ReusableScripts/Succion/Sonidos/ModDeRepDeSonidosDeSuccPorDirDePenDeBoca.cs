using System;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using UnityEngine;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	[RequireComponent(typeof(ReproductorDeSonidosDeLiberacionDePresion))]
	public sealed class ModDeRepDeSonidosDeSuccPorDirDePenDeBoca : CustomMonobehaviour
	{
		private IBocaHole m_IBocaHole;

		private HolePointsDataCollector m_data;

		private ReproductorDeSonidosDeLiberacionDePresion m_reproductor;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentMod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_data = ((Component)m_IBocaHole).GetComponentNotNull<HolePointsDataCollector>();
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
			if (!m_data.stepData.entrando)
			{
				m_currentMod = 1f;
				return;
			}
			m_currentMod = Mathf.MoveTowards(m_currentMod, 0f, Time.deltaTime * 3f);
			volumenMod *= m_currentMod;
		}
	}
}
