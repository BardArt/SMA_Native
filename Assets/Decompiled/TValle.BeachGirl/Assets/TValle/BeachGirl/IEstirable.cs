namespace Assets.TValle.BeachGirl
{
	public interface IEstirable
	{
		bool defaultEstirableEstate { get; }

		bool currentEstirableEstate { get; }

		ModificableDeBool estirandoOR { get; }
	}
}
