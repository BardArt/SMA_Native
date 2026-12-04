namespace Assets._ReusableScripts.Memorias.JsonMemorias
{
	public interface IJsonMemoryNodeReadOnly : IMemoryNodeReadOnly<string, string>, IDataContainerReadOnly<string>, ISerializedDataContainer, IDataContainer<string>
	{
		bool isRoot { get; }

		IJsonMemoryNodeReadOnly root { get; }

		IMemoria memory { get; }
	}
}
