namespace Assets.TValle.BeachGirl
{
	public interface IPeneCresiente : IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple
	{
		float largo { get; set; }

		float ancho { get; set; }
	}
}
