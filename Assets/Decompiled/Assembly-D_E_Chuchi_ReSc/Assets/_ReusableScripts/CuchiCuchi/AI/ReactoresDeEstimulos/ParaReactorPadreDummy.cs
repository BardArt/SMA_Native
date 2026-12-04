namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public class ParaReactorPadreDummy : ReactorPadreDummy
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.prioridad = Prioridad.muyBaja;
			baseConfig.prioridadEspecifica = int.MinValue;
		}
	}
}
