namespace Assets.TValle.BeachGirl
{
	public interface IPenetrableProp : IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple
	{
		TipoDeProp tipoDeProp { get; }
	}
}
