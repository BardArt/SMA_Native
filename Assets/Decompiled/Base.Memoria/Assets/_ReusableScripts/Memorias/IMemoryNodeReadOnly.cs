using System.Collections.Generic;

namespace Assets._ReusableScripts.Memorias
{
	public interface IMemoryNodeReadOnly<TData, TToLoadData> : IDataContainerReadOnly<TData>
	{
		string nodeID { get; }

		IReadOnlyDictionary<string, TData> data { get; }

		IReadOnlyList<IMemoryNodeReadOnly<TData, TToLoadData>> childrenReadOnly { get; }

		IMemoryNodeReadOnly<TData, TToLoadData> FindChildReadOnly(string id);

		T FindChildReadOnly<T>(string id) where T : class, IMemoryNodeReadOnly<TData, TToLoadData>;
	}
}
