using System;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public static class ListContainsExt
	{
		public static bool Contains<T, Y>(this List<T> list, Y item, Func<T, Y, bool> comparer)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (comparer(list[i], item))
				{
					return true;
				}
			}
			return false;
		}

		public static bool ContainsItemsNull<T>(this IList<T> list)
		{
			if (list.Count == 0)
			{
				return false;
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (EqualityComparer<T>.Default.Equals(list[num], default(T)))
				{
					return true;
				}
			}
			return false;
		}

		public static bool AllItemsNull<T>(this IList<T> list)
		{
			if (list.Count == 0)
			{
				return false;
			}
			int num = 0;
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				if (EqualityComparer<T>.Default.Equals(list[num2], default(T)))
				{
					num++;
				}
			}
			return num == list.Count;
		}
	}
}
