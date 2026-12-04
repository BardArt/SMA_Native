namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public class ReactorPadreSelector : ReactorPadreDummy
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = true;
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = true;
		}

		protected override bool ArgumentoEsValido(object arg)
		{
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = true;
			return true;
		}
	}
}
