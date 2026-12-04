using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ConExpresiones;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.GestosFaciales
{
	public sealed class ReactorExagerarGestosFacialesDeCoitoOnReaccionInicia : ReactorExpresionBase<ICalculoDeEstimuloTactil>
	{
		[Serializable]
		public class Configuracion
		{
			public float tiempoPromedioExagerando = 5f;
		}

		public Configuracion configuracion = new Configuracion();

		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.coolDownGeneral = 20f;
			baseConfig.probabilidadPorSegundo = 100f;
			baseConfig.prioridad = Prioridad.alta;
			baseConfig.probabilidadEsSoloUnoFrame = true;
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			return calculo.tipo == TipoDeCalculoDeEstimulo.sesionComienza;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return m_Personalidad.GetModPorTraitHumano(TraitHumano.muecas, 1f, 0.25f);
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimuloTactil calculo, out float blokearTiempo)
		{
			float num = (blokearTiempo = (configuracion.tiempoPromedioExagerando * GetModPorExpresividad(1f, 1f, 0.25f)).Random(0.25f));
			m_ControlladorDeGestosFaciales.TryExagerarYSuprimirOtros(calculo.emocion.reaccion, num, 1f, 0.88f, 0.666f);
			return true;
		}
	}
}
