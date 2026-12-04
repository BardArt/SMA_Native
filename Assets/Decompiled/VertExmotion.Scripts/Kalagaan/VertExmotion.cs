using UnityEngine;

namespace Kalagaan
{
	[AddComponentMenu("VertExmotion/VertExmotion")]
	public class VertExmotion : VertExmotionBase
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void OnBeforeSceneLoadRuntimeMethod()
		{
			SetSensorsCount();
		}

		public static void SetSensorsCount()
		{
			VertExmotionBase.MAX_SENSOR = 81;
		}
	}
}
