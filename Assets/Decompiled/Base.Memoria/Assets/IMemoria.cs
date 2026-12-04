using Assets._ReusableScripts.Memorias.JsonMemorias;

namespace Assets
{
	public interface IMemoria
	{
		IJsonMemoryNode root { get; }

		IJsonMemoryNode EscribirDeep(string nodeRuta);

		IJsonMemoryNode LeerDeep(string nodeRuta, bool crear = false);

		IJsonMemoryNode RemoverDeep(string nodeRuta);
	}
}
