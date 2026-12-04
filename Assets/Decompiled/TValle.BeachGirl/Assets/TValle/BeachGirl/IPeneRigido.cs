namespace Assets.TValle.BeachGirl
{
	public interface IPeneRigido : IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple
	{
		float rigidez { get; set; }
	}
}
