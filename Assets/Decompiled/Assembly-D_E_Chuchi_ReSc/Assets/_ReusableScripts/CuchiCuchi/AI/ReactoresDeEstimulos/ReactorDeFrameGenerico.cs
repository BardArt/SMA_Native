namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public sealed class ReactorDeFrameGenerico : ReactorPadreSinLogicaACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.prioridad = Prioridad.baja;
		}

		protected sealed override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return calculo.tipo == TipoDeCalculoDeEstimulo.frame;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}
	}
}
