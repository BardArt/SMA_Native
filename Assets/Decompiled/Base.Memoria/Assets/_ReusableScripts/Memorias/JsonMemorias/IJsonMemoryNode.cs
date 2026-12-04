namespace Assets._ReusableScripts.Memorias.JsonMemorias
{
	public interface IJsonMemoryNode : IMemoryNode<string, string>, IMemoryNodeEvents, IDataContainer<string>, ISerializedDataContainer
	{
		bool isRoot { get; }

		IJsonMemoryNode root { get; }

		IMemoria memory { get; }
	}
}
