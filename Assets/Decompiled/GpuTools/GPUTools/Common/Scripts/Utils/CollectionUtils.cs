using System.Collections.Generic;

namespace GPUTools.Common.Scripts.Utils
{
	public static class CollectionUtils
	{
		public static bool NullOrEmpty<T>(this List<T> list)
		{
			if (list != null)
			{
				return list.Count == 0;
			}
			return true;
		}

		public static bool NullOrEmpty<T>(this T[] array)
		{
			if (array != null)
			{
				return array.Length == 0;
			}
			return true;
		}

		public static void SetValueForAll<T>(this T[] array, T value)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = value;
			}
		}
	}
}
