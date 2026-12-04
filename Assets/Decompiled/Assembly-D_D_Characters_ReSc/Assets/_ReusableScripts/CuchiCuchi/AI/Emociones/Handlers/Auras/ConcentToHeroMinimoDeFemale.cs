using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Auras
{
	public class ConcentToHeroMinimoDeFemale : CustomUpdatedMonobehaviourBase
	{
		[Obsolete("reeemplazado por EmocionAuraReceiver y EmocionAuraProducer", true)]
		private AuraDeConcentDeCharacter m_currentMainAura;

		private ConsentToHero m_ConcentToHero;

		private Personalidad m_personalidad;

		private Character m_currentMain;

		private IMaleCharAtributos m_currentMainAtributos;

		private CoolDown m_updatingCosentAuraCoolDown = new CoolDown();

		[Obsolete("reeemplazado por EmocionAuraReceiver y EmocionAuraProducer", true)]
		private float m_aura;

		[SerializeField]
		private float m_gusto;

		[SerializeField]
		private float m_porGustoWeigth;

		public Character targetCharacter => m_currentMain;

		[Obsolete("reeemplazado por EmocionAuraReceiver y EmocionAuraProducer", true)]
		public float aura => m_aura;

		public float gusto => m_gusto;

		public float total => gusto;

		public float porGustoWeigth => m_porGustoWeigth;

		public event Action updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConcentToHero = GetComponentInParent<ConsentToHero>();
			if (m_ConcentToHero == null)
			{
				throw new ArgumentNullException("m_ConcentToHero", "m_ConcentToHero null reference.");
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
			m_ConcentToHero.updatingValue += M_ConcentToHero_updatingValue;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_ConcentToHero.updatingValue -= M_ConcentToHero_updatingValue;
		}

		private void M_ConcentToHero_updatingValue(Emocion.EventValueData obj)
		{
			if (m_currentMain != MainChar.current)
			{
				m_currentMain = MainChar.current;
				m_currentMainAtributos = m_currentMain?.GetComponentInChildren<IMaleCharAtributos>();
			}
			if (!m_updatingCosentAuraCoolDown.isOn)
			{
				m_updatingCosentAuraCoolDown.ApplyNext(UnityEngine.Random.Range(2f, 5f));
				m_gusto = 0f;
				m_porGustoWeigth = 0f;
				if (m_currentMainAtributos != null)
				{
					MapaDePersonalidad.GustosFloat maxConsentPorGustos = m_personalidad.currentPersonalidad.personalidad.maxConsentPorGustos;
					m_porGustoWeigth = maxConsentPorGustos.AggregateAllV2();
					m_gusto += ValorDeTrait(m_currentMainAtributos.muscle.InPowPercentage(2f), TraitHumano.gustoPorMusculosos, maxConsentPorGustos.musculosV2);
					m_gusto += ValorDeTrait(m_currentMainAtributos.thin.InPowPercentage(2f), TraitHumano.gustoPorDelgados, maxConsentPorGustos.slenderV2);
					m_gusto += ValorDeTrait(m_currentMainAtributos.old, TraitHumano.gustoPorViejos, maxConsentPorGustos.madurezV2);
					m_gusto += ValorDeTrait(m_currentMainAtributos.fat.InPowPercentage(2f), TraitHumano.gustoPorGordos, maxConsentPorGustos.bodyFatV2);
					m_gusto += ValorDeTrait(100f - m_currentMainAtributos.old, TraitHumano.gustoPorJovenes, maxConsentPorGustos.juventudV2);
					m_gusto += ValorDeTrait(m_currentMainAtributos.money, TraitHumano.gustoPorDinero, maxConsentPorGustos.lujosV2);
					m_gusto += ValorDeTrait(Mathf.InverseLerp(45f, 80f, m_currentMainAtributos.altura).OutPow(6f) * 100f, TraitHumano.gustoPorAltos, maxConsentPorGustos.alturaV2);
					m_gusto += ValorDeTrait(m_currentMainAtributos.package, TraitHumano.aguanteAlDolorPorPenetracion, maxConsentPorGustos.paqueteV2);
					m_gusto = ((m_gusto < 0f) ? 0f : m_gusto);
					m_porGustoWeigth = Mathf.Clamp(m_gusto / m_porGustoWeigth, 0f, 1f);
				}
				this.updated?.Invoke();
			}
		}

		private float ValorDeTrait(float attributo, TraitHumano trait, float maxConcent)
		{
			float num = (attributo / 100f).InPow(2f);
			float num2 = maxConcent * m_personalidad.GetTraitScore(trait).GetWeigthDeScore();
			return num * num2;
		}
	}
}
