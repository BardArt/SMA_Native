namespace Assets
{
	public interface INombrable
	{
		string nombre { get; }

		void UpdateName();

		bool TryGetNombre(out string nombre);
	}
}
