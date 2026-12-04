using UnityEngine;

namespace Assets._ReusableScripts.Memorias.JsonMemorias
{
	public interface IJsonMemoryNodeBehaviour : IMemoryNode<string, IJsonMemoryNode>, IMemoryNodeEvents, IDataContainer<string>, ISerializedDataContainer
	{
		Transform transform { get; }

		bool isRoot { get; }

		IJsonMemoryNode root { get; }
	}
}
