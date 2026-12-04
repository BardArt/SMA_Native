namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public sealed class ReactorDeSesionGenerico : ReactorPadreSinLogicaACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.prioridad = Prioridad.alta;
		}

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.sesionComienza && calculo.tipo != TipoDeCalculoDeEstimulo.sesionEnCurso)
			{
				return calculo.tipo == TipoDeCalculoDeEstimulo.sesionTermina;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}
	}
}
