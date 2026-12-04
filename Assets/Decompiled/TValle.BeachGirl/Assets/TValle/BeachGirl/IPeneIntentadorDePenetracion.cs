namespace Assets.TValle.BeachGirl
{
	public interface IPeneIntentadorDePenetracion : IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple
	{
		void DeclararIntentando(IHole to, int frameID);

		bool Closest(IHole to);
	}
}
