using System;

namespace Assets
{
	[Serializable]
	public struct RangeValueCaculeModConfig
	{
		public float promedio;

		public bool returnZeroIfOutOfRange;

		public float minMod;

		public float maxMod;

		public static RangeValueCaculeModConfig getDefault => new RangeValueCaculeModConfig
		{
			promedio = 0.5f,
			maxMod = 1f,
			minMod = 0f,
			returnZeroIfOutOfRange = true
		};
	}
}
