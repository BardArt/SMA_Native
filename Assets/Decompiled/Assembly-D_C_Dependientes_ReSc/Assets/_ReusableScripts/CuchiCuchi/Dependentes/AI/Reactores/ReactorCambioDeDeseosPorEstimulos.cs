using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores
{
	public class ReactorCambioDeDeseosPorEstimulos : ReactorACalculoDeEstimulo<ICalculoDeInteracionEstimulanteConEstado>
	{
		private Deseos m_Deseos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Deseos = this.GetComponentEnRoot<Deseos>();
			if (m_Deseos == null)
			{
				throw new ArgumentNullException("m_Deseos", "m_Deseos null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			if (calculo.emocion.reaccion != ReaccionHumana.rabia && calculo.emocion.reaccion != ReaccionHumana.placer && calculo.emocion.reaccion != ReaccionHumana.dolor)
			{
				return calculo.emocion.reaccion == ReaccionHumana.miedo;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			return 1f;
		}

		protected override void OnArgumentoReaccionando(object arg)
		{
			base.OnArgumentoReaccionando(arg);
			m_Deseos.PreProcesado();
		}

		protected override bool ReaccionarCalculo(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			m_Deseos.RegistrarEstimuloV2(calculo);
			return false;
		}

		protected override void OnArgumentoReaccionado(object arg, bool resultado)
		{
			base.OnArgumentoReaccionado(arg, resultado);
			m_Deseos.PostProcesado();
		}
	}
}
