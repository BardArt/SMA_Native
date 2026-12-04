namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ParaReactor : ReactorPadre
	{
		protected sealed override bool puedeReaccionarANullos => true;

		public sealed override bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}

		protected sealed override bool ArgumentoEsValido(object arg)
		{
			return true;
		}
	}
}
