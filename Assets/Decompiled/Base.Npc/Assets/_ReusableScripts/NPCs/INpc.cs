using System.Collections.Generic;

namespace Assets._ReusableScripts.NPCs
{
	public interface INpc
	{
		ISerializedDataContainer dataContainer { get; }

		IReadOnlyDictionary<string, string> GetAllData();
	}
}
