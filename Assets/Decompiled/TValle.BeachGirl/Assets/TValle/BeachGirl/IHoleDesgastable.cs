namespace Assets.TValle.BeachGirl
{
	public interface IHoleDesgastable
	{
		IDesgastable motion { get; }

		IDesgastable profundidad { get; }

		IDesgastable anchura { get; }
	}
}
