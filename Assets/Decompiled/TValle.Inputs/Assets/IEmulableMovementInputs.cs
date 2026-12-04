namespace Assets
{
	public interface IEmulableMovementInputs
	{
		ModificableDeFloat zValorPromedio { get; }

		ModificableDeFloat xValorPromedio { get; }

		ModificableDeFloat yValorPromedio { get; }

		ModificableDeBool isGoingFaster { get; }
	}
}
