using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Orgasmo
{
	[Obsolete("reemplazado por el reactor de orgasmo con sonido", true)]
	public class ReactorDeGestosDeBocaPorOrgasmo : ReactorACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		private ControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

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
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			if (m_ControladorDeGestosDeBoca == null)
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
			if (calculo.EsOrgasmo())
			{
				return ProbDeReaccionar().ProcPorcentaje();
			}
			return false;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimulo calculo)
		{
			float total = m_emos.consentToHero.value.total;
			float total2 = m_emos.arousal.value.total;
			bool flag = m_Personalidad.respetuoso || m_Personalidad.timido || m_Personalidad.sumiso || total < 50f;
			bool flag2 = m_Personalidad.extrovertido || m_Personalidad.exhibicionista || m_Personalidad.pervertido || total2 > 15f;
			if (flag && flag2)
			{
				flag = UnityEngine.Random.value > 0.5f;
				flag2 = !flag;
			}
			TiposDeGestosDeBoca tiposDeGestosDeBoca;
			if (!flag2)
			{
				tiposDeGestosDeBoca = (flag ? TiposDeGestosDeBoca.aplanarApretando : TiposDeGestosDeBoca.None);
			}
			else
			{
				tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorprender;
				if (m_Personalidad.pervertido || total2 > 66.66f)
				{
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorpresaConLengua;
				}
				if (total2 > 90f)
				{
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorpresaConLenguaExtrema;
				}
			}
			if (tiposDeGestosDeBoca != TiposDeGestosDeBoca.None)
			{
				float num = 1f;
				float weight = 1f;
				if (tiposDeGestosDeBoca == TiposDeGestosDeBoca.sorprender)
				{
					weight = Mathf.Clamp(Mathf.InverseLerp(33.333f, 66.666f, total2).OutPow(2f), 0.333f, 1f);
				}
				num = ((tiposDeGestosDeBoca != TiposDeGestosDeBoca.aplanarApretando) ? 0.4f : 0.6f);
				float num2 = (m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo * num).Random(0.333f);
				m_ControladorDeGestosDeBoca.Gestuar(tiposDeGestosDeBoca, weight, int.MaxValue, ControllerPrioridadConfig.prioridad, num2, puedePonerEnCola: false);
				baseConfig.coolDownGeneral = num2 * 0.9f;
			}
			return true;
		}

		private float ProbDeReaccionar()
		{
			return m_Personalidad.GetTraitScore(TraitHumano.orgasmoReaccionDeGestoBoca) switch
			{
				HumanTraitScore.normal => 33.333f, 
				HumanTraitScore.alto => 66.666f, 
				HumanTraitScore.muyAlto => 100f, 
				HumanTraitScore.bajo => 16.6665f, 
				HumanTraitScore.muyBajo => 11.111f, 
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
