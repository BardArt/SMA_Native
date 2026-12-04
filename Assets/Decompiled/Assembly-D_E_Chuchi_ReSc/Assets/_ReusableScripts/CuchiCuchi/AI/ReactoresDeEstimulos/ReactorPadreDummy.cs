namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public class ReactorPadreDummy : ReactorPadreSinLogica
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
		}

		protected override bool ArgumentoEsValido(object arg)
		{
			return true;
		}
	}
}
