namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public class ReactorPadreParallel : ReactorPadreDummy
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
		}

		protected override bool ArgumentoEsValido(object arg)
		{
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
			return true;
		}
	}
}
