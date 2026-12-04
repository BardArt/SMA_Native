public interface IDataContainer<TData>
{
	TData FindData(string id);

	bool RemoverData(string id);

	void AddData(string id, TData data, bool replace = true);

	void ClearData();

	void DebugPrintDataInstanceID(string contexto);
}
