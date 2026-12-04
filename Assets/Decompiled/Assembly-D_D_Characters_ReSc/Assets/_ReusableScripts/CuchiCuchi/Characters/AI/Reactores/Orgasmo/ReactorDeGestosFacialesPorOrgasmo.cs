using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Orgasmo
{
	public sealed class ReactorDeGestosFacialesPorOrgasmo : ReactorACalculoDeEstimuloConParaReactor<ICalculoDeEstimulo>
	{
		private ControlladorDeGestosFacialesEmocionales m_Controlador;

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
			m_Controlador = this.GetComponentEnRoot<ControlladorDeGestosFacialesEmocionales>();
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

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimulo calculo, out float blokearTiempo)
		{
			float num = (blokearTiempo = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo);
			baseConfig.coolDownGeneral = num * 0.9f;
			float num2 = WeightDeReaccionar();
			Personalidad.Tipo tipo = m_Personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
			if (tipo == Personalidad.Tipo.pervertido || tipo == Personalidad.Tipo.exhibicionista)
			{
				m_Controlador.ExagerarYSuprimirOtros(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 1f, num2, num2, 20f);
			}
			else
			{
				m_Controlador.ExagerarYSuprimirOtros(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 1f, 1f, num2, num2, 20f);
			}
			return true;
		}

		private float WeightDeReaccionar()
		{
			return m_Personalidad.GetTraitScore(TraitHumano.orgasmoReaccionDeGestoRostro) switch
			{
				HumanTraitScore.normal => 0.95f, 
				HumanTraitScore.alto => 0.975f, 
				HumanTraitScore.muyAlto => 1f, 
				HumanTraitScore.bajo => 0.9f, 
				HumanTraitScore.muyBajo => 0.85f, 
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
