using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Orgasmo
{
	public sealed class ReactorDeGestosDeOjosPorOrgasmo : ReactorACalculoDeEstimuloConParaReactor<ICalculoDeEstimulo>
	{
		private OjosExpresionController m_Controlador;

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
			m_Controlador = this.GetComponentEnRoot<OjosExpresionController>();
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
			if (calculo.EsOrgasmo())
			{
				return ProbDeReaccionar().ProcPorcentaje();
			}
			return false;
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimulo calculo, out float blokearTiempo)
		{
			float total = m_emos.consentToHero.value.total;
			float total2 = m_emos.arousal.value.total;
			bool flag = m_Personalidad.extrovertido || m_Personalidad.exhibicionista || m_Personalidad.pervertido || total2 > 15f;
			bool flag2 = m_Personalidad.respetuoso || m_Personalidad.timido || m_Personalidad.sumiso || total < 50f;
			bool num = flag && flag2;
			if (num)
			{
				flag = UnityEngine.Random.value > 0.5f;
				flag2 = !flag;
			}
			OjosExpresionController.Tipo? tipo = null;
			float num2 = 1f;
			float num3 = 1f;
			float num4 = 1f;
			OjosExpresionController.Tipo? tipo2;
			if (num && UnityEngine.Random.value > 0.5f)
			{
				tipo2 = ((!(UnityEngine.Random.value > 0.9f)) ? OjosExpresionController.Tipo.guiñarR : OjosExpresionController.Tipo.guiñarL);
				tipo = ((tipo2.Value == OjosExpresionController.Tipo.guiñarL) ? OjosExpresionController.Tipo.guiñarR : OjosExpresionController.Tipo.guiñarL);
				num4 = 0.666f;
				num3 = 0.333f;
			}
			else if (flag2)
			{
				tipo2 = OjosExpresionController.Tipo.agrandar;
				num4 = 0.333f;
				num2 = 0.4f;
			}
			else if (flag)
			{
				tipo2 = OjosExpresionController.Tipo.cerrar;
				num4 = 0.5f;
			}
			else
			{
				tipo2 = null;
			}
			blokearTiempo = 0f;
			if (tipo2.HasValue)
			{
				float num5 = (m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo * num4).Random(0.333f);
				m_Controlador.Cambiar(tipo2.Value, int.MaxValue, num5, ControllerPrioridadConfig.prioridad, num2 * 100f, 0.5f, 2f);
				if (tipo.HasValue)
				{
					m_Controlador.Cambiar(tipo.Value, int.MaxValue, num5, ControllerPrioridadConfig.prioridad, num3 * 100f, 0.5f, 2f);
				}
				baseConfig.coolDownGeneral = num5 * 0.9f;
				blokearTiempo = num5;
			}
			return true;
		}

		private float ProbDeReaccionar()
		{
			return m_Personalidad.GetTraitScore(TraitHumano.orgasmoReaccionDeGestoOjos) switch
			{
				HumanTraitScore.normal => 90f, 
				HumanTraitScore.alto => 95f, 
				HumanTraitScore.muyAlto => 100f, 
				HumanTraitScore.bajo => 85f, 
				HumanTraitScore.muyBajo => 80f, 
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
