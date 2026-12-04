using UnityEngine;

namespace InputIcons
{
	public class InputIconsManagerInitializer
	{
		[RuntimeInitializeOnLoadMethod]
		private static void OnRuntimeInitialized()
		{
			InputIconsManagerSO.Instance.Initialize();
		}
	}
}
