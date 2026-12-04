namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IReactorInyectable : IReactor
	{
		event IReactorReaccionandoHandler reaccionando;

		event IReactorReaccionadoHandler reaccionado;
	}
}
