using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.GestosFaciales
{
	public sealed class ReactorExagerarGestosFacialesOnGolpe : ReactorGestosFacialesBase<ICalculoDeEstimulo>
	{
		[Serializable]
		public class Configuracion
		{
			public float tiempoPromedioExagerando = 2f;
		}

		public Configuracion configuracion = new Configuracion();

		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.coolDownGeneral = 0.1f;
			baseConfig.probabilidadPorSegundo = 100f;
			baseConfig.prioridad = Prioridad.extraAlta;
		}

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			if (calculo.tipo == TipoDeCalculoDeEstimulo.frame)
			{
				return calculo.tag == "golpe";
			}
			return false;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimulo calculo, out float blokearTiempo)
		{
			float time = (blokearTiempo = (configuracion.tiempoPromedioExagerando * base.duracionModPorExpresividad).Random(0.5f));
			dependencias.controller.ExagerarPor(time);
			return true;
		}
	}
}
