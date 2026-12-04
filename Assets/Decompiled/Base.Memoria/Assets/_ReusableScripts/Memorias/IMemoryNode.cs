using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.Memorias
{
	public interface IMemoryNode<TData, TToLoadData> : IMemoryNodeEvents, IDataContainer<TData>
	{
		string nodeID { get; }

		IReadOnlyDictionary<string, TData> data { get; }

		IReadOnlyList<IMemoryNode<TData, TToLoadData>> children { get; }

		event Action<IMemoryNode<TData, TToLoadData>> loaded;

		event Action<IMemoryNode<TData, TToLoadData>> saving;

		IMemoryNode<TData, TToLoadData> FindChild(string id);

		T FindChild<T>(string id) where T : class, IMemoryNode<TData, TToLoadData>;

		IMemoryNode<TData, TToLoadData> FindChildNotNull(string id);

		T FindChildNotNull<T>(string id) where T : class, IMemoryNode<TData, TToLoadData>;

		bool RemoverChild(IMemoryNode<TData, TToLoadData> child);

		bool RemoverChild(string id);

		void AddChild(IMemoryNode<TData, TToLoadData> child);

		void Load(TToLoadData loadData);

		TToLoadData Save();

		void ResetMemoria();
	}
}
