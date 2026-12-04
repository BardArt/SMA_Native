namespace Assets.TValle.BeachGirl
{
	public interface IPuppetConPartes : IComponentStartable
	{
		PartesDePuppet<IPuppetParte> partesDePuppet { get; }
	}
}
