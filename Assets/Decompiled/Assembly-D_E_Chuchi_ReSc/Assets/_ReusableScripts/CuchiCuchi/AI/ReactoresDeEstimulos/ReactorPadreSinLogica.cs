namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorPadreSinLogica : ReactorPadre
	{
		protected override bool puedeReaccionarANullos => true;

		protected override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return 1f;
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.coolDownGeneral = 0f;
			baseConfig.probabilidadPorSegundo = 100f;
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
			padreConfig.reaccionarPropioSiAlgunHijoReacciona = false;
			baseConfig.unIntentoDeReaccionPorFrame = false;
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			return false;
		}

		public sealed override bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}
	}
}
