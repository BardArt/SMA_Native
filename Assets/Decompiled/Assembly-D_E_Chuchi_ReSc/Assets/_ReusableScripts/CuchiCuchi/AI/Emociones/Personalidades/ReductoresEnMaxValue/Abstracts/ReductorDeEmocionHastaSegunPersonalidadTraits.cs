using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Personalidades.ReductoresEnMaxValue.Abstracts
{
	[RequireComponent(typeof(ReductorDeEmocionValueEnMaxEmocionValue))]
	public abstract class ReductorDeEmocionHastaSegunPersonalidadTraits : CustomMonobehaviour
	{
		private ReductorDeEmocionValueEnMaxEmocionValue m_reductor;

		private Personalidad m_personalidad;

		private ModificadorDeFloat m_modificador;

		protected abstract TraitHumano trait { get; }

		protected abstract float modificadorGeneral { get; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reductor = GetComponent<ReductorDeEmocionValueEnMaxEmocionValue>();
			if (m_reductor == null)
			{
				throw new ArgumentNullException("m_reductor", "m_reductor null reference.");
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_reductor.chekeandoSiPuedeReducir += M_reductor_checking;
			m_modificador = m_reductor.reducirHastaModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_reductor)
			{
				m_reductor.chekeandoSiPuedeReducir -= M_reductor_checking;
			}
			m_modificador?.TryRemoverDeOwner();
		}

		private float ModSegunPersonalidad()
		{
			HumanTraitScore traitScore = m_personalidad.GetTraitScore(TraitHumano.maxEmocionValueEndurance);
			HumanTraitScore traitScore2 = m_personalidad.GetTraitScore(trait);
			float num = 1f;
			switch (traitScore)
			{
			case HumanTraitScore.alto:
				num *= 1.16f;
				break;
			case HumanTraitScore.muyAlto:
				num *= 1.333f;
				break;
			case HumanTraitScore.bajo:
				num *= 0.86f;
				break;
			case HumanTraitScore.muyBajo:
				num *= 0.75f;
				break;
			default:
				throw new ArgumentOutOfRangeException(traitScore.ToString());
			case HumanTraitScore.normal:
				break;
			}
			switch (traitScore2)
			{
			case HumanTraitScore.alto:
				num *= 1.16f;
				break;
			case HumanTraitScore.muyAlto:
				num *= 1.333f;
				break;
			case HumanTraitScore.bajo:
				num *= 0.86f;
				break;
			case HumanTraitScore.muyBajo:
				num *= 0.75f;
				break;
			default:
				throw new ArgumentOutOfRangeException(traitScore2.ToString());
			case HumanTraitScore.normal:
				break;
			}
			return num;
		}

		private void M_reductor_checking(object obj)
		{
			m_modificador.valor.valor = ModSegunPersonalidad() * modificadorGeneral;
		}
	}
}
