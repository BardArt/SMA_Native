using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorAbrirLabiosPorGargantaEsofagoSex : ReactorACalculoDeEstimulo<ICalculoDeEstimuloCoitalHole>
	{
		private ControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

		private IBocaHole m_IBocaHole;

		public int prioridadParaController = 10000;

		public float inVelocityMod = 0.33f;

		public float outVelocityMod = 0.5f;

		private Func<bool> m_puedeContinuarEjecutandose;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			if (m_ControladorDeGestosDeBoca == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosDeBoca", "m_ControladorDeGestosDeBoca null reference.");
			}
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_puedeContinuarEjecutandose = PuedeContinuarEjecutandose;
		}

		private bool PuedeContinuarEjecutandose()
		{
			TipoDeOralSex currentOralSexTipo = m_IBocaHole.currentOralSexTipo;
			if (currentOralSexTipo != TipoDeOralSex.conGarganta)
			{
				return currentOralSexTipo == TipoDeOralSex.conEsofago;
			}
			return true;
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloCoitalHole calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			TipoDeOralSex currentOralSexTipo = m_IBocaHole.currentOralSexTipo;
			if (currentOralSexTipo == TipoDeOralSex.None || currentOralSexTipo == TipoDeOralSex.conBoca)
			{
				return false;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			if (m_ControladorDeGestosDeBoca.Gestuar(TiposDeGestosDeBoca.abrirLabios, 1f, prioridadParaController, ControllerPrioridadConfig.prioridad, (baseConfig.coolDownGeneral * 1.5f).Random(0.15f), puedePonerEnCola: false, m_puedeContinuarEjecutandose, inVelocityMod, outVelocityMod))
			{
				return true;
			}
			return false;
		}
	}
}
