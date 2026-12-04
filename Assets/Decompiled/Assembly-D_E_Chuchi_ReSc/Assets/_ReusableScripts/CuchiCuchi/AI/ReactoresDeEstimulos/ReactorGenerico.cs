namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public class ReactorGenerico : ReactorPadreSinLogicaACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.prioridad = Prioridad.normal;
		}

		protected sealed override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return calculo.tipo != TipoDeCalculoDeEstimulo.None;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}
	}
}
