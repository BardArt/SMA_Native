using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Personalidades.ReductoresEnMaxValue
{
	[RequireComponent(typeof(ReductorDeEmocionValueEnMaxEmocionValue))]
	public class CongelarPlacerHastaSegunDuracionDeOrgasmo : CustomMonobehaviour
	{
		private ReductorDeEmocionValueEnMaxEmocionValue m_reductor;

		private IDuracionDeOrgasmo m_DuracionDeOrgasmo;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reductor = GetComponent<ReductorDeEmocionValueEnMaxEmocionValue>();
			m_DuracionDeOrgasmo = this.GetComponentEnRoot<IDuracionDeOrgasmo>();
			if (m_DuracionDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_DuracionDeOrgasmo", "m_DuracionDeOrgasmo null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_reductor.congelandoEmocion += M_reductor_congelandoEmocion;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_reductor != null)
			{
				m_reductor.congelandoEmocion -= M_reductor_congelandoEmocion;
			}
		}

		private void M_reductor_congelandoEmocion(object obj)
		{
			m_reductor.congelarPorTiempo = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo * 1.25f;
		}
	}
}
