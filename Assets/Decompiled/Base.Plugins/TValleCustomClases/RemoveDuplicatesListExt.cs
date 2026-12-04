using System;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public static class RemoveDuplicatesListExt
	{
		public static void RemoveDuplicates<T>(this List<T> list) where T : class
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					if (num != num2 && list[num] == list[num2])
					{
						list.RemoveAt(num2);
						num--;
					}
				}
			}
		}

		public static void RemoveDuplicates<T>(this List<T> list, Func<T, T, bool> comparer) where T : class
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					if (num != num2)
					{
						T val = list[num];
						T val2 = list[num2];
						if (val == val2 || comparer(val, val2))
						{
							list.RemoveAt(num2);
							num--;
						}
					}
				}
			}
		}
	}
}
