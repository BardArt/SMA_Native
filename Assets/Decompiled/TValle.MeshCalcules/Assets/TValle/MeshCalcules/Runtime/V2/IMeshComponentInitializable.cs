namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshComponentInitializable
	{
		bool isInitiated { get; }

		void Initiate();
	}
}
