using System;
using Assets.Base.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Orgasmo
{
	public class ReactorDeGestosDeCabezaPorOrgasmo : ReactorACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		private IControladorDeGestosConCabeza m_Controlador;

		private Personalidad m_Personalidad;

		private IDuracionDeOrgasmo m_DuracionDeOrgasmo;

		private EmocionesFemeninas m_emos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DuracionDeOrgasmo = this.GetComponentEnRoot<IDuracionDeOrgasmo>();
			if (m_DuracionDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_DuracionDeOrgasmo", "m_DuracionDeOrgasmo null reference.");
			}
			m_Controlador = this.GetComponentEnRoot<IControladorDeGestosConCabeza>();
			if (m_Controlador == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosDeBoca", "m_ControladorDeGestosDeBoca null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_emos = this.GetComponentEnRoot<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return calculo.EsOrgasmo();
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimulo calculo)
		{
			float total = m_emos.consentToHero.value.total;
			TipoDeGestoDeCabeza tipo = ((!m_Personalidad.respetuoso && !m_Personalidad.timido && !m_Personalidad.sumiso && !(total < 50f)) ? TipoDeGestoDeCabeza.placer : TipoDeGestoDeCabeza.dolor);
			float currentDuracionTotalDeOrgasmo = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo;
			baseConfig.coolDownGeneral = currentDuracionTotalDeOrgasmo * 0.9f;
			m_Controlador.Gestuar(tipo, Weight(), 1f, ControllerPrioridadConfig.prioridad, puedePonerEnCola: true);
			return true;
		}

		private float Weight()
		{
			return m_Personalidad.GetTraitScore(TraitHumano.orgasmoReaccionDeGestoCabeza) switch
			{
				HumanTraitScore.normal => 0.9f, 
				HumanTraitScore.alto => 0.95f, 
				HumanTraitScore.muyAlto => 1f, 
				HumanTraitScore.bajo => 0.85f, 
				HumanTraitScore.muyBajo => 0.8f, 
				_ => throw new ArgumentOutOfRangeException(m_Personalidad.GetTraitScore(TraitHumano.orgasmoReaccionDeGestoBoca).ToString()), 
			};
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}
	}
}
